using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

public class AccessController : Controller
{
    public const string CookieName = "sis_access";
    private const string AccessCode = "MI6";

    // New random token every time the app starts, so cookies from a previous run stop working.
    private static readonly string SessionToken = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));

    public static bool IsUnlocked(HttpRequest request) =>
        request.Cookies.TryGetValue(CookieName, out var value) && value == SessionToken;

    public record UnlockRequest(string? Code);

    [HttpPost]
    public IActionResult Unlock([FromBody] UnlockRequest request)
    {
        if (request.Code?.Trim() != AccessCode)
        {
            return Json(new { granted = false });
        }

        Response.Cookies.Append(CookieName, SessionToken, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict,
            IsEssential = true
        });

        return Json(new { granted = true });
    }

    [HttpPost]
    public IActionResult Lock()
    {
        Response.Cookies.Delete(CookieName);
        return RedirectToAction("Index", "Home");
    }
}
