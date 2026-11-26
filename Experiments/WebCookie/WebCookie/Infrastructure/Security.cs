using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace WebCookie.Infrastructure
{
    public static class Security
    {
        public static string EncryptDES(string _value, string _key, string _iv)
        {
            try
            {
                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    des.Key = StringToByteArray(_key);
                    des.IV = StringToByteArray(_iv);
                    //des.Padding = PaddingMode.PKCS7;
                    //des.Mode = CipherMode.CBC;

                    byte[] s = Encoding.UTF8.GetBytes(_value);

                    //ICryptoTransform desencrypt = des.CreateEncryptor();

                    MemoryStream ms = new MemoryStream();
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(s, 0, s.Length);
                        cs.FlushFinalBlock();
                    }

                    //return Convert.ToBase64String(desencrypt.TransformFinalBlock(s, 0, s.Length));
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
            catch { return _value; }
        }

        public static string DecryptDES(string _value, string _key, string _iv)
        {
            try
            {
                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    des.Key = StringToByteArray(_key);
                    des.IV = StringToByteArray(_iv);

                    byte[] s = Convert.FromBase64String(_value);

                    MemoryStream ms = new MemoryStream();
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(s, 0, s.Length);
                        cs.FlushFinalBlock();
                    }
                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
            catch { return string.Empty; }
        }

        private static byte[] StringToByteArray(string hex)
        {
            if (hex.Length % 2 == 1)
                throw new Exception("The binary key cannot have an odd number of digits");

            byte[] arr = new byte[hex.Length >> 1];

            for (int i = 0; i < hex.Length >> 1; ++i)
            {
                arr[i] = (byte)((GetHexVal(hex[i << 1]) << 4) + (GetHexVal(hex[(i << 1) + 1])));
            }

            return arr;
        }

        private static int GetHexVal(char hex)
        {
            int val = (int)hex;
            //For uppercase A-F letters:
            return val - (val < 58 ? 48 : 55);
            //For lowercase a-f letters:
            //return val - (val < 58 ? 48 : 87);
            //Or the two combined, but a bit slower:
            //return val - (val < 58 ? 48 : (val < 97 ? 55 : 87));
        }
    }
}