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
        var inspection = await db.Inspections.FindAsync(inspectionId);
        if (inspection == null) return NotFound();
        var sections = await db.PipeSections.AsNoTracking().ToListAsync();
        var measurements = await db.ThicknessMeasurements.AsNoTracking().Where(m => m.InspectionId == inspectionId).ToListAsync();
        return Ok(sections.Select(s => {
            var points = measurements.Where(m => m.PipeSectionId == s.Id).ToList();
            return new { s.Id, s.Code, inspection.InspectionDate, Count = points.Count,
                MinimumMm = inspection.GetMinimumThickness(points), AverageMm = inspection.GetAverageThickness(points),
                NoEchoPercent = inspection.GetNoEchoPercentage(points) };
        }));
    }
    [HttpGet("below-thickness")]
    public async Task<IActionResult> Below(int inspectionId, double thresholdMm, int skip = 0, int take = 100)
    {
        if (!double.IsFinite(thresholdMm) || thresholdMm <= 0 || skip < 0 || take < 1 || take > 1000) return BadRequest();
        if (!await db.Inspections.AnyAsync(i => i.Id == inspectionId)) return NotFound();
        var query = from m in db.ThicknessMeasurements
                    join s in db.PipeSections on m.PipeSectionId equals (int?)s.Id into sectionGroup
                    from s in sectionGroup.DefaultIfEmpty()
                    where m.InspectionId == inspectionId && m.ThicknessMm > 0 && m.ThicknessMm < thresholdMm
                    orderby m.Id
                    select new { m.Id, SectionCode = s == null ? null : s.Code, m.SensorNumber, m.DistanceM, m.ThicknessMm };
        return Ok(await query.Skip(skip).Take(take).ToListAsync());
    }
    [HttpGet("quality")]
    public async Task<IActionResult> Quality(int inspectionId)
    {
        var inspection = await db.Inspections.FindAsync(inspectionId);
        if (inspection == null) return NotFound();
        var points = await db.ThicknessMeasurements.Where(m => m.InspectionId == inspectionId).ToListAsync();
        return Ok(new { inspection.Id, inspection.Name, inspection.InspectionDate, Count = points.Count,
            NoEchoCount = points.Count(m => !m.HasEcho()), NoEchoPercent = inspection.GetNoEchoPercentage(points),
            UnassignedCount = points.Count(m => m.PipeSectionId == null) });
    }
    [HttpGet("compare")]
    public async Task<IActionResult> Compare(int sectionId, int firstInspectionId, int secondInspectionId)
    {
        if (firstInspectionId == secondInspectionId) return BadRequest("Выберите разные обследования.");
        var section = await db.PipeSections.FindAsync(sectionId);
        var first = await db.Inspections.FindAsync(firstInspectionId);
        var second = await db.Inspections.FindAsync(secondInspectionId);
        if (section == null || first == null || second == null) return NotFound();
        var points = await db.ThicknessMeasurements.Where(m => m.PipeSectionId == sectionId &&
            (m.InspectionId == firstInspectionId || m.InspectionId == secondInspectionId)).ToListAsync();
        var a = first.GetAverageThickness(points);
        var b = second.GetAverageThickness(points);
        return Ok(new { section.Code, FirstDate = first.InspectionDate, SecondDate = second.InspectionDate,
            FirstAverageMm = a, SecondAverageMm = b, DifferenceMm = b - a,
            Note = "Разность сводных средних. Не скорость коррозии: пространственное совмещение обследований не выполнялось." });
    }
}
