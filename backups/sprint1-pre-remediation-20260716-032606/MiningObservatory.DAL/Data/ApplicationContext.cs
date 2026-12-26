using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Common;
using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Data
{
    public class ApplicationContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MetricCard>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Recommendation>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<StudyCategory>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<News>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Graph>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<SectionNumber>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<CompanyProfile>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Mineral>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<InvestmentOpportunities>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Study>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<MiningAreaMap>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<StudyAttachment>().HasQueryFilter(e => !e.IsDeleted);



            modelBuilder.Entity<Graph>()
           .Property(e => e.XCategory)
           .HasConversion(
               v => JsonSerializer.Serialize(v, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }),
               v => JsonSerializer.Deserialize<List<string>>(v, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
           );

      
            modelBuilder.Entity<Study>()
            .HasMany(s => s.Attachments)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade); // أو Use appropriate behavior

            modelBuilder.Entity<UserNotification>()
                .HasKey(un => new { un.NotificationId, un.UserId });

            modelBuilder.Entity<UserNotification>()
                .HasOne(un => un.Notification)
                .WithMany(n => n.UserNotifications)
                .HasForeignKey(un => un.NotificationId);

            modelBuilder.Entity<UserNotification>()
                .HasOne(un => un.User)
                .WithMany(u => u.UserNotifications)
                .HasForeignKey(un => un.UserId);


            modelBuilder.Entity<Notification>().ToTable("Notification");
            modelBuilder.Entity<UserNotification>().ToTable("UserNotification");

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<News> News { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<MetricCard> MetricCards { get; set; }
        public DbSet<Graph> Graphs { get; set; }
        public DbSet<Mineral> Minerals { get; set; }
        public DbSet<StudyCategory> StudyCategories { get; set; }
        public DbSet<PageHeader> PageHeader { get; set; }
        public DbSet<CompanyProfile> Companies { get; set; }
        public DbSet<InvestmentOpportunities> InvestmentOpportunities { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<StudyAttachment> StudyAttachment { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }



        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedDate = DateTime.Now;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedDate = DateTime.Now;
                        break;
                    case EntityState.Deleted:
                        entry.Property("IsDeleted").CurrentValue = true;
                        entry.State = EntityState.Modified;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
