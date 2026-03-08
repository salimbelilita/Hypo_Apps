using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace Aemsoft.Hypo.Data
{
    public  class Protection
    {
        static private DESCryptoServiceProvider EncryptionKey;

        public  Protection()
            {
                init();
            }

        private  static bool init()
        {            
            try
            {                
                EncryptionKey = new DESCryptoServiceProvider();
                EncryptionKey.Key = System.Text.ASCIIEncoding.ASCII.GetBytes("MCAP2007");
                EncryptionKey.IV = System.Text.ASCIIEncoding.ASCII.GetBytes("LMS82008");

                return true;
            }
            catch (Exception ex)
            {
                string strError = ex.Message;
                throw ex;
            }
        }

        public string Decrypt(string strString)
        {
            System.IO.MemoryStream ms = null;
            CryptoStream enc_stream = null;
            System.IO.StreamReader sr = null;
            byte[] l_cypher_text;
            string s;
            try
            {
                l_cypher_text = new byte[strString.Length];
                for (int i = 0; i < strString.Length; i++)
                {
                    l_cypher_text[i] = (byte)strString[i];
                }

                ms = new System.IO.MemoryStream(l_cypher_text);

                enc_stream = new CryptoStream(ms,
                                                EncryptionKey.CreateDecryptor(),
                                                CryptoStreamMode.Read);

                sr = new System.IO.StreamReader(enc_stream);

                s = sr.ReadToEnd();

                sr.Close();
                enc_stream.Close();
                ms.Close();
                s = s.Replace("\r", "");
                s = s.Replace("\n", "");
                return s;
            }
            finally
            {
                if (enc_stream != null)
                {
                    enc_stream.Dispose();
                    enc_stream = null;
                }
                if (sr != null)
                {
                    sr.Dispose();
                    sr = null;
                }
                if (ms != null)
                {
                    ms.Dispose();
                    ms = null;
                }
            }
        }

        public string Encrypt(string p_string)
        {
            CryptoStream enc_stream = null;
            System.IO.MemoryStream ms = null;
            System.IO.StreamWriter sw = null;
            byte[] buffer;
            StringBuilder sb = null;
            try
            {
                ms = new System.IO.MemoryStream();
                enc_stream = new CryptoStream(ms,
                                                EncryptionKey.CreateEncryptor(),
                                                CryptoStreamMode.Write);
                sw = new System.IO.StreamWriter(enc_stream);
                sw.WriteLine(p_string);
                sw.Close();
                enc_stream.Close();
                buffer = ms.ToArray();
                ms.Close();
                sb = new StringBuilder(buffer.Length);
                for (int i = 0; i < buffer.Length; i++)
                {
                    sb.Append((char)buffer[i]);
                }
                return sb.ToString();
            }
            finally
            {
                if (enc_stream != null)
                {
                    enc_stream.Dispose();
                    enc_stream = null;
                }
                if (sw != null)
                {
                    sw.Dispose();
                    sw = null;
                }
                if (ms != null)
                {
                    ms.Dispose();
                    ms = null;
                }
                if (sb != null)
                {
                    sb.Length = 0;
                    sb = null;
                }
            }
        }
    }
}
