using Microsoft.EntityFrameworkCore;
using CarCareApp.Models;

namespace CarCareApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<OilInspection> OilInspections { get; set; }
        public DbSet<OilReplacement> OilReplacements { get; set; }
        public DbSet<BrakeInspection> BrakeInspections { get; set; }
        public DbSet<BrakeReplacement> BrakeReplacements { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<TireReplacement> TireReplacements { get; set; }
        public DbSet<TireInspection> TireInspections { get; set; }
        public DbSet<GearboxOilReplacement> GearboxOilReplacements { get; set; }
        public DbSet<GearboxOilInspection> GearboxOilInspections { get; set; }
        public DbSet<ClutchReplacement> ClutchReplacements { get; set; }
        public DbSet<ClutchInspection> ClutchInspections { get; set; }
        public DbSet<BatteryReplacement> BatteryReplacements { get; set; }
        public DbSet<BatteryCheck> BatteryChecks { get; set; }
        public DbSet<CoolantReplacement> CoolantReplacements { get; set; }
        public DbSet<CoolantInspection> CoolantInspections { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Vehicle → BrakeReplacement
            modelBuilder.Entity<BrakeReplacement>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.BrakeReplacements) // add navigation to Vehicle
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            // BrakeReplacement → BrakeInspection
            modelBuilder.Entity<BrakeInspection>()
                .HasOne(i => i.Replacement)
                .WithMany(r => r.Inspections)
                .HasForeignKey(i => i.BrakeReplacementId)
                .OnDelete(DeleteBehavior.Cascade);
            //TireReplacement → VehicleId
            modelBuilder.Entity<TireReplacement>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.TireReplacements)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
            // TireReplacement → TireInspection
            modelBuilder.Entity<TireInspection>()
                .HasOne(i => i.Replacement)
                .WithMany(r => r.Inspections)
                .HasForeignKey(i => i.TireReplacementId)
                .OnDelete(DeleteBehavior.Cascade);
            // Gearbox Oil Replacement → Vehicle
            modelBuilder.Entity<GearboxOilReplacement>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.GearboxOilReplacements)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
            // Gearbox Oil Inspection → Replacement
            modelBuilder.Entity<GearboxOilInspection>()
                .HasOne(i => i.Replacement)
                .WithMany(r => r.Inspections)
                .HasForeignKey(i => i.GearboxOilReplacementId)
                .OnDelete(DeleteBehavior.Cascade);
            // Clutch Replacement → Vehicle
            modelBuilder.Entity<ClutchReplacement>()
    .HasOne(r => r.Vehicle)
    .WithMany(v => v.ClutchReplacements)
    .HasForeignKey(r => r.VehicleId)
    .OnDelete(DeleteBehavior.Cascade);

            // Clutch Inspection → Replacement
            modelBuilder.Entity<ClutchInspection>()
    .HasOne(i => i.Replacement)
    .WithMany(r => r.Inspections)
    .HasForeignKey(i => i.ClutchReplacementId)
    .OnDelete(DeleteBehavior.Cascade);
            // Battery Replacement → Vehicle
            modelBuilder.Entity<BatteryReplacement>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.BatteryReplacements)  // you need to add this navigation to Vehicle model
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Battery Check → BatteryReplacement
            modelBuilder.Entity<BatteryCheck>()
                .HasOne(c => c.Replacement)
                .WithMany() // no navigation from BatteryReplacement back to checks (optional)
                .HasForeignKey(c => c.BatteryReplacementId)
                .OnDelete(DeleteBehavior.Cascade);
            // Coolant Replacement → Vehicle
            modelBuilder.Entity<CoolantReplacement>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.CoolantReplacements)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
            // Coolant Inspection → CoolantReplacement
            modelBuilder.Entity<CoolantInspection>()
                .HasOne(i => i.Replacement)
                .WithMany() // optional
                .HasForeignKey(i => i.CoolantReplacementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}