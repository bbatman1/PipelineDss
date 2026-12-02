using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineDss.WebApi.Data;
using PipelineDss.WebApi.Models;
namespace PipelineDss.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ThicknessMeasurementsController : ControllerBase
{
    private readonly PipelineDbContext _db;
    public ThicknessMeasurementsController(PipelineDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll(int skip = 0, int take = 100)
    {
        if (skip < 0 || take < 1 || take > 1000) return BadRequest("skip >= 0, take от 1 до 1000.");
        return Ok(await _db.ThicknessMeasurements.AsNoTracking().OrderBy(x => x.Id).Skip(skip).Take(take).ToListAsync());
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var item = await _db.ThicknessMeasurements.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(ThicknessMeasurement item)
    {
        if (item.Id != 0) return BadRequest("Id при создании должен быть 0.");
        if (!await _db.Inspections.AnyAsync(i => i.Id == item.InspectionId)) return BadRequest("Обследование не найдено.");
        if (item.PipeSectionId != null)
        {
            var section = await _db.PipeSections.FindAsync(item.PipeSectionId.Value);
            if (section == null || !section.ContainsDistance(item.DistanceM)) return BadRequest("Участок не найден или координата вне его границ.");
        }
        if (await _db.ThicknessMeasurements.AnyAsync(m => m.Id != item.Id && m.InspectionId == item.InspectionId && m.SensorNumber == item.SensorNumber && m.DistanceM == item.DistanceM)) return Conflict("Показание этой точки уже существует.");
        _db.ThicknessMeasurements.Add(item);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Конфликт ограничений базы данных."); }
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Update(long id, ThicknessMeasurement item)
    {
        if (id != item.Id) return BadRequest("Id в адресе и теле должны совпадать.");
        if (!await _db.ThicknessMeasurements.AnyAsync(x => x.Id == id)) return NotFound();
        if (!await _db.Inspections.AnyAsync(i => i.Id == item.InspectionId)) return BadRequest("Обследование не найдено.");
        if (item.PipeSectionId != null)
        {
            var section = await _db.PipeSections.FindAsync(item.PipeSectionId.Value);
            if (section == null || !section.ContainsDistance(item.DistanceM)) return BadRequest("Участок не найден или координата вне его границ.");
        }
        if (await _db.ThicknessMeasurements.AnyAsync(m => m.Id != item.Id && m.InspectionId == item.InspectionId && m.SensorNumber == item.SensorNumber && m.DistanceM == item.DistanceM)) return Conflict("Показание этой точки уже существует.");
        _db.Entry(item).State = EntityState.Modified;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Запись изменена или нарушено ограничение базы."); }
        return NoContent();
    }
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.ThicknessMeasurements.FindAsync(id);
        if (item == null) return NotFound();
        
        _db.ThicknessMeasurements.Remove(item);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Запись используется или уже изменена."); }
        return NoContent();
    }
}
