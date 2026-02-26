using System.Globalization;
using System.Text;

namespace ApplicationLayer.Helpers
{
    public static class StringHelper
    {
        /// <summary>
        /// Chuyển đổi chuỗi tiếng Việt có dấu sang không dấu
        /// </summary>
        public static string RemoveVietnameseDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Normalize Unicode string to decomposed form (NFD)
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                // Lấy Unicode category của ký tự
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                
                // Chỉ thêm các ký tự không phải là dấu (NonSpacingMark)
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            // Convert back to composed form (NFC) và xử lý các ký tự đặc biệt của tiếng Việt
            var result = stringBuilder.ToString().Normalize(NormalizationForm.FormC);
            
            // Xử lý các ký tự đặc biệt
            result = result.Replace('Đ', 'D').Replace('đ', 'd');
            
            return result;
        }

        /// <summary>
        /// So sánh 2 chuỗi tiếng Việt bỏ qua dấu
        /// </summary>
        public static bool ContainsIgnoreDiacritics(string source, string keyword, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(keyword))
                return false;

            var normalizedSource = RemoveVietnameseDiacritics(source);
            var normalizedKeyword = RemoveVietnameseDiacritics(keyword);

            return normalizedSource.Contains(normalizedKeyword, comparison);
        }
    }
}
