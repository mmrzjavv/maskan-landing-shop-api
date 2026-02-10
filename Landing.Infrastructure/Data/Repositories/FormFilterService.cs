using System.Linq.Expressions;
using Landing.Domain.Entities.FormBuilder;
using Landing.Domain.Interfaces.Services;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Data.Repositories;

public class FormFilterService(LandingContext context) : IFormFilterService
{
    #region Public methods

    public async Task<(List<Form> Forms, int TotalCount)> FilterFormsAsync(
        Dictionary<string, string>? fieldFilters = null,
        string? fullTextSearch = null,
        int skip = 0,
        int take = 10,
        string? orderBy = null,
        bool orderByDescending = true,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        fieldFilters ??= new Dictionary<string, string>();

        var baseQuery = context.Forms
            .AsNoTracking()
            .Include(f => f.Fields)
            .ThenInclude(ff => ff.ValidationRules)
            .AsQueryable();

        if (startDate.HasValue)
        {
            baseQuery = baseQuery.Where(f => f.CreateDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            baseQuery = baseQuery.Where(f => f.CreateDate <= endDate.Value);
        }

        var hasFullTextSearch = !string.IsNullOrWhiteSpace(fullTextSearch);
        var hasFieldFilters = fieldFilters.Any(f => !string.IsNullOrWhiteSpace(f.Value));

        if (!hasFullTextSearch && !hasFieldFilters)
        {
            baseQuery = ApplyOrdering(baseQuery, orderBy, orderByDescending);
            var totalCount = await baseQuery.CountAsync();
            var forms = await baseQuery.Skip(skip).Take(take).ToListAsync();
            return (forms, totalCount);
        }

        var filteredFormIds = new HashSet<Guid>();

        if (hasFieldFilters)
        {
            var fieldFilterTasks = fieldFilters
                .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value))
                .Select(kvp => FilterByFieldName(kvp.Key, kvp.Value))
                .ToList();

            var fieldFilterResults = await Task.WhenAll(fieldFilterTasks);

            if (fieldFilterResults.Length != 0)
            {
                var combinedFieldResults = fieldFilterResults
                    .Aggregate((prev, current) => prev.Intersect(current).ToList());

                if (combinedFieldResults.Count == 0)
                {
                    return ([], 0);
                }

                filteredFormIds.UnionWith(combinedFieldResults);
            }
            else
            {
                return ([], 0);
            }
        }

        if (hasFullTextSearch)
        {
            var fullTextResults = await FilterByFullTextSearch(fullTextSearch!);

            if (hasFieldFilters && filteredFormIds.Count > 0)
            {
                filteredFormIds.IntersectWith(fullTextResults);
            }
            else
            {
                filteredFormIds.UnionWith(fullTextResults);
            }
        }

        if (filteredFormIds.Count == 0)
        {
            return ([], 0);
        }

        var filteredIdsList = filteredFormIds.ToList();
        baseQuery = baseQuery.Where(f => filteredIdsList.Contains(f.Id));

        baseQuery = ApplyOrdering(baseQuery, orderBy, orderByDescending);

        var count = await baseQuery.CountAsync();
        var results = await baseQuery.Skip(skip).Take(take).ToListAsync();

