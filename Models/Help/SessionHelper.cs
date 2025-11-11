using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace EasyShop_Identity.Models.Help
{
    public static class SessionHelper
    {
        // ✅ Sauvegarde un objet dans la session (ex: panier)
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // ✅ Récupère un objet depuis la session
        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
