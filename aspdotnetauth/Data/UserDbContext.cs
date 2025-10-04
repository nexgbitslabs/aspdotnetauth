using aspdotnetauth.Entities;
using Microsoft.EntityFrameworkCore;


namespace aspdotnetauth.Data
{
    public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<AccountOpsType> AccountTypes { get; set; }
        public DbSet<ChartOfAccount> ChartOfAccounts { get; set; }
        public DbSet<EditableProfile> EditableProfiles { get; set; }
        public DbSet<GeneralLedger> GeneralLedgers { get; set; }
        public DbSet<JobTitle> JobTitles { get; set; }
        public DbSet<MainGeneralLedger> MainGeneralLedgers { get; set; }
        public DbSet<MajorAccount> MajorAccounts { get; set; }
        public DbSet<ProjectCodes> ProjectCodes { get; set; }
        public DbSet<TransDoc> TransDocs { get; set; }
        public DbSet<TransType> TransTypes { get; set; }
        public DbSet<Year> Years { get; set; }

        public DbSet<MainMenu> MainMenu { get; set; }

        public DbSet<MainmenuItem> MainmenuItem { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure GeneralLedger -> User (Main User)
            modelBuilder.Entity<GeneralLedger>()
                .HasOne(gl => gl.User)
                .WithMany()
                .HasForeignKey(gl => gl.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure GeneralLedger -> User (Staff User)
            modelBuilder.Entity<GeneralLedger>()
                .HasOne(gl => gl.UserStaff)
                .WithMany()
                .HasForeignKey(gl => gl.GlStaffId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure GeneralLedger -> User (Member User)
            modelBuilder.Entity<GeneralLedger>()
                .HasOne(gl => gl.UserMember)
                .WithMany()
                .HasForeignKey(gl => gl.GlMember)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
