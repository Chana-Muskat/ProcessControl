using Microsoft.EntityFrameworkCore;
using ProcessControl.Server.Models.Ramdor;
using ProcessControl.Server.Models.Netzer;
using ProcessControl.Server.Models;

namespace ProcessControl.Server.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
      : base(options) { }
        public DbSet<StatusIv> StatusIv { get; set; }
        public DbSet<RamIvStages> RamIvStages { get; set; }
        public DbSet<RamInvoices> RamInvoices   { get; set; }   
        public DbSet<RamStagesPerIv> RamStagesPerIv { get; set; }
        public DbSet<RamOrdStages> RamOrdStages { get; set; }
        public DbSet<RamOrders> RamOrders { get; set; }
        public DbSet<RamStagesPerOrd> RamStagesPerOrd { get; set; }

        //Netzer
        public DbSet<NetzStages> NetzStages { get; set; }

        //Netzer invoices
        public DbSet<NetzInvoices> NetzInvoices { get; set; }
        public DbSet<NetzStagesPerIv> NetzStagesPerIv { get; set; }

        //Netzer cars
        public DbSet<NetzCars> NetzCars { get; set; }
        public DbSet<NetzStagesPerCar> NetzStagesPerCar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //RamInvoices
            modelBuilder.Entity<RamInvoices>()
                .HasOne(i => i.StatusIvId)
                .WithMany(s => s.RamInvoice)
                .HasForeignKey(i => i.StatusIv);


            modelBuilder.Entity<RamStagesPerIv>()
                .HasOne(i => i.InvoiceId)
                .WithMany(s => s.RamStagePerIv)
                .HasForeignKey(i => i.InvoiceIdf)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RamStagesPerIv>()
             .HasOne(i => i.StageId)
             .WithMany(s => s.RamStagePerIv)
             .HasForeignKey(i => i.StageIdf)
             .OnDelete(DeleteBehavior.Restrict);

            //RamOrders
            modelBuilder.Entity<RamOrders>()
               .HasOne(i => i.StatusIvId)
               .WithMany(s => s.RamOrder)
               .HasForeignKey(i => i.StatusIv);


            modelBuilder.Entity<RamStagesPerOrd>()
                .HasOne(i => i.OrderId)
                .WithMany(s => s.RamStagePerOrd)
                .HasForeignKey(i => i.OrderIdf)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RamStagesPerOrd>()
             .HasOne(i => i.StageId)
             .WithMany(s => s.RamStagePerOrd)
             .HasForeignKey(i => i.StageIdf)
             .OnDelete(DeleteBehavior.Restrict);




            // NetzInvoices -> StatusIv (optional)
            modelBuilder.Entity<NetzInvoices>()
                .HasOne(n => n.StatusIv)
                .WithMany(s => s.NetzInvoices) 
                .HasForeignKey(n => n.StatusIvIdf);

            // NetzStagesPerIv -> NetzInvoices (Invoice)
            modelBuilder.Entity<NetzStagesPerIv>()
                .HasOne(n => n.Invoice)
                .WithMany(i => i.NetzStagesPerIv)
                .HasForeignKey(n => n.InvoiceIdf)
                .OnDelete(DeleteBehavior.Restrict);

            // NetzStagesPerIv -> NetzIvStages (Stage)
            modelBuilder.Entity<NetzStagesPerIv>()
                .HasOne(n => n.Stage)
                .WithMany(s => s.NetzStagesPerIv)
                .HasForeignKey(n => n.StageIdf)
                .OnDelete(DeleteBehavior.Restrict);


            // NetzCars -> StatusIv (optional)
            modelBuilder.Entity<NetzCars>()
               .HasOne(n => n.StatusIv)
               .WithMany(s => s.NetzCars)
               .HasForeignKey(n => n.StatusIvIdf);

            // NetzStagesPerCar -> NetzCars (Car)
            modelBuilder.Entity<NetzStagesPerCar>()
                .HasOne(n => n.Car)
                .WithMany(c => c.NetzStagesPerCar)
                .HasForeignKey(n => n.CarIdf)
                .OnDelete(DeleteBehavior.Restrict);

            // NetzStagesPerCar -> NetzStages (Stage)
            modelBuilder.Entity<NetzStagesPerCar>()
                .HasOne(n => n.Stage)
                .WithMany(s => s.NetzStagesPerCar)
                .HasForeignKey(n => n.StageIdf)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
