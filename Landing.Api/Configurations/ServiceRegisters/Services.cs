using System.Text;
using Asp.Versioning;
using Carter;
using FluentValidation;
using FluentValidation.AspNetCore;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.FormBuilder.Validators;
using Landing.Application.Features.Attachment;
using Landing.Application.Features.Attachment.Services;
using Landing.Application.Features.Categories;
using Landing.Application.Features.Categories.Services;
using Landing.Application.Features.Contact;
using Landing.Application.Features.Contact.Services;
using Landing.Application.Features.Faq;
using Landing.Application.Features.Faq.Services;
using Landing.Application.Features.FaqType;
using Landing.Application.Features.FaqType.Services;
using Landing.Application.Features.FormBuilder;
using Landing.Application.Features.FormBuilder.Services;
using Landing.Application.Features.Guide;
using Landing.Application.Features.Guide.Services;
using Landing.Application.Features.JobRequest;
using Landing.Application.Features.JobRequest.Services;
using Landing.Application.Features.Jobs;
using Landing.Application.Features.Jobs.Services;
using Landing.Application.Features.JobSection;
using Landing.Application.Features.JobSection.Services;
using Landing.Application.Features.Magazine;
using Landing.Application.Features.Magazine.Services;
using Landing.Application.Features.MultiMedia;
using Landing.Application.Features.MultiMedia.Services;
using Landing.Application.Features.Reports;
using Landing.Application.Features.Reports.Services;
using Landing.Application.Features.Review;
using Landing.Application.Features.Review.Services;
using Landing.Application.Features.SocialNetwork;
using Landing.Application.Features.SocialNetwork.Services;
using Landing.Application.Features.Users;
using Landing.Application.Features.Users.Services;
using Landing.Application.Features.Auth;
using Landing.Application.Features.Shop.Campaign;
using Landing.Application.Features.Shop.Campaign.Services;
using Landing.Application.Features.Shop.Category;
using Landing.Application.Features.Shop.Category.Services;
using Landing.Application.Features.Shop.Checkout;
using Landing.Application.Features.Shop.DiscountCode;
using Landing.Application.Features.Shop.DiscountCode.Services;
using Landing.Application.Features.Shop.Invoice;
using Landing.Application.Features.Shop.Order;
using Landing.Application.Features.Shop.Order.Services;
using Landing.Application.Features.Shop.Payment;
using Landing.Application.Features.Shop.PaymentMethod;
using Landing.Application.Features.Shop.PaymentMethod.Services;
using Landing.Application.Features.Shop.Product;
using Landing.Application.Features.Shop.Product.Services;
using Landing.Application.Features.Shop.ProductField;
using Landing.Application.Features.Shop.ProductField.Services;
using Landing.Application.Features.Shop.Reports;
using Landing.Application.Features.Shop.SmsBulk;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using Landing.Infrastructure.Data.Context;
using Landing.Infrastructure.Data.Repositories;
using Landing.Infrastructure.Features.Auth;
using Landing.Infrastructure.Features.Shop.Checkout;
using Landing.Infrastructure.Features.Shop.Invoice;
using Landing.Infrastructure.Features.Shop.Payment;
using Landing.Infrastructure.Features.Shop.Reports;
using Landing.Infrastructure.Features.Shop.SmsBulk;
using Landing.Infrastructure.Identity.TokenHandler;
using Landing.Infrastructure.Logging;
using Landing.Infrastructure.Services;
using Landing.Infrastructure.Services.External;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace Landing.Api.Configurations.ServiceRegisters;

