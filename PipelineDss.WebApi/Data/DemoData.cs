using PipelineDss.WebApi.Models;

namespace PipelineDss.WebApi.Data;

public static class DemoData
{
    public static void AddToEmptyDatabase(PipelineDbContext db)
    {
        if (db.PipeSections.Any() || db.Inspections.Any()
            || db.ThicknessMeasurements.Any())
        {
            return;
        }

        using var transaction = db.Database.BeginTransaction();

        var section = new PipeSection
        {
            Code = "LEARN-001",
            StartDistanceM = 0,
            EndDistanceM = 12,
            OuterDiameterMm = 1020,
            NominalThicknessMm = 10,
            CommissioningDate = new DateOnly(2010, 6, 1),
            IsSynthetic = true
        };

        var inspection = new Inspection
        {
            Name = "Учебное обследование: шесть показаний",
            InspectionDate = new DateOnly(2026, 10, 1),
            IsSynthetic = true
        };

        db.PipeSections.Add(section);
        db.Inspections.Add(inspection);
        db.SaveChanges();

        double[,] thicknesses =
        {
            { 10.0, 0.0, 9.0 },
            { 8.0, 10.0, 0.0 }
        };

        for (int position = 0; position < 2; position++)
        {
            for (int sensor = 0; sensor < 3; sensor++)
            {
                var measurement = new ThicknessMeasurement
                {
                    InspectionId = inspection.Id,
                    PipeSectionId = section.Id,
                    SensorNumber = sensor,
                    DistanceM = 1.0 + position,
                    ThicknessMm = thicknesses[position, sensor]
                };

                db.ThicknessMeasurements.Add(measurement);
            }
        }

        db.SaveChanges();
        transaction.Commit();
    }
}
