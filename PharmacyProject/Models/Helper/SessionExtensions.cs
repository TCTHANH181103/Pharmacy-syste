using ApplicationLayer.DTO;
using EmailServices.Models;
using System.Globalization;
using System.Text;

namespace PharmacyProject.Models.Helper
{
    public static class SessionExtensions
    {
        public static void SetDecimal(this ISession s, string key, decimal value) =>
            s.SetString(key, value.ToString(CultureInfo.InvariantCulture));

        public static decimal? GetDecimal(this ISession s, string key)
        {
            var str = s.GetString(key);
            return decimal.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out var v)
                ? v : null;
        }
    }
}
