using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Contact;
using Landing.Domain.Entities.Faq;
using Landing.Domain.Entities.FaqType;
using Landing.Domain.Entities.FormBuilder;
using Landing.Domain.Entities.Guide;
using Landing.Domain.Entities.Job.JobRequest;
using Landing.Domain.Entities.Job.Jobs;
using Landing.Domain.Entities.Job.JobSection;
using Landing.Domain.Entities.Magazines.Category;
using Landing.Domain.Entities.Magazines.Magazine;
using Landing.Domain.Entities.Magazines.MagazineImage;
using Landing.Domain.Entities.Multimedia;
using Landing.Domain.Entities.Review;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Entities.SocialNetwork;
using Landing.Domain.Entities.views;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Data.Context;

public class LandingContext(DbContextOptions<LandingContext> options) : DbContext(options)
{
    #region DbSets

    public DbSet<User> Users { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobSection> JobSections { get; set; }
    public DbSet<JobRequest> JobRequests { get; set; }
    public DbSet<FaqType> FaqTypes { get; set; }
    public DbSet<Faq> Faqs { get; set; }
    public DbSet<Magazine> Magazine { get; set; }
    public DbSet<MagazineImage> MagazineImage { get; set; }
    public DbSet<ContactRequests> ContactRequests { get; set; }
    public DbSet<SocialNetwork> SocialNetwork { get; set; }
    public DbSet<Reviews> Reviews { get; set; }
    public DbSet<Multimedia> MultiMedia { get; set; }
    public DbSet<Guide> Guides { get; set; }
    public DbSet<MagazineCategory> Category { get; set; }
    public DbSet<Form> Forms { get; set; }
    public DbSet<FormField> FormFields { get; set; }
    public DbSet<FieldValidationRule> FieldValidationRules { get; set; }
    public DbSet<FormSubmission> FormSubmissions { get; set; }
    public DbSet<FormValue> FormValues { get; set; }

    // Shop
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<DiscountCode> DiscountCodes { get; set; }
    public DbSet<ProductField> ProductFields { get; set; }
    public DbSet<ProductFieldValue> ProductFieldValues { get; set; }
    public DbSet<Campaign> Campaigns { get; set; }
    public DbSet<CampaignProduct> CampaignProducts { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<SmsCampaign> SmsCampaigns { get; set; }
    public DbSet<SmsLog> SmsLogs { get; set; }
    public DbSet<OtpRecord> OtpRecords { get; set; }

    #endregion

    #region Overrides

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new MagazineCategory.CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new FaqType.FaqTypeConfiguration());
        modelBuilder.ApplyConfiguration(new Faq.FaqConfiguration());
        modelBuilder.ApplyConfiguration(new Magazine.MagazineConfiguration());
        modelBuilder.ApplyConfiguration(new MagazineImage.MagazineImageConfiguration());
        modelBuilder.ApplyConfiguration(new User.UsersConfiguration());
        modelBuilder.ApplyConfiguration(new ContactRequests.ContactConfiguration());
        modelBuilder.ApplyConfiguration(new Job.JobConfiguration());
        modelBuilder.ApplyConfiguration(new JobRequest.JobRequestConfiguration());
        modelBuilder.ApplyConfiguration(new JobSection.JobSectionConfiguration());
        modelBuilder.ApplyConfiguration(new SocialNetwork.SocialNetworkConfiguration());
        modelBuilder.ApplyConfiguration(new Reviews.ReviewConfiguration());
        modelBuilder.ApplyConfiguration(new Views.ViewsConfiguration());
        modelBuilder.ApplyConfiguration(new Form.FormConfiguration());
        modelBuilder.ApplyConfiguration(new FormField.FormFieldConfiguration());
        modelBuilder.ApplyConfiguration(new FieldValidationRule.FieldValidationRuleConfiguration());
        modelBuilder.ApplyConfiguration(new FormSubmission.FormSubmissionConfiguration());
        modelBuilder.ApplyConfiguration(new FormValue.FormValueConfiguration());
        // Shop
        modelBuilder.ApplyConfiguration(new Product.ProductConfiguration());
        modelBuilder.ApplyConfiguration(new Category.CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductCategory.ProductCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new Order.OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItem.OrderItemConfiguration());
        modelBuilder.ApplyConfiguration(new Payment.PaymentConfiguration());
        modelBuilder.ApplyConfiguration(new DiscountCode.DiscountCodeConfiguration());
        modelBuilder.ApplyConfiguration(new ProductField.ProductFieldConfiguration());
        modelBuilder.ApplyConfiguration(new ProductFieldValue.ProductFieldValueConfiguration());
        modelBuilder.ApplyConfiguration(new Campaign.CampaignConfiguration());
        modelBuilder.ApplyConfiguration(new CampaignProduct.CampaignProductConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentMethod.PaymentMethodConfiguration());
        modelBuilder.ApplyConfiguration(new SmsCampaign.SmsCampaignConfiguration());
        modelBuilder.ApplyConfiguration(new SmsLog.SmsLogConfiguration());
        modelBuilder.ApplyConfiguration(new OtpRecord.OtpRecordConfiguration());
    }

    #endregion
} 