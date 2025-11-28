using Microsoft.EntityFrameworkCore;
using RentalCarApp.Server.Entities;

namespace RentalCarApp.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        private string GetConnectionString()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", true, true).Build();
            return configuration["ConnectionStrings:DefaultConnection"];
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(GetConnectionString());
        }

        public DbSet<CarAvailabilities> CarAvailabilities { get; set; }
        public DbSet<CarRentSettings> CarRentSettings { get; set; }
        public DbSet<Cars> Cars { get; set; }
        public DbSet<Messages> Messages { get; set; }
        public DbSet<PaymentMethods> PaymentMethods { get; set; }
        public DbSet<Payments> Payments { get; set; }
        public DbSet<RentContracts> RentContracts { get; set; }
        public DbSet<RentOrders> RentOrders { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<Tickets> Tickets { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<UserProfiles> UserProfiles { get; set; }
        public DbSet<RefreshTokens> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>()
                .HasOne(u => u.UserProfiles)
                .WithOne(p => p.Users)
                .HasForeignKey<UserProfiles>(p => p.user_id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Users>()
                .HasMany(u => u.RenterReviews)
                .WithOne(r => r.Renter)
                .HasForeignKey(r => r.renter_id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Users>()
                .HasMany(u => u.OwnerReviews)
                .WithOne(r => r.Owner)
                .HasForeignKey(r => r.owner_id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Users>()
                .HasMany(u => u.RenterRentOrders)
                .WithOne(r => r.Renter)
                .HasForeignKey(r => r.renter_id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Users>()
                .HasMany(u => u.OwnerRentOrders)
                .WithOne(r => r.Owner)
                .HasForeignKey(r => r.owner_id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Users>()
                .HasMany(p => p.PaymentMethods)
                .WithOne(u => u.Users)
                .HasForeignKey(u => u.user_id);

            modelBuilder.Entity<Users>()
                .HasMany(c => c.Cars)
                .WithOne(u => u.Owner)
                .HasForeignKey(u => u.owner_id);

            modelBuilder.Entity<Users>()
                .HasMany(m => m.MessageFrom)
                .WithOne(u => u.FromUser)
                .HasForeignKey(u => u.from_user_id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Users>()
                .HasMany(m => m.MessageTo)
                .WithOne(u => u.ToUser)
                .HasForeignKey(u => u.to_user_id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Tickets>()
                .HasOne(t => t.FromUser)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.form_user_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tickets>()
                .HasOne(t => t.ToUser)
                .WithMany(u => u.ReceivedTickets)
                .HasForeignKey(t => t.to_user_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tickets>()
                .HasOne(t => t.Owner)
                .WithMany(u => u.OwnedTickets)
                .HasForeignKey(t => t.owner_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cars>()
                .HasMany(c => c.Availabilities)
                .WithOne(c => c.Cars)
                .HasForeignKey(c => c.car_id);

            modelBuilder.Entity<Cars>()
               .HasOne(c => c.CarRentSettings)
               .WithOne(p => p.Cars)
               .HasForeignKey<CarRentSettings>(p => p.car_id);

            modelBuilder.Entity<Cars>()
                .HasMany(r => r.Reviews)
                .WithOne(c => c.Cars)
                .HasForeignKey(c => c.car_id);

            modelBuilder.Entity<Cars>()
                .HasMany(t => t.Tickets)
                .WithOne(c => c.Cars)
                .HasForeignKey(c => c.car_id);

            modelBuilder.Entity<Cars>()
                .HasMany(r => r.RentOrders)
                .WithOne(c => c.Cars)
                .HasForeignKey(c => c.car_id);

            modelBuilder.Entity<PaymentMethods>()
               .HasOne(p => p.Payments)
               .WithOne(p => p.PaymentMethods)
               .HasForeignKey<Payments>(p => p.method_id)
               .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RentOrders>()
               .HasOne(r => r.Payments)
               .WithOne(p => p.RentOrders)
               .HasForeignKey<Payments>(p => p.rent_order_id)
               .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RentContracts>()
                .HasOne(r => r.Orders)
                .WithOne(r => r.Contracts)
                .HasForeignKey<RentOrders>(r => r.contract_id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Users>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(r => r.user)
                .HasForeignKey(r => r.user_id)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
