using Microsoft.EntityFrameworkCore;
using PipelineDss.WebApi.Models;

namespace PipelineDss.WebApi.Data;

public class PipelineDbContext : DbContext
{
    public PipelineDbContext(DbContextOptions<PipelineDbContext> options)
        : base(options)
    {
    }

    public DbSet<PipeSection> PipeSections { get; set; }
    public DbSet<Inspection> Inspections { get; set; }
    public DbSet<ThicknessMeasurement> ThicknessMeasurements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PipeSection>()
            .HasKey(s => s.Id);

        modelBuilder.Entity<Inspection>()
            .HasKey(i => i.Id);

        modelBuilder.Entity<ThicknessMeasurement>()
            .HasKey(m => m.Id);

        modelBuilder.Entity<PipeSection>()
            .HasIndex(s => s.Code)
            .IsUnique();

        modelBuilder.Entity<ThicknessMeasurement>()
            .HasOne<Inspection>()
            .WithMany(i => i.Measurements)
            .HasForeignKey(m => m.InspectionId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ThicknessMeasurement>()
            .HasOne<PipeSection>()
            .WithMany()
            .HasForeignKey(m => m.PipeSectionId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ThicknessMeasurement>()
            .HasIndex(m => new { m.InspectionId, m.DistanceM, m.SensorNumber })
            .IsUnique();

        modelBuilder.Entity<ThicknessMeasurement>()
            .HasIndex(m => new { m.InspectionId, m.PipeSectionId });

        modelBuilder.Entity<PipeSection>().ToTable(table =>
        {
            table.HasCheckConstraint("CK_PipeSection_Distances",
                "StartDistanceM >= 0 AND EndDistanceM > StartDistanceM");
            table.HasCheckConstraint("CK_PipeSection_Diameter",
                "OuterDiameterMm IS NULL OR OuterDiameterMm > 0");
            table.HasCheckConstraint("CK_PipeSection_Thickness",
                "NominalThicknessMm IS NULL OR NominalThicknessMm > 0");
        });

        modelBuilder.Entity<ThicknessMeasurement>().ToTable(table =>
        {
            table.HasCheckConstraint("CK_Measurement_Values",
                "SensorNumber >= 0 AND DistanceM >= 0 AND ThicknessMm >= 0");
        });
    }
}
