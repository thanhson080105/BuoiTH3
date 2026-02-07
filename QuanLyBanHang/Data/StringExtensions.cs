using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

namespace QuanLyBanHang.Forms
{
    public static class StringExtensions
    {
        public static string GenerateSlug(this string phrase)
        {
            // Bỏ dấu tiếng Việt
            string str = phrase.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var ch in str)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (category != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }

            str = sb.ToString().Normalize(NormalizationForm.FormC).ToLower();

            // Chỉ giữ chữ, số và khoảng trắng
            str = Regex.Replace(str, @"[^a-z0-9\s-]", "");

            // Gom khoảng trắng
            str = Regex.Replace(str, @"\s+", " ").Trim();

            // Thay khoảng trắng bằng "-"
            str = str.Replace(" ", "-");

            return str;
        }
    }
}
