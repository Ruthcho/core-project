using System;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using dotnet.Interfaces;
using dotnet.Models;
using dotnet.Services;

namespace dotnet.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    private readonly IUserService _userService;

    public LoginController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public ActionResult<string> Login(User user)
    {
        var found = _userService.Authenticate(user.Username, user.Password);

        if (found is null)
        {
            return Unauthorized(new { message = "שם משתמש או סיסמה שגויים." });
        }

        var claims = new List<Claim>
        {
            new Claim("Id", found.Id.ToString()),
            new Claim(ClaimTypes.Name, found.Username),
        };

        var token = cosmeticTokenService.GetToken(claims);

        // מחזירים טקסט גולמי כדי שהטוקן לא יועטף במרכאות JSON
        return Content(cosmeticTokenService.WriteToken(token), "text/plain");
    }
}
