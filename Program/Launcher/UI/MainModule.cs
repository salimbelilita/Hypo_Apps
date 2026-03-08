using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using Aemsoft.Hypo.Common;
using Aemsoft.Hypo.Data;


//using LOG = Aemsoft.Hypo.Logger;

namespace Launcher.UI
{
    class MainModule
    {
        #region Declarations

        static private string CredentialsXMLFileName;
        static private string ActionLogFileName;
        static private DESCryptoServiceProvider EncryptionKey;

        private const string MSG_SOURCE = "Launcher.UI.SetPassword.MainModule";
        #endregion
        
        //Knight258!  LMSDEVLAUNCHER

        static public bool init()
        {
    
            try
            {
                CredentialsXMLFileName = System.Configuration.ConfigurationManager.AppSettings["credentials_xml_filename"] + "";
                ActionLogFileName = System.Configuration.ConfigurationManager.AppSettings["action_log_filename"] + "";
                EncryptionKey = new DESCryptoServiceProvider();
                
                EncryptionKey.Key = System.Text.ASCIIEncoding.ASCII.GetBytes("MCAP2007");
                EncryptionKey.IV = System.Text.ASCIIEncoding.ASCII.GetBytes("LMS82008");

                return true;
            }
            catch (Exception ex)
            {
                //LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                throw ex;
            }
        }

        #region Credentials
        static public string encrypt(string p_string)
        {
            CryptoStream l_enc_stream = null;
            System.IO.MemoryStream l_ms = null;
            System.IO.StreamWriter l_sw = null;
            byte[] l_buffer;
            StringBuilder l_sb = null;
            try
            {
                l_ms = new System.IO.MemoryStream();
                l_enc_stream = new CryptoStream(l_ms,
                                                EncryptionKey.CreateEncryptor(),
                                                CryptoStreamMode.Write);
                l_sw = new System.IO.StreamWriter(l_enc_stream);
                l_sw.WriteLine(p_string);
                l_sw.Close();
                l_enc_stream.Close();
                l_buffer = l_ms.ToArray();
                l_ms.Close();
                l_sb = new StringBuilder(l_buffer.Length);
                for (int i = 0; i < l_buffer.Length; i++)
                {
                    l_sb.Append((char)l_buffer[i]);
                }
                return l_sb.ToString();
            }
            finally
            {
                if (l_enc_stream != null)
                {
                    l_enc_stream.Dispose();
                    l_enc_stream = null;
                }
                if (l_sw != null)
                {
                    l_sw.Dispose();
                    l_sw = null;
                }
                if (l_ms != null)
                {
                    l_ms.Dispose();
                    l_ms = null;
                }
                if (l_sb != null)
                {
                    l_sb.Length = 0;
                    l_sb = null;
                }
            }
        }

        static public FunctionResult<bool> SetCredentialPassword(string p_credential_id, string p_password)
        {
          
            System.Xml.XmlDocument l_xml = null;
            System.Xml.XmlNode l_xml_node_parent = null;
            System.Xml.XmlNode l_xml_node = null;
            FunctionResult<bool> l_result = new FunctionResult<bool>(FunctionResultInitValue.SystemError);
            try
            {
                l_xml = new System.Xml.XmlDocument();
                l_xml.Load(CredentialsXMLFileName);
                l_xml_node_parent = l_xml.SelectSingleNode("/root/credential[@id = '"
                                                         + p_credential_id + "']");
                if (l_xml_node_parent == null)
                {
                    l_result.ErrorMessageID = "credential_not_found";
                    l_result.ErrorMessage = "Credential '" + p_credential_id + "' not found!";
                    return l_result;
                }
                l_xml_node = l_xml_node_parent.SelectSingleNode("password");
                if (l_xml_node == null)
                {
                    l_xml_node = l_xml.CreateElement("password");
                    l_xml_node_parent.AppendChild(l_xml_node);
                }
                l_xml_node.InnerText = encrypt(p_password);
                l_xml.Save(CredentialsXMLFileName);
                l_result.Result = true;
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                l_result.ErrorMessage = ex.Message;
                throw ex;
            }
            finally
            {
                l_xml = null;
                l_xml_node_parent = null;
                l_xml_node = null;
            }
        }
        #endregion

        #region Logs       
        static public FunctionResult<bool> LogAction(string p_user_type,
                                                     string p_user_id,
                                                     string p_action,
                                                     string p_object_type,
                                                     string p_object_id,
                                                     string p_description)
        {

            FunctionResult<bool> l_result = new FunctionResult<bool>(FunctionResultInitValue.SystemError);
            string l_log;
            try
            {
                l_log = "<log time=\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ms") + "\" "
                      + "user_type=\"" + System.Web.HttpUtility.HtmlEncode(p_user_type) + "\" "
                      + "user_id=\"" + System.Web.HttpUtility.HtmlEncode(p_user_id) + "\" "
                      + "action=\"" + System.Web.HttpUtility.HtmlEncode(p_action) + "\" "
                      + "object_type=\"" + System.Web.HttpUtility.HtmlEncode(p_object_type) + "\" "
                      + "object_id=\"" + System.Web.HttpUtility.HtmlEncode(p_object_id) + "\" "
                      + "description=\"" + System.Web.HttpUtility.HtmlEncode(p_description) + "\" "
                      + "id=\"" + Guid.NewGuid().ToString() + "\" />\r\n";
                System.IO.File.AppendAllText(ActionLogFileName, l_log);

                l_result.ErrorMessageID = "";
                l_result.Result = true;
                return l_result;
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                return l_result;
            }
            finally
            {
            }
        }
        #endregion
    }
}
