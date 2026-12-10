using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineDss.WebApi.Data;

namespace PipelineDss.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public class ReportsController(PipelineDbContext db) : ControllerBase
{
    [HttpGet("sections")]
    public async Task<IActionResult> Sections(int inspectionId)
    {
        var inspection = await db.Inspections
            .AsNoTracking()
            .Include(i => i.Measurements)
            .FirstOrDefaultAsync(i => i.Id == inspectionId);

        if (inspection == null)
        {
            return NotFound();
        }

        var sections = await db.PipeSections
            .AsNoTracking()
            .ToListAsync();

        var report = sections.Select(section =>
        {
            var points = inspection.Measurements
                .Where(m => m.PipeSectionId == section.Id)
                .ToList();

            return new
            {
                section.Id,
                section.Code,
                inspection.InspectionDate,
                Count = points.Count,
                MinimumMm = inspection.GetMinimumThickness(points),
                AverageMm = inspection.GetAverageThickness(points),
                NoEchoPercent = inspection.GetNoEchoPercentage(points)
            };
        });

        return Ok(report);
    }

    [HttpGet("below-thickness")]
    public async Task<IActionResult> Below(
        int inspectionId, double thresholdMm, int skip = 0, int take = 100)
    {
        if (!double.IsFinite(thresholdMm) || thresholdMm <= 0 ||
            skip < 0 || take < 1 || take > 1000)
        {
            return BadRequest();
        }

        if (!await db.Inspections.AnyAsync(i => i.Id == inspectionId))
        {
            return NotFound();
        }

        var query =
            from measurement in db.ThicknessMeasurements
            join section in db.PipeSections
                on measurement.PipeSectionId equals (int?)section.Id
                into sectionGroup
            from section in sectionGroup.DefaultIfEmpty()
            where measurement.InspectionId == inspectionId &&
                  measurement.ThicknessMm > 0 &&
                  measurement.ThicknessMm < thresholdMm
            orderby measurement.Id
            select new
            {
                measurement.Id,
                SectionCode = section == null ? null : section.Code,
                measurement.SensorNumber,
                measurement.DistanceM,
                measurement.ThicknessMm
            };

        return Ok(await query.Skip(skip).Take(take).ToListAsync());
    }

    [HttpGet("quality")]
    public async Task<IActionResult> Quality(int inspectionId)
    {
        var inspection = await db.Inspections
            .AsNoTracking()
            .Include(i => i.Measurements)
            .FirstOrDefaultAsync(i => i.Id == inspectionId);

        if (inspection == null)
        {
            return NotFound();
        }

        return Ok(new
        {
            inspection.Id,
            inspection.Name,
            inspection.InspectionDate,
            Count = inspection.Measurements.Count,
            NoEchoCount = inspection.Measurements.Count(m => !m.HasEcho()),
            NoEchoPercent = inspection.NoEchoPercentage,
            UnassignedCount = inspection.Measurements.Count(m => m.PipeSectionId == null),
            MinimumMm = inspection.MinimumThickness,
            AverageMm = inspection.AverageThickness
        });
    }

    [HttpGet("compare")]
    public async Task<IActionResult> Compare(
        int sectionId, int firstInspectionId, int secondInspectionId)
    {
        if (firstInspectionId == secondInspectionId)
        {
            return BadRequest("Выберите разные обследования.");
        }

        var section = await db.PipeSections.FindAsync(sectionId);
        var first = await db.Inspections.FindAsync(firstInspectionId);
        var second = await db.Inspections.FindAsync(secondInspectionId);

        if (section == null || first == null || second == null)
        {
            return NotFound();
        }

        // Для сравнения нужны показания только выбранного участка.
        var points = await db.ThicknessMeasurements
            .AsNoTracking()
            .Where(m => m.PipeSectionId == sectionId &&
                (m.InspectionId == firstInspectionId ||
                 m.InspectionId == secondInspectionId))
            .ToListAsync();

        var firstAverage = first.GetAverageThickness(points);
        var secondAverage = second.GetAverageThickness(points);

        return Ok(new
        {
            section.Code,
            FirstDate = first.InspectionDate,
            SecondDate = second.InspectionDate,
            FirstAverageMm = firstAverage,
            SecondAverageMm = secondAverage,
            DifferenceMm = secondAverage - firstAverage,
            Note = "Разность сводных средних. Не скорость коррозии: пространственное совмещение обследований не выполнялось."
        });
    }
}