        return (results, count);
    }

    public async Task<(List<FormSubmission> Submissions, int TotalCount)> FilterSubmissionsByFormIdAsync(
        Guid formId,
        Dictionary<string, string>? fieldFilters = null,
        string? fullTextSearch = null,
        int skip = 0,
        int take = 10,
        string? orderBy = null,
        bool orderByDescending = true,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        fieldFilters ??= new Dictionary<string, string>();

        // First, verify the form exists
        var formExists = await context.Forms
            .AsNoTracking()
            .AnyAsync(f => f.Id == formId);

        if (!formExists)
        {
            return ([], 0);
        }

        var baseQuery = context.FormSubmissions
            .AsNoTracking()
            .Include(fs => fs.Values)
            .Where(fs => fs.FormId == formId)
            .AsQueryable();

        if (startDate.HasValue)
        {
            baseQuery = baseQuery.Where(fs => fs.SubmittedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            baseQuery = baseQuery.Where(fs => fs.SubmittedAt <= endDate.Value);
        }

        var hasFullTextSearch = !string.IsNullOrWhiteSpace(fullTextSearch);
        var hasFieldFilters = fieldFilters.Any(f => !string.IsNullOrWhiteSpace(f.Value));

        if (!hasFullTextSearch && !hasFieldFilters)
        {
            baseQuery = ApplySubmissionOrdering(baseQuery, orderBy, orderByDescending);
            var totalCount = await baseQuery.CountAsync();
            var submissions = await baseQuery.Skip(skip).Take(take).ToListAsync();
            return (submissions, totalCount);
        }

        var filteredSubmissionIds = new HashSet<Guid>();

        if (hasFieldFilters)
        {
            var fieldFilterTasks = fieldFilters
                .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value))
                .Select(kvp => FilterByFieldNameForForm(formId, kvp.Key, kvp.Value))
                .ToList();

            var fieldFilterResults = await Task.WhenAll(fieldFilterTasks);

            if (fieldFilterResults.Length != 0)
            {
                var combinedFieldResults = fieldFilterResults
                    .Aggregate((prev, current) => prev.Intersect(current).ToList());

                if (combinedFieldResults.Count == 0)
                {
                    return ([], 0);
                }

                filteredSubmissionIds.UnionWith(combinedFieldResults);
            }
            else
            {
                return ([], 0);
            }
        }

        if (hasFullTextSearch)
        {
            var fullTextResults = await FilterByFullTextSearchForForm(formId, fullTextSearch!);

            if (hasFieldFilters && filteredSubmissionIds.Count > 0)
            {
                filteredSubmissionIds.IntersectWith(fullTextResults);
            }
            else
            {
                filteredSubmissionIds.UnionWith(fullTextResults);
            }
        }

        if (filteredSubmissionIds.Count == 0)
        {
            return ([], 0);
        }

        var filteredIdsList = filteredSubmissionIds.ToList();
        baseQuery = baseQuery.Where(fs => filteredIdsList.Contains(fs.Id));

        baseQuery = ApplySubmissionOrdering(baseQuery, orderBy, orderByDescending);

        var count = await baseQuery.CountAsync();
        var results = await baseQuery.Skip(skip).Take(take).ToListAsync();

        return (results, count);
    }

    #endregion

    #region Private helpers

    private async Task<List<Guid>> FilterByFieldName(string fieldName, string fieldValue)
    {
        var searchValue = fieldValue.ToLower().Trim();

        var submissionIds = await context.FormValues
            .AsNoTracking()
            .Where(fv => fv.FieldName.ToLower() == fieldName.ToLower() &&
                         fv.Value != null &&
                         fv.Value.ToLower().Contains(searchValue))
            .Select(fv => fv.SubmissionId)
            .Distinct()
            .ToListAsync();

        if (!submissionIds.Any())
        {
            return new List<Guid>();
        }

        var formIds = await context.FormSubmissions
            .AsNoTracking()
            .Where(fs => submissionIds.Contains(fs.Id))
            .Select(fs => fs.FormId)
            .Distinct()
            .ToListAsync();

        return formIds;
    }

    private async Task<List<Guid>> FilterByFullTextSearch(string searchTerm)
    {
        var searchLower = searchTerm.ToLower().Trim();
        var searchPattern = $"%{searchLower}%";

        var formIdsFromForm = await context.Forms
            .AsNoTracking()
            .Where(f => EF.Functions.ILike(f.Title, searchPattern) ||
                        (f.Description != null && EF.Functions.ILike(f.Description, searchPattern)))
            .Select(f => f.Id)
            .Distinct()
            .ToListAsync();

        var formIdsFromFields = await context.FormFields
            .AsNoTracking()
            .Where(ff => EF.Functions.ILike(ff.Label, searchPattern) ||
                         EF.Functions.ILike(ff.FieldName, searchPattern) ||
                         (ff.OptionsJson != null && EF.Functions.ILike(ff.OptionsJson, searchPattern)))
            .Select(ff => ff.FormId)
            .Distinct()
            .ToListAsync();

        var formIdsFromValidationRules = await context.FieldValidationRules
            .AsNoTracking()
            .Where(fvr => fvr.Value != null && EF.Functions.ILike(fvr.Value, searchPattern))
            .Join(context.FormFields, fvr => fvr.FieldId, ff => ff.Id, (fvr, ff) => ff.FormId)
            .Distinct()
            .ToListAsync();

        var formIdsFromValues = await context.FormValues
            .AsNoTracking()
            .Where(fv => fv.Value != null && EF.Functions.ILike(fv.Value, searchPattern))
            .Join(context.FormSubmissions, fv => fv.SubmissionId, fs => fs.Id, (fv, fs) => fs.FormId)
            .Distinct()
            .ToListAsync();

        var allFormIds = formIdsFromForm
            .Concat(formIdsFromFields)
            .Concat(formIdsFromValidationRules)
            .Concat(formIdsFromValues)
            .Distinct()
            .ToList();

        return allFormIds;
    }

    private async Task<List<Guid>> FilterByFieldNameForForm(Guid formId, string fieldName, string fieldValue)
    {
        var searchValue = fieldValue.ToLower().Trim();

        var submissionIds = await context.FormValues
            .AsNoTracking()
            .Where(fv => fv.FieldName.ToLower() == fieldName.ToLower() &&
                         fv.Value != null &&
                         fv.Value.ToLower().Contains(searchValue))
            .Join(context.FormSubmissions,
                fv => fv.SubmissionId,
                fs => fs.Id,
                (fv, fs) => new { fv.SubmissionId, fs.FormId })
            .Where(x => x.FormId == formId)
            .Select(x => x.SubmissionId)
            .Distinct()
            .ToListAsync();

        return submissionIds;
    }

    private async Task<List<Guid>> FilterByFullTextSearchForForm(Guid formId, string searchTerm)
    {
        var searchLower = searchTerm.ToLower().Trim();
        var searchPattern = $"%{searchLower}%";

        var submissionIdsFromValues = await context.FormValues
            .AsNoTracking()
            .Where(fv => fv.Value != null && EF.Functions.ILike(fv.Value, searchPattern))
            .Join(context.FormSubmissions,
                fv => fv.SubmissionId,
                fs => fs.Id,
                (fv, fs) => new { fv.SubmissionId, fs.FormId })
            .Where(x => x.FormId == formId)
            .Select(x => x.SubmissionId)
            .Distinct()
            .ToListAsync();

        return submissionIdsFromValues;
    }

    private static IQueryable<FormSubmission> ApplySubmissionOrdering(IQueryable<FormSubmission> query, string? orderBy, bool orderByDescending)
    {
        if (string.IsNullOrWhiteSpace(orderBy))
        {
            return orderByDescending
                ? query.OrderByDescending(fs => fs.SubmittedAt)
                : query.OrderBy(fs => fs.SubmittedAt);
        }

        try
        {
            var parameter = Expression.Parameter(typeof(FormSubmission), "fs");
            var property = Expression.Property(parameter, orderBy);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = orderByDescending ? "OrderByDescending" : "OrderBy";
            var methodCall = Expression.Call(
                typeof(Queryable),
                methodName,
                new[] { typeof(FormSubmission), property.Type },
                query.Expression,
                Expression.Quote(lambda)
            );

            return query.Provider.CreateQuery<FormSubmission>(methodCall);
        }
        catch
        {
            return orderByDescending
                ? query.OrderByDescending(fs => fs.SubmittedAt)
                : query.OrderBy(fs => fs.SubmittedAt);
        }
    }

    private static IQueryable<Form> ApplyOrdering(IQueryable<Form> query, string? orderBy, bool orderByDescending)
    {
        if (string.IsNullOrWhiteSpace(orderBy))
        {
            return orderByDescending
                ? query.OrderByDescending(f => f.CreateDate)
                : query.OrderBy(f => f.CreateDate);
        }

        try
        {
            var parameter = Expression.Parameter(typeof(Form), "f");
            var property = Expression.Property(parameter, orderBy);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = orderByDescending ? "OrderByDescending" : "OrderBy";
            var methodCall = Expression.Call(
                typeof(Queryable),
                methodName,
                new[] { typeof(Form), property.Type },
                query.Expression,
                Expression.Quote(lambda)
            );

            return query.Provider.CreateQuery<Form>(methodCall);
        }
        catch
        {
            return orderByDescending
                ? query.OrderByDescending(f => f.CreateDate)
                : query.OrderBy(f => f.CreateDate);
        }
    }

    #endregion
} 