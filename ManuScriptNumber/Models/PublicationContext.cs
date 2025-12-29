using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ManuScriptNumber.Models;

public partial class PublicationContext : DbContext
{
    public PublicationContext()
    {
    }

    public PublicationContext(DbContextOptions<PublicationContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<AuthorContribution> AuthorContributions { get; set; }

    public virtual DbSet<AuthorList> AuthorLists { get; set; }

    public virtual DbSet<CommunicatingAuthor> CommunicatingAuthors { get; set; }

    public virtual DbSet<CommunicationRequest> CommunicationRequests { get; set; }

    public virtual DbSet<EmailToken> EmailTokens { get; set; }

    public virtual DbSet<Journal> Journals { get; set; }

    public virtual DbSet<PasswordReset> PasswordResets { get; set; }

    public virtual DbSet<QueryMaster> QueryMasters { get; set; }

    public virtual DbSet<QueryResponse> QueryResponses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-BNI2QK3;Database=Publication;TrustServerCertificate=True; Integrated Security=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.ToTable("Author");

            entity.Property(e => e.AuthorId).HasColumnName("Author_Id");
            entity.Property(e => e.Affiliation1)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Affiliation2)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Affiliation3)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_ID");
            entity.Property(e => e.IsCdriemployee).HasColumnName("IsCDRIemployee");
            entity.Property(e => e.Name)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.PermanentAddress)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("Permanent_address");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<AuthorContribution>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuthorCo__3214EC07DE4F8F0C");

            entity.ToTable("AuthorContribution");

            entity.Property(e => e.AuthorId).HasColumnName("Author_Id");
            entity.Property(e => e.CommReqId).HasColumnName("CommReq_Id");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedDated).HasColumnType("datetime");

            entity.HasOne(d => d.Author).WithMany(p => p.AuthorContributions)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AuthorContribution_Author");

            entity.HasOne(d => d.CommReq).WithMany(p => p.AuthorContributions)
                .HasForeignKey(d => d.CommReqId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AuthorContribution_CommunicationRequest");
        });

        modelBuilder.Entity<AuthorList>(entity =>
        {
            entity.ToTable("AuthorList");

            entity.Property(e => e.AuthorType).HasMaxLength(50);
            entity.Property(e => e.CommReqId).HasColumnName("CommReq_Id");

            entity.HasOne(d => d.Author).WithMany(p => p.AuthorLists)
                .HasForeignKey(d => d.AuthorId)
                .HasConstraintName("FK_AuthorList_Author");

            entity.HasOne(d => d.CommReq).WithMany(p => p.AuthorLists)
                .HasForeignKey(d => d.CommReqId)
                .HasConstraintName("FK_AuthorList_CommunicationRequest");
        });

        modelBuilder.Entity<CommunicatingAuthor>(entity =>
        {
            entity.ToTable("Communicating_Authors");

            entity.Property(e => e.AuthorId).HasColumnName("Author_Id");
            entity.Property(e => e.AuthorType).HasMaxLength(50);
            entity.Property(e => e.CommReqId).HasColumnName("CommReq_Id");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Author).WithMany(p => p.CommunicatingAuthors)
                .HasForeignKey(d => d.AuthorId)
                .HasConstraintName("FK_Communicating_Authors_Author");

            entity.HasOne(d => d.CommReq).WithMany(p => p.CommunicatingAuthors)
                .HasForeignKey(d => d.CommReqId)
                .HasConstraintName("FK_Communicating_Authors_CommunicationRequest");
        });

        modelBuilder.Entity<CommunicationRequest>(entity =>
        {
            entity.HasKey(e => e.CommReqId).HasName("PK__Communic__46D96AE467B18ECF");

            entity.ToTable("CommunicationRequest");

            entity.Property(e => e.CommReqId).HasColumnName("CommReq_Id");
            entity.Property(e => e.ApprovedDate).HasColumnType("datetime");
            entity.Property(e => e.AprovedbyAuditorDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.JournalId).HasColumnName("Journal_Id");
            entity.Property(e => e.JournalType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Journal_Type");
            entity.Property(e => e.ManuScriptAttachment).HasMaxLength(500);
            entity.Property(e => e.ManuScriptNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SciAuditor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Sci_Auditor");
            entity.Property(e => e.Title).HasMaxLength(500);
            entity.Property(e => e.TypeOfPaper)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Journal).WithMany(p => p.CommunicationRequests)
                .HasForeignKey(d => d.JournalId)
                .HasConstraintName("FK_CommunicationRequest_Journal");
        });

        modelBuilder.Entity<EmailToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EmailTok__3214EC07E7DA3F10");

            entity.ToTable("EmailToken");

            entity.Property(e => e.Expiry).HasColumnType("datetime");
            entity.Property(e => e.Token)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Journal>(entity =>
        {
            entity.HasKey(e => e.JournalId).HasName("PK__Journal__8AF06F12D517F6F2");

            entity.ToTable("Journal");

            entity.Property(e => e.JournalId).HasColumnName("Journal_Id");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.JournalName).HasMaxLength(200);
            entity.Property(e => e.JournalType)
                .HasMaxLength(100)
                .HasColumnName("Journal_Type");
            entity.Property(e => e.TypeOfPaper).HasMaxLength(100);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<PasswordReset>(entity =>
        {
            entity.HasKey(e => e.PasswordResetPk).HasName("PK__Password__2CA365228F5A4A1B");

            entity.ToTable("PasswordReset");

            entity.Property(e => e.Cdate)
                .HasColumnType("datetime")
                .HasColumnName("CDate");
            entity.Property(e => e.EmailId).HasMaxLength(255);
            entity.Property(e => e.Ip).HasMaxLength(50);
            entity.Property(e => e.Token).HasMaxLength(255);
            entity.Property(e => e.TokenExpireTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<QueryMaster>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Query_Ma__B0B2E4E6B20F2E8B");

            entity.ToTable("Query_Master");

            entity.Property(e => e.QuestionId).HasColumnName("Question_Id");
            entity.Property(e => e.QuestionText)
                .HasMaxLength(500)
                .HasColumnName("Question_Text");
        });

        modelBuilder.Entity<QueryResponse>(entity =>
        {
            entity.HasKey(e => e.AnsId).HasName("PK__QueryRes__135B838DF7D2741D");

            entity.ToTable("QueryResponse");

            entity.Property(e => e.Attachment).HasMaxLength(500);
            entity.Property(e => e.CommReqId).HasColumnName("CommReq_Id");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.QuestionId).HasColumnName("Question_Id");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.CommReq).WithMany(p => p.QueryResponses)
                .HasForeignKey(d => d.CommReqId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueryResponse_CommunicationRequest");

            entity.HasOne(d => d.Question).WithMany(p => p.QueryResponses)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueryResponse_Query_Master");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__users__3213E83FBEC326D4");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.EMail)
                .HasMaxLength(50)
                .HasColumnName("E-mail");
            entity.Property(e => e.PasswordHash).HasColumnName("passwordHash");
            entity.Property(e => e.PasswordResetExpiry).HasColumnType("datetime");
            entity.Property(e => e.PasswordResetToken).HasMaxLength(200);
            entity.Property(e => e.Salt).HasColumnName("salt");
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .HasColumnName("userId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
