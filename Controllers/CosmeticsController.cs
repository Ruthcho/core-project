using Microsoft.AspNetCore.Mvc;
using dotnet.Interfaces;
using dotnet.Models;
using Microsoft.AspNetCore.Authorization;


namespace dotnet.Controllers;

[ApiController]
[Route("קוסמטיקה")]
[Authorize]

public class CosmeticsController : ControllerBase
{
      private readonly ICosmeticService _cosmeticService;

    public CosmeticsController(ICosmeticService cosmeticService)
    {
        _cosmeticService = cosmeticService;
    }

    [HttpGet(Name = "קבלת מוצרי קוסמטיקה")]
    public IEnumerable<Cosmetic> Get()
    {
        return _cosmeticService.GetAll();
    }

    [HttpGet("מוצר/{id}", Name = "קבלת מוצר קוסמטיקה לפי מזהה")]
    public ActionResult<Cosmetic> GetById(int id)
    {
        var cosmetic = _cosmeticService.Get(id);

        if (cosmetic is null)
        {
            return NotFound();
        }

        return Ok(cosmetic);
    }

    [HttpPost(Name = "הוספת מוצר קוסמטיקה")]
    public ActionResult<Cosmetic> Create([FromBody] Cosmetic cosmetic)
    {
        if (string.IsNullOrWhiteSpace(cosmetic.Name) || cosmetic.Price <= 0)
        {
            return BadRequest(new { message = "יש לספק שם מוצר ומחיר חיובי." });
        }

        _cosmeticService.Add(cosmetic);
        return CreatedAtAction(nameof(GetById), new { id = cosmetic.Id }, cosmetic);
    }

    [HttpPut("מוצר/{id}", Name = "עדכון מוצר קוסמטיקה")]
    public IActionResult Update(int id, [FromBody] Cosmetic cosmetic)
    {
        if (_cosmeticService.Get(id) is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(cosmetic.Name) || cosmetic.Price <= 0)
        {
            return BadRequest(new { message = "יש לספק שם מוצר ומחיר חיובי." });
        }

        cosmetic.Id = id;
        _cosmeticService.Update(cosmetic);
        return NoContent();
    }

    [HttpDelete("מוצר/{id}", Name = "מחיקת מוצר קוסמטיקה")]
    public IActionResult Delete(int id)
    {
        if (_cosmeticService.Get(id) is null)
        {
            return NotFound();
        }

        _cosmeticService.Delete(id);
        return NoContent();
    }
}
