using System.Globalization;
using System.Text.Json;

namespace Authentication.Extensions
{
    public static class ParseExtension
    {
        public static T? Parse<T>(this JsonElement source)
        {
            try
            {
                var text = source.ValueKind == JsonValueKind.String ? source.GetString() : source.GetRawText();
                return (T?)Convert.ChangeType(text, typeof(T), CultureInfo.InvariantCulture);
            }
            catch
            {
                return default;
            }
        }
    }
}
