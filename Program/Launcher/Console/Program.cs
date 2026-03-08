using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using Aemsoft.Hypo.Common;

using Aemsoft.Hypo.Logger;

using LOG = Aemsoft.Hypo.Logger;

namespace Launcher.Console
{
    public struct PermissionStruct
    {
        public string UserID;
        public bool   Authorized;
        public string ApplicationPath;
        public string WorkingDirectory;
        public string CredentialUser;
        public string CredentialPassword;
    }
    
    class Program
    {
        #region Declarations

        static private string UsersXMLFileName;
        static private string ApplicationsXMLFileName;
        static private string CredentialsXMLFileName;
        static private string PermissionsXMLFileName;
        static private string ActionLogFileName;
        static private string ConsoleWorkingDirectory;

        static private DESCryptoServiceProvider EncryptionKey;

        private const string MSG_SOURCE = "Launcher.Console.Program";
        #endregion

        static void Main(string[] args)
        {
            const string name = "Main";
            FunctionResult<PermissionStruct> result_permission;
            FunctionResult<string> result_string;
            string window_user;
            string command;
            try
            {
                if (args.Length == 0)
                {
                   // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", "Program has been called without argument!");
                    return;
                }
                init();
                window_user = Environment.UserName;
                command = args[0];              
                //Environment.CurrentDirectory = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase).Replace("file:\\", "");
                Environment.CurrentDirectory = ConsoleWorkingDirectory ;                
                result_permission = GetPermission(window_user, command);
                if (result_permission.Result.Authorized)
                {
                    result_string = GetApplicationPath(command);
                    runShell(result_string.Result, "",
                             result_permission.Result.WorkingDirectory,
                             result_permission.Result.CredentialUser,
                             result_permission.Result.CredentialPassword);
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                throw ex;            
            }
        }

        static bool init()
        {
            const string name = "init";
            try
            {
                UsersXMLFileName = System.Configuration.ConfigurationManager.AppSettings["users_xml_filename"] + "";
                ApplicationsXMLFileName = System.Configuration.ConfigurationManager.AppSettings["applications_xml_filename"] + "";
                CredentialsXMLFileName = System.Configuration.ConfigurationManager.AppSettings["credentials_xml_filename"] + "";
                PermissionsXMLFileName = System.Configuration.ConfigurationManager.AppSettings["permissions_xml_filename"] + "";
                ActionLogFileName = System.Configuration.ConfigurationManager.AppSettings["action_log_filename"] + "";
                ConsoleWorkingDirectory = System.Configuration.ConfigurationManager.AppSettings["console_working_directory"] + "";

                EncryptionKey = new DESCryptoServiceProvider();
                EncryptionKey.Key = System.Text.ASCIIEncoding.ASCII.GetBytes("MCAP2007");
                EncryptionKey.IV = System.Text.ASCIIEncoding.ASCII.GetBytes("LMS82008");
                return true;
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                throw ex;
            }
        }

        static private bool runShell(string p_command,
                                     string p_arguments,
                                     string p_working_directory,
                                     string p_user_name,
                                     string p_password)
        {
            const string name = "runShell";
            System.Diagnostics.Process process = null;
            System.Security.SecureString ss = null;
            string l_Domain = Environment.UserDomainName;
            try
            {
                process = new System.Diagnostics.Process();
                process.StartInfo.FileName         = p_command;
                process.StartInfo.Arguments        = p_arguments;
                process.StartInfo.CreateNoWindow   = false;
                process.StartInfo.ErrorDialog      = false;
                process.StartInfo.WorkingDirectory = p_working_directory;
                process.StartInfo.UseShellExecute  = false;
                
                process.StartInfo.Domain = l_Domain ;   

                if (p_user_name.Length > 0)
                {
                    process.StartInfo.UserName = p_user_name;

                    ss = new System.Security.SecureString();
                    for (int i = 0; i < p_password.Length; i++)
                    {
                        ss.AppendChar(p_password[i]);
                    }
                    process.StartInfo.Password = ss;
                }
                process.Start();
            
                LogAction("user", p_user_name, "execute", "application", p_command, "");
                
                //l_process.WaitForExit();
                //l_result = l_process.ExitCode == 0;

                return true;
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                return false;
            }
            finally
            {
                if (process != null)
                {
                    process.Close();
                    process.Dispose();
                    process = null;
                }
                if (ss != null)
                {
                    ss.Dispose();
                    ss = null;
                }
            }
        }

        #region Users

        #endregion

        #region Applications
        static public FunctionResult<string> GetApplicationPath(string p_application_id)
        {
            const string l_my_name = "GetApplicationPath";
            System.Xml.XmlDocument l_xml = null;
            System.Xml.XmlNode l_xml_node = null;
            FunctionResult<string> l_result = new FunctionResult<string>(FunctionResultInitValue.SystemError);
            try
            {
                l_xml = new System.Xml.XmlDocument();
                l_xml.Load(ApplicationsXMLFileName);
                l_xml_node = l_xml.SelectSingleNode("/root/application[@id = '"
                                                  + p_application_id + "']");
                if (l_xml_node == null)
                {
                    l_result.ErrorMessageID = "application_not_found";
                    l_result.ErrorMessage = "Application '" + p_application_id + "' not found!";
                    return l_result;
                }
                l_xml_node = l_xml_node.SelectSingleNode("path");
                if (l_xml_node == null)
                {
                    l_result.ErrorMessageID = "invalid_node";
                    l_result.ErrorMessage = "path attribute is not set for the Application '" + p_application_id + "'!";
                    return l_result;
                }
                l_result.Result = l_xml_node.InnerText;
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                l_result.ErrorMessage = ex.Message;
                throw ex;
            }
            finally
            {
                l_xml = null;
                l_xml_node = null;
            }
        }

        static public FunctionResult<string> GetWorkingDirectory(string p_application_id)
        {
            const string l_my_name = "GetWorkingDirectory";
            System.Xml.XmlDocument l_xml = null;
            System.Xml.XmlNode l_xml_node = null;
            FunctionResult<string> l_result = new FunctionResult<string>(FunctionResultInitValue.SystemError);
            try
            {
                l_xml = new System.Xml.XmlDocument();
                l_xml.Load(ApplicationsXMLFileName);
                l_xml_node = l_xml.SelectSingleNode("/root/application[@id = '"
                                                  + p_application_id + "']");
                if (l_xml_node == null)
                {
                    l_result.ErrorMessageID = "application_not_found";
                    l_result.ErrorMessage = "Application '" + p_application_id + "' not found!";
                    return l_result;
                }
                l_xml_node = l_xml_node.SelectSingleNode("working_directory");
                if (l_xml_node == null)
                {
                    l_result.ErrorMessageID = "invalid_node";
                    l_result.ErrorMessage = "working_directory attribute is not set for the Application '" + p_application_id + "'!";
                    return l_result;
                }
                l_result.Result = l_xml_node.InnerText;
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                l_result.ErrorMessage = ex.Message;
                throw ex;
            }
            finally
            {
                l_xml = null;
                l_xml_node = null;
            }
        }
        #endregion

        #region Credentials

        static string Decrypt(string p_string)
        {
            System.IO.MemoryStream l_ms = null;
            CryptoStream l_enc_stream = null;
            System.IO.StreamReader l_sr = null;
            byte[] l_cypher_text;
            string s;
            try
            {
                l_cypher_text = new byte[p_string.Length];
                for (int i = 0; i < p_string.Length; i++)
                {
                    l_cypher_text[i] = (byte)p_string[i];
                }
                l_ms = new System.IO.MemoryStream(l_cypher_text);

                l_enc_stream = new CryptoStream(l_ms,
                                                EncryptionKey.CreateDecryptor(),
                                                CryptoStreamMode.Read);

                l_sr = new System.IO.StreamReader(l_enc_stream);

                s = l_sr.ReadToEnd();

                l_sr.Close();
                l_enc_stream.Close();
                l_ms.Close();
                s = s.Replace("\r", "");
                s = s.Replace("\n", "");
                return s;
            }
            finally
            {
                if (l_enc_stream != null)
                {
                    l_enc_stream.Dispose();
                    l_enc_stream = null;
                }
                if (l_sr != null)
                {
                    l_sr.Dispose();
                    l_sr = null;
                }
                if (l_ms != null)
                {
                    l_ms.Dispose();
                    l_ms = null;
                }
            }
        }

        static public FunctionResult<string> GetCredentialPassword(string p_credential_id)
        {
            const string l_my_name = "GetCredentialPassword";
            System.Xml.XmlDocument l_xml = null;
            System.Xml.XmlNode l_xml_node = null;
            FunctionResult<string> l_result = new FunctionResult<string>(FunctionResultInitValue.SystemError);
            try
            {
                l_xml = new System.Xml.XmlDocument();
                l_xml.Load(CredentialsXMLFileName);
                l_xml_node = l_xml.SelectSingleNode("/root/credential[@id = '"
                                                  + p_credential_id + "']");
                if (l_xml_node == null)
                {
                    l_result.ErrorMessageID = "credential_not_found";
                    l_result.ErrorMessage = "Credential '" + p_credential_id + "' not found!";
                    return l_result;
                }
                l_xml_node = l_xml_node.SelectSingleNode("password");
                if (l_xml_node == null)
                {
                    l_result.ErrorMessageID = "invalid_node";
                    l_result.ErrorMessage = "password attribute is not set for the Credential '" + p_credential_id + "'!";
                    return l_result;
                }
                l_result.Result = Decrypt(l_xml_node.InnerText);
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                l_result.ErrorMessage = ex.Message;
                throw ex;
            }
            finally
            {
                l_xml = null;
                l_xml_node = null;
            }
        }
        #endregion

        #region Permissions
        static public FunctionResult<PermissionStruct> GetPermission(string p_user_id,
                                                                     string p_application_id)
        {
            const string l_my_name = "GetPermission";
            System.Xml.XmlDocument l_xml = null;
            System.Xml.XmlNode l_xml_node = null;
            FunctionResult<PermissionStruct> l_result = new FunctionResult<PermissionStruct>(FunctionResultInitValue.SystemError);
            FunctionResult<string> l_result_string;
            try
            {
                l_xml = new System.Xml.XmlDocument();
                l_xml.Load(PermissionsXMLFileName);
                l_xml_node = l_xml.SelectSingleNode("/root/permission[@user_id = '"
                                                  + p_user_id + "' and @application_id = '"
                                                  + p_application_id + "']");
                if (l_xml_node == null)
                {
                    LogAction("user", p_user_id, "access denied", "application", p_application_id, "no permission");
                    l_result.Result.Authorized = false;
                    l_result.ErrorMessageID = "";
                    return l_result;
                }
                if (l_xml_node.Attributes["credential_id"] != null)
                {
                    l_result.Result.CredentialUser = l_xml_node.Attributes["credential_id"].Value;
                }
                l_result.Result.UserID = p_user_id;

                l_result_string = GetApplicationPath(p_application_id);
                if (l_result_string.ErrorMessageID.Length > 0)
                {
                    l_result.ErrorMessageID = l_result_string.ErrorMessageID;
                    l_result.ErrorMessage = l_result_string.ErrorMessage;
                    return l_result;
                }
                l_result.Result.ApplicationPath = l_result_string.Result;

                l_result_string = GetWorkingDirectory(p_application_id);
                if (l_result_string.ErrorMessageID.Length > 0)
                {
                    l_result.ErrorMessageID = l_result_string.ErrorMessageID;
                    l_result.ErrorMessage = l_result_string.ErrorMessage;
                    return l_result;
                }
                l_result.Result.WorkingDirectory = l_result_string.Result;

                if (l_result.Result.CredentialUser.Length > 0)
                {
                    l_result_string = GetCredentialPassword(l_result.Result.CredentialUser);
                    if (l_result_string.ErrorMessageID.Length > 0)
                    {
                        l_result.ErrorMessageID = l_result_string.ErrorMessageID;
                        l_result.ErrorMessage = l_result_string.ErrorMessage;
                        return l_result;
                    }
                    l_result.Result.CredentialPassword = l_result_string.Result;
                }
                LogAction("user", p_user_id, "access authorized", "application", p_application_id, "");
                l_result.Result.Authorized = true;
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                l_result.ErrorMessage = ex.Message;
                throw ex;
            }
            finally
            {
                l_xml = null;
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
            const string l_my_name = "LogAction";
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
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                return l_result;
            }
            finally
            {
            }
        }
        #endregion
    }

}
