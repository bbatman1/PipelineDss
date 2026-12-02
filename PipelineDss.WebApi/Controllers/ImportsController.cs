using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineDss.WebApi.Data;
using PipelineDss.WebApi.Models;
namespace PipelineDss.WebApi.Controllers;
[ApiController]
[Authorize(Roles = "admin")]
[Route("api/imports")]
public class ImportsController(PipelineDbContext db) : ControllerBase
{
    // Формат исходного файла: строка 1 — координаты, столбец A — датчики. A1 игнорируется.
    [HttpPost("thickness/{inspectionId:int}")]
    [RequestSizeLimit(50_000_000)]
    public async Task<IActionResult> Import(int inspectionId, IFormFile file, [FromQuery] int? sectionId = null)
    {
        var inspection = await db.Inspections.FindAsync(inspectionId);
        if (inspection == null) return NotFound("Обследование не найдено.");
        if (file.Length == 0 || !Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)) return BadRequest("Нужен непустой xlsx.");
        if (await db.ThicknessMeasurements.AnyAsync(m => m.InspectionId == inspectionId)) return Conflict("Импорт разрешён только в пустое обследование.");
        var section = sectionId == null ? null : await db.PipeSections.FindAsync(sectionId.Value);
        if (sectionId != null && section == null) return BadRequest("Участок не найден.");
        var points = new List<ThicknessMeasurement>();
        try
        {
            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var sheet = workbook.Worksheets.First();
            int rows = sheet.LastRowUsed()?.RowNumber() ?? 0;
            int columns = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
            if (rows < 2 || columns < 2 || (long)(rows - 1) * (columns - 1) > 1_000_000) return BadRequest("Ожидается матрица до 1 млн показаний.");
            var distances = new HashSet<double>();
            for (int column = 2; column <= columns; column++)
            {
                if (!sheet.Cell(1, column).TryGetValue<double>(out double distance) || !double.IsFinite(distance) || distance < 0 || !distances.Add(distance)) return BadRequest($"Неверная или повторная координата в столбце {column}.");
                if (section != null && !section.ContainsDistance(distance)) return BadRequest("Не все координаты входят в указанный участок. Импортируйте без sectionId, если границы неизвестны.");
                var sensors = new HashSet<int>();
                for (int row = 2; row <= rows; row++)
                {
                    if (!sheet.Cell(row, 1).TryGetValue<double>(out double sensor) || sensor < 0 || sensor > int.MaxValue || sensor != Math.Truncate(sensor) || !sensors.Add((int)sensor)) return BadRequest($"Неверный или повторный датчик в строке {row}.");
                    if (!sheet.Cell(row, column).TryGetValue<double>(out double thickness) || !double.IsFinite(thickness) || thickness < 0) return BadRequest($"Неверная толщина: строка {row}, столбец {column}. Пустота не заменяется нулём.");
                    points.Add(new ThicknessMeasurement { InspectionId = inspectionId, PipeSectionId = sectionId,
                        SensorNumber = (int)sensor, DistanceM = distance, ThicknessMm = thickness });
                }
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return BadRequest("Не удалось прочитать Excel. Проверьте формат книги и матрицы.");
        }
        // Все проверки завершены до записи; SaveChanges сохраняет пакет атомарно.
        inspection.SourceFileName = Path.GetFileName(file.FileName);
        db.ThicknessMeasurements.AddRange(points);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Конфликт данных при импорте; пакет не сохранён."); }
        return Ok(new { ImportedCount = points.Count, NoEchoCount = points.Count(m => !m.HasEcho()),
            MinimumMm = inspection.GetMinimumThickness(points), AverageMm = inspection.GetAverageThickness(points) });
    }
}
