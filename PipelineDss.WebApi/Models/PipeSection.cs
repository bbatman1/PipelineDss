using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PipelineDss.WebApi.Models;

public class PipeSection : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [JsonRequired]
    [Range(0, double.MaxValue)]
    public double StartDistanceM { get; set; }

    [JsonRequired]
    [Range(0, double.MaxValue)]
    public double EndDistanceM { get; set; }

    [Range(0.001, double.MaxValue)]
    public double? OuterDiameterMm { get; set; }

    [Range(0.001, double.MaxValue)]
    public double? NominalThicknessMm { get; set; }

    public DateOnly? CommissioningDate { get; set; }
    public bool IsSynthetic { get; set; }

    public double GetLengthM()
    {
        return EndDistanceM - StartDistanceM;
    }

    public bool ContainsDistance(double distanceM)
    {
        return distanceM >= StartDistanceM && distanceM < EndDistanceM;
    }

    public int? GetAgeYears(DateOnly asOfDate)
    {
        if (CommissioningDate == null)
        {
            return null;
        }

        DateOnly startDate = CommissioningDate.Value;

        if (asOfDate < startDate)
        {
            return null;
        }

        int years = asOfDate.Year - startDate.Year;

        if (startDate.AddYears(years) > asOfDate)
        {
            years--;
        }

        return years;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();

        if (EndDistanceM <= StartDistanceM)
        {
            errors.Add(new ValidationResult(
                "Конец участка должен находиться после его начала.",
                new[] { nameof(EndDistanceM) }));
        }

        return errors;
    }
}
