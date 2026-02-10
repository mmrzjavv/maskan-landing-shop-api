using System.Net;
using System.Text.Json;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Common.Models;
using Landing.Application.Features.Shop.SmsBulk;
using static Landing.Application.Features.Shop.SmsBulk.DTOs.SmsBulkDto;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Landing.Infrastructure.Features.Shop.SmsBulk;

public class SmsBulkManager : ISmsBulk
{
    private readonly LandingContext _context;
    private readonly ISmsService _smsService;
    private readonly IServiceScopeFactory _scopeFactory;

    public SmsBulkManager(LandingContext context, ISmsService smsService, IServiceScopeFactory scopeFactory)
    {
        _context = context;
        _smsService = smsService;
        _scopeFactory = scopeFactory;
    }

    public async Task<OperationResult<GetSmsBulkDto>> CreateAndEnqueueAsync(CreateSmsBulkDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetSmsBulkDto>("CreateSmsBulk");
        try
        {
            var phones = await ResolveRecipientsAsync(dto.TargetType, dto.FiltersJson, cancellationToken);
            var campaign = new SmsCampaign
            {
                Id = Guid.NewGuid(),
                Message = dto.Message,
                TargetType = dto.TargetType,
                FiltersJson = dto.FiltersJson,
                TotalRecipients = phones.Count,
                SentCount = 0,
                FailedCount = 0,
                Status = SmsCampaignStatus.Sending,
                CreateDate = DateTime.UtcNow
            };
            await _context.SmsCampaigns.AddAsync(campaign, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var campaignId = campaign.Id;
            var message = campaign.Message;
            _ = Task.Run(async () =>
            {
                using var scope = _scopeFactory.CreateScope();
                var ctx = scope.ServiceProvider.GetRequiredService<LandingContext>();
                var sms = scope.ServiceProvider.GetRequiredService<ISmsService>();
                var c = await ctx.SmsCampaigns.FindAsync(campaignId);
                if (c == null) return;
                foreach (var phone in phones)
                {
                    try
                    {
                        var sent = await sms.SendAsync(phone, message, default);
                        c.SentCount += sent ? 1 : 0;
                        c.FailedCount += sent ? 0 : 1;
                    }
                    catch
                    {
                        c.FailedCount++;
                    }
                    await ctx.SaveChangesAsync(default);
                }
                c.Status = SmsCampaignStatus.Completed;
                c.ModifyDate = DateTime.UtcNow;
                await ctx.SaveChangesAsync(default);
            }, cancellationToken);

            return op.Succeed("OK", HttpStatusCode.OK, Map(campaign));
        }
        catch (Exception ex)
        {
            return op.Failed("Error creating campaign", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetSmsBulkDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetSmsBulkDto>>("GetSmsBulkList");
        try
        {
            var list = await _context.SmsCampaigns.AsNoTracking().OrderByDescending(c => c.CreateDate).Skip(skip).Take(take).ToListAsync(cancellationToken);
            return op.Succeed("OK", HttpStatusCode.OK, list.Select(Map).ToList());
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetSmsBulkDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetSmsBulkDto>("GetSmsBulk");
        try
        {
            var c = await _context.SmsCampaigns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (c == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            return op.Succeed("OK", HttpStatusCode.OK, Map(c));
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    private async Task<List<string>> ResolveRecipientsAsync(SmsTargetType targetType, string? filtersJson, CancellationToken cancellationToken)
    {
        if (targetType == SmsTargetType.AllCustomers)
            return await _context.Users.AsNoTracking().Where(u => !string.IsNullOrEmpty(u.MobileNo)).Select(u => u.MobileNo!).Distinct().ToListAsync(cancellationToken);

        var list = new List<string>();
        try
        {
            if (!string.IsNullOrEmpty(filtersJson))
            {
                var filters = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(filtersJson);
                var minOrders = filters?.GetValueOrDefault("minOrders").GetInt32();
                var days = filters?.GetValueOrDefault("lastOrderDays").GetInt32() ?? 30;
                var since = DateTime.UtcNow.AddDays(-days);
                var userIds = await _context.Orders.AsNoTracking().Where(o => o.CreateDate >= since).GroupBy(o => o.UserId).Where(g => g.Key != null && g.Count() >= (minOrders ?? 0)).Select(g => g.Key!.Value).ToListAsync(cancellationToken);
                list = await _context.Users.AsNoTracking().Where(u => userIds.Contains(u.Id) && !string.IsNullOrEmpty(u.MobileNo)).Select(u => u.MobileNo!).Distinct().ToListAsync(cancellationToken);
            }
        }
        catch { /* use empty list */ }
        return list;
    }

    private static GetSmsBulkDto Map(SmsCampaign c) => new()
    {
        Id = c.Id,
        Message = c.Message,
        TargetType = c.TargetType,
        TotalRecipients = c.TotalRecipients,
        SentCount = c.SentCount,
        FailedCount = c.FailedCount,
        Status = c.Status,
        CreateDate = c.CreateDate
    };
}
