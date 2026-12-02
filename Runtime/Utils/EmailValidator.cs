using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Vtcong.Utils
{
    public static class EmailValidator
    {
        /// <summary>
        /// True if email is valid, false otherwise.
        /// </summary>
        /// <param name="emailString">Email address.</param>
        /// <returns></returns>
        public static bool IsValidEmail(string emailString)
        {
            if (string.IsNullOrEmpty(emailString)) { return false; }

            // đổi tên miền Unicode sang ASCII; cờ lỗi là biến cục bộ để gọi từ nhiều thread không ghi đè lẫn nhau
            bool invalid = false;
            emailString = Regex.Replace(emailString, @"(@)(.+)$", match =>
            {
                try
                {
                    return match.Groups[1].Value + new IdnMapping().GetAscii(match.Groups[2].Value);
                }
                catch (Exception)
                {
                    invalid = true;
                    return match.Value;
                }
            }, RegexOptions.None);

            if (invalid) { return false; }

            return Regex.IsMatch(emailString,
                                 @"^(?("")("".+?(?<!\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                                 @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                                 RegexOptions.IgnoreCase);
        }
    }
}