public static class Services
{
    public static IServiceCollection AddTokenConfiguration(this WebApplicationBuilder builder)
    {
        try
        {
            var jwtKey = builder.Configuration["JwtKey"];
            var encryptionKey = builder.Configuration["ENCKey"];
            if (string.IsNullOrEmpty(jwtKey))
                throw new InvalidOperationException("JWT key is missing from configuration.");
            if (string.IsNullOrEmpty(encryptionKey))
                throw new InvalidOperationException("Encryption key is missing from configuration.");
            builder.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                var jwtKeyBytes = Encoding.UTF8.GetBytes(jwtKey);
                var encryptionKeyBytes = Encoding.UTF8.GetBytes(encryptionKey);
                o.SaveToken = true;
                o.RequireHttpsMetadata = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
                    TokenDecryptionKey = new SymmetricSecurityKey(encryptionKeyBytes),
                    ClockSkew = TimeSpan.Zero
                };
            });
            return builder.Services;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to configure token services: {ex.Message}", ex);
        }
    }

    public static IServiceCollection AddCorsConfiguration(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });
        return builder.Services;
    }

    public static IServiceCollection AddApiVersioningConfiguration(this WebApplicationBuilder builder)
    {
        builder.Services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });
        return builder.Services;
    }


    public static IServiceCollection AddApplicationServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IUser, UserManager>();
        builder.Services.AddScoped<IMagazine, MagazineManager>();
        builder.Services.AddScoped<ICategory, CategoryManager>();
        builder.Services.AddScoped<IFaq, FaqManager>();
        builder.Services.AddScoped<IFaqType, FaqTypeManager>();
        builder.Services.AddScoped<IGuide, GuideManager>();
        builder.Services.AddScoped<IReview, ReviewManager>();
        builder.Services.AddScoped<ISocialNetwork, SocialNetworkManager>();
        builder.Services.AddScoped<IMultiMedia, MultiMediaManager>();
        builder.Services.AddScoped<IAttachment, AttachmentManager>();
        builder.Services.AddScoped<IJobRequest, JobRequestManager>();
        builder.Services.AddScoped<IJobs, JobManager>();
        builder.Services.AddScoped<IJobSection, JobSectionManager>();
        builder.Services.AddScoped<IContact, ContactManager>();
        builder.Services.AddScoped<IForm, FormService>();
        builder.Services.AddScoped<IReportService, ReportService>();
        builder.Services.AddScoped<ILoggingService, LoggingService>();
        builder.Services.AddScoped<ISmsService, SmsService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IProduct, ProductManager>();
        builder.Services.AddScoped<IShopCategory, ShopCategoryManager>();
        builder.Services.AddScoped<ICheckout, CheckoutManager>();
        builder.Services.AddScoped<IOrder, OrderManager>();
        builder.Services.AddScoped<IDiscountCode, DiscountCodeManager>();
        builder.Services.AddScoped<IPaymentMethod, PaymentMethodManager>();
        builder.Services.AddScoped<IProductField, ProductFieldManager>();
        builder.Services.AddScoped<ICampaign, CampaignManager>();
        builder.Services.AddScoped<IShopReport, ShopReportManager>();
        builder.Services.AddScoped<IAuthOtp, AuthOtpManager>();
        builder.Services.AddScoped<ISmsBulk, SmsBulkManager>();
        builder.Services.AddScoped<IPayment, PaymentManager>();
        builder.Services.AddScoped<IInvoice, InvoiceManager>();
        builder.Services.AddAutoMapper(typeof(UserManager));
        builder.Services.AddFluentValidationAutoValidation();
        builder.Services.AddFluentValidationClientsideAdapters();
        
        // Register validators (FormBuilder + Shop)
        builder.Services.AddValidatorsFromAssembly(typeof(FormValidation).Assembly);
        builder.Services.AddValidatorsFromAssembly(typeof(Landing.Application.Features.Shop.Product.Validators.CreateProductValidation).Assembly);

        // Add Carter
        builder.Services.AddCarter();

        // Add Authorization Policies
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("ManagementPolicy", policy =>
                policy.RequireRole(UserRole.SupportSupervisor.ToString(), UserRole.SystemAdministrator.ToString()));

            options.AddPolicy("SystemAdministratorPolicy", policy =>
                policy.RequireRole(UserRole.SystemAdministrator.ToString()));

            options.AddPolicy("HumanResourcesPolicy", policy =>
                policy.RequireRole(UserRole.HumanResources.ToString()));

            options.AddPolicy("SupportSpecialistPolicy", policy =>
                policy.RequireRole(UserRole.SupportSpecialist.ToString()));

            options.AddPolicy("SupportSupervisorPolicy", policy =>
                policy.RequireRole(UserRole.SupportSupervisor.ToString()));

            options.AddPolicy("PublicRelationsWriterPolicy", policy =>
                policy.RequireRole(UserRole.PublicRelationsWriter.ToString()));

            options.AddPolicy("AdministrativePolicy", policy =>
                policy.RequireRole(UserRole.HumanResources.ToString(), UserRole.SystemAdministrator.ToString()));

            // Shopping module (panel access when tenant has Shopping)
            options.AddPolicy("ShoppingAdminPolicy", policy =>
                policy.RequireRole(UserRole.ShoppingAdmin.ToString(), UserRole.SystemAdministrator.ToString()));
            options.AddPolicy("ShoppingManagementPolicy", policy =>
                policy.RequireRole(UserRole.ShoppingAdmin.ToString(), UserRole.ShoppingManager.ToString(), UserRole.ShoppingEditor.ToString(), UserRole.SystemAdministrator.ToString()));
            options.AddPolicy("ShoppingViewerPolicy", policy =>
                policy.RequireRole(UserRole.ShoppingViewer.ToString(), UserRole.ShoppingEditor.ToString(), UserRole.ShoppingManager.ToString(), UserRole.ShoppingAdmin.ToString(), UserRole.SystemAdministrator.ToString()));

            // Appointment module (panel access when tenant has Appointment)
            options.AddPolicy("AppointmentAdminPolicy", policy =>
                policy.RequireRole(UserRole.AppointmentAdmin.ToString(), UserRole.SystemAdministrator.ToString()));
            options.AddPolicy("AppointmentManagementPolicy", policy =>
                policy.RequireRole(UserRole.AppointmentAdmin.ToString(), UserRole.AppointmentManager.ToString(), UserRole.AppointmentEditor.ToString(), UserRole.SystemAdministrator.ToString()));
            options.AddPolicy("AppointmentViewerPolicy", policy =>
                policy.RequireRole(UserRole.AppointmentViewer.ToString(), UserRole.AppointmentEditor.ToString(), UserRole.AppointmentManager.ToString(), UserRole.AppointmentAdmin.ToString(), UserRole.SystemAdministrator.ToString()));
        });

        return builder.Services;
    }

    public static IServiceCollection AddInfrastructureServices(this WebApplicationBuilder builder)
    {
        try
        {
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Database connection string 'DefaultConnection' is missing from configuration.");
            }

            builder.Services.AddDbContext<LandingContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
                    .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWorkRepository>();
            builder.Services.AddScoped<IGenericSearchService, GenericSearchService>();
            builder.Services.AddScoped<IFormFilterService, FormFilterService>();
            builder.Services.AddScoped<IHasher, Hasher>();
            builder.Services.AddScoped<TokenHelper>();
            builder.Services.AddScoped<IShopProductRepository, ShopProductRepository>();
            builder.Services.AddScoped<IShopCategoryRepository, ShopCategoryRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<ICampaignRepository, CampaignRepository>();
            return builder.Services;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to configure infrastructure services: {ex.Message}", ex);
        }
    }

    public static void LogApplicationAddresses(this WebApplication app)
    {
        try
        {
            var urls = app.Urls;
            if (urls.Any())
            {
                foreach (var url in urls)
                {
                    Log.Information($" Application running at: {url}");
                    Log.Information($" Swagger available at: {url}/swagger");
                    Log.Information($" ReDoc available at: {url}/docs");
                }
            }
            else
            {
                // handle reverse proxy / Liara scenario
                var domain = Environment.GetEnvironmentVariable("LIARA_APP_DOMAIN");
                var httpPorts = Environment.GetEnvironmentVariable("HTTP_PORTS") ?? "80";
                var baseUrl = $"http://{(domain ?? "0.0.0.0")}:{httpPorts}";

                Log.Warning(" No URLs found; possibly running behind reverse proxy.");
                Log.Information($" Defaulting to baseUrl: {baseUrl}");
                Log.Information($" Swagger available at: {baseUrl}/swagger");
                Log.Information($" ReDoc available at: {baseUrl}/docs");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to log application addresses");
        }
    }
}