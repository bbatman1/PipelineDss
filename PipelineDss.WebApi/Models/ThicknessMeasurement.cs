using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PipelineDss.WebApi.Models;

public class ThicknessMeasurement
{
    public long Id { get; set; }

    [Range(1, int.MaxValue)]
    public int InspectionId { get; set; }

    [Range(1, int.MaxValue)]
    public int? PipeSectionId { get; set; }

    [JsonRequired]
    [Range(0, int.MaxValue)]
    public int SensorNumber { get; set; }

    [JsonRequired]
    [Range(0, double.MaxValue)]
    public double DistanceM { get; set; }

    [JsonRequired]
    [Range(0, double.MaxValue)]
    public double ThicknessMm { get; set; }

    public bool HasEcho()
    {
        return ThicknessMm > 0;
    }

    public bool IsBelowThickness(double thresholdMm)
    {
        if (thresholdMm <= 0 || !double.IsFinite(thresholdMm))
        {
            throw new ArgumentOutOfRangeException(nameof(thresholdMm));
        }

        return HasEcho() && ThicknessMm < thresholdMm;
    }
}
