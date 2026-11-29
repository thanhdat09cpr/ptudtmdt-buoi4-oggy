using System.Text.Json;
using MSSV31241026984_NguyenThanhDat.Models;

namespace MSSV31241026984_NguyenThanhDat.Extensions;

public static class CartSessionExtensions
{
    private const string CartKey = "MovieStore.Cart";

    public static List<CartSessionItem> GetCart(this ISession session)
    {
        var json = session.GetString(CartKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<CartSessionItem>>(json) ?? [];
        }
        catch (JsonException)
        {
            session.Remove(CartKey);
            return [];
        }
    }

    public static void SetCart(this ISession session, IReadOnlyCollection<CartSessionItem> items)
    {
        if (items.Count == 0)
        {
            session.Remove(CartKey);
            return;
        }

        session.SetString(CartKey, JsonSerializer.Serialize(items));
    }
}
