using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Security.Cryptography;
using System.Text;



namespace CTVAMIL_2.Helpers
{
    public class AmilED
    {

        // Use DES CryptoService with Private key pair
        private string domainS2 = System.Web.Configuration.WebConfigurationManager.AppSettings["DomainS2"].ToString();
        private byte[] mIV = {
            0x52,
            0x93,
            0x27,
            0xfd,
            0xae,
            0x25,
            0x29,
            0xbc
        };

        private byte[] mkey = { };

        public string Decrypt(string stringToDecrypt, string salt)
        {
            //string strSalt = Strings.Left(Strings.UCase(salt), 4) + Strings.Left(domainS2, 4);
            string strSalt = salt.Substring(0, 4) + domainS2.Substring(0, 4);
            byte[] inputByteArray = new byte[stringToDecrypt.Length + 1];
            // Note: The DES CryptoService only accepts certain key byte lengths
            // We are going to make things easy by insisting on an 8 byte legal key length

            try
            {
                //mkey = System.Text.Encoding.UTF8.GetBytes(Strings.Left(strSalt, 8));
                //mkey = System.Text.Encoding.UTF8.GetBytes(strSalt.Substring(0,8));
                mkey = System.Text.Encoding.UTF8.GetBytes(strSalt);
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                // we have a base 64 encoded string so first must decode to regular unencoded (encrypted) string
                inputByteArray = Convert.FromBase64String(stringToDecrypt);
                // now decrypt the regular string
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(mkey, mIV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                System.Text.Encoding encoding = System.Text.Encoding.UTF8;
                return encoding.GetString(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public string Encrypt(string stringToEncrypt, string salt)
        {
            //string strSalt = Strings.Left(Strings.UCase(salt), 4) + Strings.Left(domainS2, 4);
            //stringToEncrypt = Strings.Replace(stringToEncrypt, " ", "");
            //stringToEncrypt = Strings.Replace(stringToEncrypt, "-", "");
            string strSalt = salt.Substring(0, 4) + domainS2.Substring(0, 4);
            stringToEncrypt = stringToEncrypt.Replace(" ", "");
            stringToEncrypt = stringToEncrypt.Replace("-", "");
            try
            {
                //mkey = System.Text.Encoding.UTF8.GetBytes(Strings.Left(strSalt, 8));
                mkey = System.Text.Encoding.UTF8.GetBytes(strSalt.Substring(0, 8));
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                // convert our input string to a byte array
                byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
                //now encrypt the bytearray
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(mkey, mIV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                // now return the byte array as a "safe for XMLDOM" Base64 String
                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
    }
}