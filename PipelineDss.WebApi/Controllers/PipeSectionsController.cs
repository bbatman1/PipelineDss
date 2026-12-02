using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineDss.WebApi.Data;
using PipelineDss.WebApi.Models;
namespace PipelineDss.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PipeSectionsController : ControllerBase
{
    private readonly PipelineDbContext _db;
    public PipeSectionsController(PipelineDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll(int skip = 0, int take = 100)
    {
        if (skip < 0 || take < 1 || take > 1000) return BadRequest("skip >= 0, take от 1 до 1000.");
        return Ok(await _db.PipeSections.AsNoTracking().OrderBy(x => x.Id).Skip(skip).Take(take).ToListAsync());
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.PipeSections.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(PipeSection item)
    {
        if (item.Id != 0) return BadRequest("Id при создании должен быть 0.");
        if (await _db.PipeSections.AnyAsync(s => s.Id != item.Id && s.Code == item.Code)) return Conflict("Код уже занят.");
        if (await _db.PipeSections.AnyAsync(s => s.Id != item.Id && s.StartDistanceM < item.EndDistanceM && item.StartDistanceM < s.EndDistanceM)) return Conflict("Участки пересекаются.");
        if (await _db.ThicknessMeasurements.AnyAsync(m => m.PipeSectionId == item.Id && (m.DistanceM < item.StartDistanceM || m.DistanceM >= item.EndDistanceM))) return Conflict("Новые границы исключают связанные показания.");
        _db.PipeSections.Add(item);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Конфликт ограничений базы данных."); }
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Update(int id, PipeSection item)
    {
        if (id != item.Id) return BadRequest("Id в адресе и теле должны совпадать.");
        if (!await _db.PipeSections.AnyAsync(x => x.Id == id)) return NotFound();
        if (await _db.PipeSections.AnyAsync(s => s.Id != item.Id && s.Code == item.Code)) return Conflict("Код уже занят.");
        if (await _db.PipeSections.AnyAsync(s => s.Id != item.Id && s.StartDistanceM < item.EndDistanceM && item.StartDistanceM < s.EndDistanceM)) return Conflict("Участки пересекаются.");
        if (await _db.ThicknessMeasurements.AnyAsync(m => m.PipeSectionId == item.Id && (m.DistanceM < item.StartDistanceM || m.DistanceM >= item.EndDistanceM))) return Conflict("Новые границы исключают связанные показания.");
        _db.Entry(item).State = EntityState.Modified;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Запись изменена или нарушено ограничение базы."); }
        return NoContent();
    }
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.PipeSections.FindAsync(id);
        if (item == null) return NotFound();
        if (await _db.ThicknessMeasurements.AnyAsync(m => m.PipeSectionId == id)) return Conflict("Сначала удалите или перепривяжите показания.");
        _db.PipeSections.Remove(item);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Запись используется или уже изменена."); }
        return NoContent();
    }
}
