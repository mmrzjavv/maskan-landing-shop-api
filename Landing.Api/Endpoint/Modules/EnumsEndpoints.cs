using Carter;
using Carter.OpenApi;
using System.ComponentModel;
using System.Reflection;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class EnumsEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/enums")
            .WithTags("Enums")
            .IncludeInOpenApi();

        group.MapGet("/", GetAllEnums).AllowAnonymous();
    }

    private IResult GetAllEnums()
    {
        var enums = new
        {
            ValidationRuleType = GetEnumValues<ValidationRuleType>(),
            FormCategory = GetEnumValues<FormCategory>(),
            FieldType = GetEnumValuesWithDescription<FieldType>(),
            MagazineTypeEnum = GetEnumValues<MagazineTypeEnum>(),
            UserRole = GetEnumValuesWithDescription<UserRole>(),
            SocialMediaType = GetEnumValues<SocialMediaType>(),
            EvidenceType = GetEnumValues<EvidenceType>()
        };

        return Results.Ok(enums);
    }

    private static List<object> GetEnumValues<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e => new
            {
                name = e.ToString(),
                value = Convert.ToInt32(e)
            })
            .Cast<object>()
            .ToList();
    }

    private static List<object> GetEnumValuesWithDescription<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e =>
            {
                var field = typeof(T).GetField(e.ToString());
                var description = field?.GetCustomAttribute<DescriptionAttribute>()?.Description;
                
                return new
                {
                    name = e.ToString(),
                    value = Convert.ToInt32(e),
                    description = description
                };
            })
            .Cast<object>()
            .ToList();
    }
}





