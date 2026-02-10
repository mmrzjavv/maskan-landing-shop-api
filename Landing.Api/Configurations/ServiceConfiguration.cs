using System;
using Landing.Api;
using Landing.Api.Configurations.ServiceRegisters;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Serilog;

namespace Landing.Api.Configurations;

public static class ServiceConfiguration
{
    #region Public methods

    public static void ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.ConfigureSerilog();
        builder.ConfigureJsonSerialization();
        builder.ConfigureSwagger();

        builder.AddTokenConfiguration();
        builder.AddCorsConfiguration();
        builder.AddApiVersioningConfiguration();
        builder.AddInfrastructureServices();
        builder.AddApplicationServices();

        builder.ConfigureKestrelPorts();
    }

    #endregion

    #region Private configuration helpers

    private static void ConfigureSerilog(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog(LoggingConfiguration.ConfigureLogger);
    }

    private static void ConfigureJsonSerialization(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers().AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            options.SerializerSettings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
        });

        // Configure JSON options for minimal APIs (Carter endpoints)
        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.PropertyNameCaseInsensitive = true;
            options.SerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString;
        });
    }

    private static void ConfigureSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Maskan.landing",
                Version = "v1",
                Description = "API for Maskan Landing Website",
                Contact = new OpenApiContact
                {
                    Name = "API Developer: MohammadReza Javaheri",
                    Email = "mohammad.r.javaheri@gmail.com",
                },
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description =
                    "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer\""
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }

    private static void ConfigureKestrelPorts(this WebApplicationBuilder builder)
    {
        builder.WebHost.ConfigureKestrel(options =>
        {
            if (builder.Environment.IsDevelopment())
            {
                options.ListenAnyIP(5000);
            }
        });
    }

    #endregion
}