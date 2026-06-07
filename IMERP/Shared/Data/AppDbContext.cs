using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Shared.Entities;

namespace Shared.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcademicSystemType> AcademicSystemTypes { get; set; }

    public virtual DbSet<AccessRole> AccessRoles { get; set; }

    public virtual DbSet<BillingFrequency> BillingFrequencies { get; set; }

    public virtual DbSet<BloodGroup> BloodGroups { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<ClientOrder> ClientOrders { get; set; }

    public virtual DbSet<ClientOrderDetail> ClientOrderDetails { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentSideMode> DocumentSideModes { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<EducationLevel> EducationLevels { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<GradingType> GradingTypes { get; set; }

    public virtual DbSet<GuardianRelation> GuardianRelations { get; set; }

    public virtual DbSet<Institute> Institutes { get; set; }

    public virtual DbSet<InstituteAcademicSetup> InstituteAcademicSetups { get; set; }

    public virtual DbSet<InstituteType> InstituteTypes { get; set; }

    public virtual DbSet<InstituteWorkFlow> InstituteWorkFlows { get; set; }

    public virtual DbSet<MaritalStatus> MaritalStatuses { get; set; }

    public virtual DbSet<Nationality> Nationalities { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<PaymentStatus> PaymentStatuses { get; set; }

    public virtual DbSet<PlanType> PlanTypes { get; set; }

    public virtual DbSet<ReferenceTable> ReferenceTables { get; set; }

    public virtual DbSet<Religion> Religions { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<StoragePlan> StoragePlans { get; set; }

    public virtual DbSet<StorageUsage> StorageUsages { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WorkFlow> WorkFlows { get; set; }

    public virtual DbSet<WorkFlowSetup> WorkFlowSetups { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-FCTKH35;Database=InstitutionManagementERP;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcademicSystemType>(entity =>
        {
            entity.HasKey(e => e.AcademicSystemTypeId).HasName("PK__Academic__C28A9872D84CCD9E");

            entity.ToTable("AcademicSystemType");

            entity.Property(e => e.AcademicSystemTypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<AccessRole>(entity =>
        {
            entity.HasKey(e => e.AccessRoleId).HasName("PK__AccessRo__454A65762603507D");

            entity.ToTable("AccessRole");

            entity.Property(e => e.AccessRoleName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<BillingFrequency>(entity =>
        {
            entity.HasKey(e => e.BillingFrequencyId).HasName("PK__BillingF__860E2C2772FF1389");

            entity.ToTable("BillingFrequency");

            entity.Property(e => e.BillingFrequencyName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BloodGroup>(entity =>
        {
            entity.HasKey(e => e.BloodGroupId).HasName("PK__BloodGro__4398C68F31910311");

            entity.ToTable("BloodGroup");

            entity.Property(e => e.BloodGroupName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PK__City__F2D21B76585CFFEC");

            entity.ToTable("City");

            entity.Property(e => e.CityName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ClientOrder>(entity =>
        {
            entity.HasKey(e => e.ClientOrderId).HasName("PK__ClientOr__B414920E429747C3");

            entity.ToTable("ClientOrder");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.OrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OrderDate).HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Institute).WithMany(p => p.ClientOrders)
                .HasForeignKey(d => d.InstituteId)
                .HasConstraintName("FK_ClientOrder_Institute");

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.ClientOrders)
                .HasForeignKey(d => d.OrderStatusId)
                .HasConstraintName("FK_ClientOrder_OrderStatus");
        });

        modelBuilder.Entity<ClientOrderDetail>(entity =>
        {
            entity.HasKey(e => e.ClientOrderDetailId).HasName("PK__ClientOr__F4B35FE8764CA69B");

            entity.ToTable("ClientOrderDetail");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.ClientOrder).WithMany(p => p.ClientOrderDetails)
                .HasForeignKey(d => d.ClientOrderId)
                .HasConstraintName("FK_ClientOrderDetail_ClientOrder");

            entity.HasOne(d => d.ReferenceTable).WithMany(p => p.ClientOrderDetails)
                .HasForeignKey(d => d.ReferenceTableId)
                .HasConstraintName("FK_ClientOrderDetail_ReferenceTable");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("PK__Country__10D1609FC4C68C73");

            entity.ToTable("Country");

            entity.Property(e => e.CountryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__Document__1ABEEF0FDEE250C4");

            entity.ToTable("Document");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FileUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.DocumentType).WithMany(p => p.Documents)
                .HasForeignKey(d => d.DocumentTypeId)
                .HasConstraintName("FK_Document_DocumentType");

            entity.HasOne(d => d.ReferenceTable).WithMany(p => p.Documents)
                .HasForeignKey(d => d.ReferenceTableId)
                .HasConstraintName("FK_Document_ReferenceTable");
        });

        modelBuilder.Entity<DocumentSideMode>(entity =>
        {
            entity.HasKey(e => e.DocumentSideModeId).HasName("PK__Document__B8A69B1FCB466F65");

            entity.ToTable("DocumentSideMode");

            entity.Property(e => e.DocumentSideModeName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.HasKey(e => e.DocumentTypeId).HasName("PK__Document__DBA390E1A388B7EB");

            entity.ToTable("DocumentType");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DocumentTypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsRequired).HasDefaultValue(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<EducationLevel>(entity =>
        {
            entity.HasKey(e => e.EducationLevelId).HasName("PK__Educatio__6F6237CD509A34D9");

            entity.ToTable("EducationLevel");

            entity.Property(e => e.EducationLevelName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.HasKey(e => e.GenderId).HasName("PK__Gender__4E24E9F7B5B49690");

            entity.ToTable("Gender");

            entity.Property(e => e.GenderName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GradingType>(entity =>
        {
            entity.HasKey(e => e.GradingTypeId).HasName("PK__GradingT__9180E7E154E26BA9");

            entity.ToTable("GradingType");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.GradingTypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<GuardianRelation>(entity =>
        {
            entity.HasKey(e => e.GuardianRelationId).HasName("PK__Guardian__771765EB8E788101");

            entity.ToTable("GuardianRelation");

            entity.Property(e => e.GuardianRelationName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Institute>(entity =>
        {
            entity.HasKey(e => e.InstituteId).HasName("PK__Institut__09EC0DBB7163EFD9");

            entity.ToTable("Institute");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.EstablishedDate).HasColumnType("datetime");
            entity.Property(e => e.InstituteCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InstituteName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.InstituteSlogan)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.WebsiteUrl).HasMaxLength(255);

            entity.HasOne(d => d.InstituteType).WithMany(p => p.Institutes)
                .HasForeignKey(d => d.InstituteTypeId)
                .HasConstraintName("FK_Institute_InstituteType");
        });

        modelBuilder.Entity<InstituteAcademicSetup>(entity =>
        {
            entity.HasKey(e => e.InstituteAcademicSetupId).HasName("PK__Institut__D0A2216BBAF4DEF3");

            entity.ToTable("InstituteAcademicSetup");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HasMultipleBranch).HasDefaultValue(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.AcademicSystemType).WithMany(p => p.InstituteAcademicSetups)
                .HasForeignKey(d => d.AcademicSystemTypeId)
                .HasConstraintName("FK_InstituteAcademicSetup_AcademicSystemType");

            entity.HasOne(d => d.EducationLevel).WithMany(p => p.InstituteAcademicSetups)
                .HasForeignKey(d => d.EducationLevelId)
                .HasConstraintName("FK_InstituteAcademicSetup_EducationLevel");

            entity.HasOne(d => d.GradingType).WithMany(p => p.InstituteAcademicSetups)
                .HasForeignKey(d => d.GradingTypeId)
                .HasConstraintName("FK_InstituteAcademicSetup_GradingType");

            entity.HasOne(d => d.Institute).WithMany(p => p.InstituteAcademicSetups)
                .HasForeignKey(d => d.InstituteId)
                .HasConstraintName("FK_InstituteAcademicSetup_Institute");
        });

        modelBuilder.Entity<InstituteType>(entity =>
        {
            entity.HasKey(e => e.InstituteTypeId).HasName("PK__Institut__412C3D2CFB96342B");

            entity.ToTable("InstituteType");

            entity.Property(e => e.InstituteTypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InstituteWorkFlow>(entity =>
        {
            entity.HasKey(e => e.InstituteWorkFlowId).HasName("PK__Institut__4E5A1C0EE1C738A4");

            entity.ToTable("InstituteWorkFlow");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.ReferenceTable).WithMany(p => p.InstituteWorkFlows)
                .HasForeignKey(d => d.ReferenceTableId)
                .HasConstraintName("FK_InstituteWorkFlow_ReferenceTable");

            entity.HasOne(d => d.WorkFlow).WithMany(p => p.InstituteWorkFlows)
                .HasForeignKey(d => d.WorkFlowId)
                .HasConstraintName("FK_InstituteWorkFlow_WorkFlow");

            entity.HasOne(d => d.WorkFlowSetup).WithMany(p => p.InstituteWorkFlows)
                .HasForeignKey(d => d.WorkFlowSetupId)
                .HasConstraintName("FK_InstituteWorkFlow_WorkFlowSetup");
        });

        modelBuilder.Entity<MaritalStatus>(entity =>
        {
            entity.HasKey(e => e.MaritalStatusId).HasName("PK__MaritalS__C8B1BA726AE13381");

            entity.ToTable("MaritalStatus");

            entity.Property(e => e.MaritalStatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Nationality>(entity =>
        {
            entity.HasKey(e => e.NationalityId).HasName("PK__National__F628E744023973B9");

            entity.ToTable("Nationality");

            entity.Property(e => e.NationalityName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.OrderStatusId).HasName("PK__OrderSta__BC674CA1EC97CD9E");

            entity.ToTable("OrderStatus");

            entity.Property(e => e.OrderStatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A385CBDFD39");

            entity.ToTable("Payment");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TransactionId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.ClientOrder).WithMany(p => p.Payments)
                .HasForeignKey(d => d.ClientOrderId)
                .HasConstraintName("FK_Payment_ClientOrder");

            entity.HasOne(d => d.Institute).WithMany(p => p.Payments)
                .HasForeignKey(d => d.InstituteId)
                .HasConstraintName("FK_Payment_Institute");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("FK_Payment_PaymentMethod");

            entity.HasOne(d => d.PaymentStatus).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentStatusId)
                .HasConstraintName("FK_Payment_PaymentStatus");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.PaymentMethodId).HasName("PK__PaymentM__DC31C1D390031997");

            entity.ToTable("PaymentMethod");

            entity.Property(e => e.PaymentMethodName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PaymentStatus>(entity =>
        {
            entity.HasKey(e => e.PaymentStatusId).HasName("PK__PaymentS__34F8AC3FE330B315");

            entity.ToTable("PaymentStatus");

            entity.Property(e => e.PaymentStatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PlanType>(entity =>
        {
            entity.HasKey(e => e.PlanTypeId).HasName("PK__PlanType__D8D814647A8A02FF");

            entity.ToTable("PlanType");

            entity.Property(e => e.PlanTypeName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ReferenceTable>(entity =>
        {
            entity.HasKey(e => e.ReferenceTableId).HasName("PK__Referenc__65F2CF6F946E3FC6");

            entity.ToTable("ReferenceTable");

            entity.Property(e => e.ReferenceTableName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Religion>(entity =>
        {
            entity.HasKey(e => e.ReligionId).HasName("PK__Religion__D3ADAB6A29AEAF07");

            entity.ToTable("Religion");

            entity.Property(e => e.ReligionName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("PK__State__C3BA3B3ABC6EAA0F");

            entity.ToTable("State");

            entity.Property(e => e.StateName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StoragePlan>(entity =>
        {
            entity.HasKey(e => e.StoragePlanId).HasName("PK__StorageP__4F8B77F430F05C82");

            entity.ToTable("StoragePlan");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PricePerMonth).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StoragePlanName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TotalGb).HasColumnName("TotalGB");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<StorageUsage>(entity =>
        {
            entity.HasKey(e => e.StorageUsageId).HasName("PK__StorageU__D7CF56A24B55B722");

            entity.ToTable("StorageUsage");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastCalculatedOn).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Institute).WithMany(p => p.StorageUsages)
                .HasForeignKey(d => d.InstituteId)
                .HasConstraintName("FK_StorageUsage_Institute");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4CAC4ED9A6");

            entity.ToTable("User");

            entity.Property(e => e.AccessRoleJson).HasMaxLength(150);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.BloodGroup).WithMany(p => p.Users)
                .HasForeignKey(d => d.BloodGroupId)
                .HasConstraintName("FK_User_BloodGroup");

            entity.HasOne(d => d.Gender).WithMany(p => p.Users)
                .HasForeignKey(d => d.GenderId)
                .HasConstraintName("FK_User_Gender");

            entity.HasOne(d => d.Institute).WithMany(p => p.Users)
                .HasForeignKey(d => d.InstituteId)
                .HasConstraintName("FK_User_Institute");

            entity.HasOne(d => d.MaritalStatus).WithMany(p => p.Users)
                .HasForeignKey(d => d.MaritalStatusId)
                .HasConstraintName("FK_User_MaritalStatus");

            entity.HasOne(d => d.Nationality).WithMany(p => p.Users)
                .HasForeignKey(d => d.NationalityId)
                .HasConstraintName("FK_User_Nationality");

            entity.HasOne(d => d.ProfileDocument).WithMany(p => p.Users)
                .HasForeignKey(d => d.ProfileDocumentId)
                .HasConstraintName("FK_User_ProfileDocument");

            entity.HasOne(d => d.Religion).WithMany(p => p.Users)
                .HasForeignKey(d => d.ReligionId)
                .HasConstraintName("FK_User_Religion");
        });

        modelBuilder.Entity<WorkFlow>(entity =>
        {
            entity.HasKey(e => e.WorkFlowId).HasName("PK__WorkFlow__F98B18EE4A795B93");

            entity.ToTable("WorkFlow");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.WorkFlowName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.WorkFlowSetup).WithMany(p => p.WorkFlows)
                .HasForeignKey(d => d.WorkFlowSetupId)
                .HasConstraintName("FK_WorkFlow_WorkFlowSetup");
        });

        modelBuilder.Entity<WorkFlowSetup>(entity =>
        {
            entity.HasKey(e => e.WorkFlowSetupId).HasName("PK__WorkFlow__BA5CBAC7773B3EE3");

            entity.ToTable("WorkFlowSetup");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.WorkFlowSetupName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
