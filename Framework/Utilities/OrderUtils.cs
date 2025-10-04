using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Utilities
{
    public class OrderUtils
    {
        private const string CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        public static string OrderIdGenerate(int length = 10)
        {
            string result = "";
            Random random = new();
            for (int i = 0; i < length; i++)
            {
                result += CHARS[random.Next(0, CHARS.Length - 1)];
            }
            return result;
        }
    }
}
