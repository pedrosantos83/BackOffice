using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyProjectAPI.Models;

public partial class ComplaintsContext : DbContext
{
    public ComplaintsContext()
    {
    }

    public ComplaintsContext(DbContextOptions<ComplaintsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AssignedComplaint> AssignedComplaints { get; set; }

    public virtual DbSet<BackofficeUser> BackofficeUsers { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Code> Codes { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<CompanyCategory> CompanyCategories { get; set; }

    public virtual DbSet<Complaint> Complaints { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<LogStatus> LogStatuses { get; set; }

    public virtual DbSet<LoginLog> LoginLogs { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<RelationshipBusiness> RelationshipBusinesses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Smtp> Smtps { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=PC-DEV025\\SQLEXPRESS;database=complaints;Trusted_connection=True;TrustserverCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssignedComplaint>(entity =>
        {
            entity.ToTable("AssignedComplaint");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BackofficeUserId).HasColumnName("backofficeUserId");
            entity.Property(e => e.ComplaintId).HasColumnName("complaintId");
            entity.Property(e => e.Date).HasColumnName("date");

            entity.HasOne(d => d.BackofficeUser).WithMany(p => p.AssignedComplaints)
                .HasForeignKey(d => d.BackofficeUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignedComplaint_BackofficeUsers2");

            entity.HasOne(d => d.Complaint).WithMany(p => p.AssignedComplaints)
                .HasForeignKey(d => d.ComplaintId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignedComplaint_complaints");
        });

        modelBuilder.Entity<BackofficeUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BackofficeUsers");

            entity.ToTable("backofficeUser");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.Mobilenumber)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("mobilenumber");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("roleId");

            entity.HasOne(d => d.Department).WithMany(p => p.BackofficeUsers)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_backofficeUser_Department");

            entity.HasOne(d => d.Role).WithMany(p => p.BackofficeUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BackofficeUsers_Roles");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("category");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Code>(entity =>
        {
            entity.ToTable("code");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Createdcode)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("createdcode");
            entity.Property(e => e.Password)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("password");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("company");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<CompanyCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_companies");

            entity.ToTable("companyCategory");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("categoryId");
            entity.Property(e => e.CompanyId).HasColumnName("companyId");

            entity.HasOne(d => d.Category).WithMany(p => p.CompanyCategories)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_companyCategory_category");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyCategories)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_companyCategory_company");
        });

        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.HasKey(e => e.ComplaintId).HasName("PK_complaints");

            entity.ToTable("complaint");

            entity.Property(e => e.ComplaintId)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("complaintId");
            entity.Property(e => e.CodeId).HasColumnName("codeId");
            entity.Property(e => e.CompanyCategoryId).HasColumnName("companyCategoryId");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("date");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.IsAnonymous).HasColumnName("isAnonymous");
            entity.Property(e => e.IsAssigned).HasColumnName("isAssigned");
            entity.Property(e => e.IsValidated).HasColumnName("isValidated");
            entity.Property(e => e.StatusId).HasColumnName("statusId");
            entity.Property(e => e.Subject)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("subject");
            entity.Property(e => e.UserId).HasColumnName("userId");

            entity.HasOne(d => d.Code).WithMany(p => p.Complaints)
                .HasForeignKey(d => d.CodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_complaints_code");

            entity.HasOne(d => d.CompanyCategory).WithMany(p => p.Complaints)
                .HasForeignKey(d => d.CompanyCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_complaints_companyCategory");

            entity.HasOne(d => d.Status).WithMany(p => p.Complaints)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_complaints_status1");

            entity.HasOne(d => d.User).WithMany(p => p.Complaints)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_complaints_user1");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Department");

            entity.ToTable("department");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("companyId");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");

            entity.HasOne(d => d.Company).WithMany(p => p.Departments)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Department_company1");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_documents");

            entity.ToTable("document");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.ComplaintId).HasColumnName("complaintId");
            entity.Property(e => e.DocContent).HasColumnName("docContent");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("type");

            entity.HasOne(d => d.Complaint).WithMany(p => p.Documents)
                .HasForeignKey(d => d.ComplaintId)
                .HasConstraintName("FK_documents_complaints");
        });

        modelBuilder.Entity<LogStatus>(entity =>
        {
            entity.ToTable("logStatus");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("name");
        });

        modelBuilder.Entity<LoginLog>(entity =>
        {
            entity.ToTable("loginLog");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BackOfficeUserId).HasColumnName("backOfficeUserId");
            entity.Property(e => e.IsSuccess).HasColumnName("isSuccess");
            entity.Property(e => e.Motive)
                .HasMaxLength(255)
                .IsFixedLength()
                .HasColumnName("motive");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("time");

            entity.HasOne(d => d.BackOfficeUser).WithMany(p => p.LoginLogs)
                .HasForeignKey(d => d.BackOfficeUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_loginLog_backofficeUser1");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Messages");

            entity.ToTable("message");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BackofficeUsersId).HasColumnName("backofficeUsersId");
            entity.Property(e => e.ComplaintId).HasColumnName("complaintId");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.SentFromUser).HasColumnName("sentFromUser");
            entity.Property(e => e.Text)
                .IsUnicode(false)
                .HasColumnName("text");

            entity.HasOne(d => d.BackofficeUsers).WithMany(p => p.Messages)
                .HasForeignKey(d => d.BackofficeUsersId)
                .HasConstraintName("FK_Messages_BackofficeUsers");

            entity.HasOne(d => d.Complaint).WithMany(p => p.Messages)
                .HasForeignKey(d => d.ComplaintId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_complaints");
        });

        modelBuilder.Entity<RelationshipBusiness>(entity =>
        {
            entity.ToTable("relationshipBusiness");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Roles");

            entity.ToTable("role");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Smtp>(entity =>
        {
            entity.ToTable("SMTP");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.EnableSsL).HasColumnName("enableSsL");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.LastReceiver)
                .HasMaxLength(255)
                .HasColumnName("lastReceiver");
            entity.Property(e => e.SenderEmail)
                .HasMaxLength(255)
                .HasColumnName("senderEmail");
            entity.Property(e => e.SenderName)
                .HasMaxLength(150)
                .HasColumnName("senderName");
            entity.Property(e => e.SenderPassword).HasColumnName("senderPassword");
            entity.Property(e => e.SmtpPort).HasColumnName("smtpPort");
            entity.Property(e => e.SmtpServer)
                .HasMaxLength(255)
                .HasColumnName("smtpServer");
            entity.Property(e => e.Token)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("token");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.ToTable("status");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("user");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.BusinessRelationshipId).HasColumnName("businessRelationshipId");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("mobileNumber");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");

            entity.HasOne(d => d.BusinessRelationship).WithMany(p => p.Users)
                .HasForeignKey(d => d.BusinessRelationshipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_users_relationshipBusiness");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
