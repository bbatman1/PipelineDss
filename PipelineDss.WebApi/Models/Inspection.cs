using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PipelineDss.WebApi.Models;

public class Inspection
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public DateOnly? InspectionDate { get; set; }

    public bool IsSynthetic { get; set; }

    [JsonIgnore]
    public List<ThicknessMeasurement> Measurements { get; set; }
        = new List<ThicknessMeasurement>();

    [NotMapped]
    [JsonIgnore]
    public double? MinimumThickness => GetMinimumThickness(Measurements);

    [NotMapped]
    [JsonIgnore]
    public double? AverageThickness => GetAverageThickness(Measurements);

    [NotMapped]
    [JsonIgnore]
    public double? NoEchoPercentage => GetNoEchoPercentage(Measurements);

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
