using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public static class StringExtensions
    {
        public static string ToCamelCase(this string str) { return str.ToCamelCase(); }
        public static string Truncate(this string str, int maxLength)
        {

            if (string.IsNullOrEmpty(str)) return str;

            return str.Length <= maxLength ? str : str.Substring(0, maxLength);
        }

        public static bool IsBase64String(this string str)
        {
            try
            {
                string[] jwtParts = str.Split('.');

                for (int i = 0; i < jwtParts.Length; i++)
                {
                    string decodedString = Encoding.UTF8.GetString(Convert.FromBase64String(jwtParts[i]));
                    Console.WriteLine($"Part {i + 1}: {decodedString}");
                }
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
        public static JwtSecurityToken? IsJwt(this string str)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtSecurityToken = handler.ReadJwtToken(str);
                return jwtSecurityToken;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
