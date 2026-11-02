using Microsoft.AspNetCore.Mvc;
using dotnet.Interfaces;
using dotnet.Models;

namespace dotnet.Controllers;

[ApiController]
[Route("קוסמטיקה")]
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
    
}
