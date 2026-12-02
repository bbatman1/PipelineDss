using System.ComponentModel.DataAnnotations;

namespace PipelineDss.WebApi.Models;

public class Inspection
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public DateOnly? InspectionDate { get; set; }

    [MaxLength(255)]
    public string? SourceFileName { get; set; }

    public bool IsSynthetic { get; set; }

    public double? GetMinimumThickness(IEnumerable<ThicknessMeasurement> measurements)
    {
        return measurements
            .Where(m => m.InspectionId == Id && m.HasEcho())
            .Select(m => (double?)m.ThicknessMm)
            .Min();
    }

    public double? GetAverageThickness(IEnumerable<ThicknessMeasurement> measurements)
    {
        return measurements
            .Where(m => m.InspectionId == Id && m.HasEcho())
            .Select(m => (double?)m.ThicknessMm)
            .Average();
    }

    public double? GetNoEchoPercentage(IEnumerable<ThicknessMeasurement> measurements)
    {
        var ownMeasurements = measurements
            .Where(m => m.InspectionId == Id)
            .ToList();

        if (ownMeasurements.Count == 0)
        {
            return null;
        }

        int noEchoCount = ownMeasurements.Count(m => m.ThicknessMm == 0);

        return 100.0 * noEchoCount / ownMeasurements.Count;
    }
}
