using System.Text.RegularExpressions;

namespace Vtcong.Utils
{
    public static class IPValidator
    {
        private const string Octet = "(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)";
        private static readonly Regex IPv4 = new Regex($@"^{Octet}\.{Octet}\.{Octet}\.{Octet}$");

        /// <summary>
        /// True nếu cả chuỗi là một địa chỉ IPv4 hợp lệ.
        /// </summary>
        /// <param name="str">IP string to be checked.</param>
        public static bool IsValidIPAddress(string str)
        {
            return !string.IsNullOrEmpty(str) && IPv4.IsMatch(str);
        }
    }
}
