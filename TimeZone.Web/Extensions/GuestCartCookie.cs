using System.Text.Json;
using TimeZone.Application.DTOs.Carts;

namespace TimeZone.Web.Extensions;

public static class GuestCartCookie
{
    private const string CookieName = "tz-guest-cart";
    private const int MaxLines = 50;

    public static List<GuestCartLine> Read(HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue(CookieName, out var value) || string.IsNullOrWhiteSpace(value))
            return new List<GuestCartLine>();

        try
        {
            var lines = JsonSerializer.Deserialize<List<GuestCartLine>>(value) ?? new List<GuestCartLine>();

            return lines
                .Where(l => l.ProductId > 0 && l.Quantity > 0)
                .GroupBy(l => l.ProductId)
                .Select(g => new GuestCartLine(g.Key, g.Sum(l => l.Quantity)))
                .Take(MaxLines)
                .ToList();
        }
        catch (JsonException)
        {
            return new List<GuestCartLine>();
        }
    }

    public static void Write(HttpContext context, IEnumerable<GuestCartLine> lines)
    {
        var list = lines.Where(l => l.Quantity > 0).Take(MaxLines).ToList();

        if (list.Count == 0)
        {
            Clear(context);
            return;
        }

        context.Response.Cookies.Append(CookieName, JsonSerializer.Serialize(list), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });
    }

    public static void Clear(HttpContext context)
        => context.Response.Cookies.Delete(CookieName);

    public static int Count(HttpContext context)
        => Read(context).Sum(l => l.Quantity);
}
