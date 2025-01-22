using Microsoft.EntityFrameworkCore;
using Quantum.API.DbContext.Table;
using Quantum.API.Models.Response;

namespace Quantum.API.DbContext;

public partial class QuantumContext : Microsoft.EntityFrameworkCore.DbContext
{
    public QuantumContext()
    {
    }

    public QuantumContext(DbContextOptions<QuantumContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserActivity> UserActivities { get; set; }

    //model to interact with db
    public virtual DbSet<ActivityResponce> ActivityResponce { get; set; }
    public virtual DbSet<UserActivityResponce> UserActivityResponce { get; set; }

    //scheduler
    public DbSet<UserSubscription> UserSubscription { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=NJ;Database=Quantum;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ActivityId)
                .ValueGeneratedOnAdd()
                .HasColumnName("ActivityID");
            entity.Property(e => e.ActivityName).HasMaxLength(255);
            entity.Property(e => e.CreatedBy).HasMaxLength(255);
            entity.Property(e => e.DeletedBy).HasMaxLength(255);
            entity.Property(e => e.PriceForActivity).HasMaxLength(255);
            entity.Property(e => e.UpdatedBy).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            // Ignore the DeletedAt property
            entity.Ignore(e => e.DeletedAt);
            entity.Ignore(e => e.DeletedBy);
            entity.Ignore(e => e.UpdatedAt);
            entity.Ignore(e => e.UpdatedBy);
        });

        modelBuilder.Entity<UserActivity>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UserActivity");

            entity.Property(e => e.ActivityId).HasColumnName("ActivityID");
            entity.Property(e => e.ActivityName).HasMaxLength(255);
            entity.Property(e => e.BookedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(255);
            entity.Property(e => e.DeletedAt).HasColumnType("datetime");
            entity.Property(e => e.DeletedBy).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(255);
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        //model to interact with db

        modelBuilder.Entity<ActivityResponce>().HasNoKey();
        modelBuilder.Entity<UserActivityResponce>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
