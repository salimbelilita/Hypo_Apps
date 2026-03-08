using System;
using System.Data;
using System.Configuration;
using Aemsoft.Hypo.Common;

namespace Aemsoft.Hypo.Logger
{
    public static class Logger
    {
        #region Declarations

        public static string g_LogPath = "";
        public static string g_ComputerName = "";        
        public static string g_AppExeName = "";
        public static string g_EmailRecipient = "";
        public static bool   g_SendEmail = false;     
        public static string g_HostName = "";
        private  static string m_strSendLogFilename = "";        
        public static System.Collections.Generic.Dictionary<string, string> Messages;
        public static System.Collections.Generic.Dictionary<string, string> MessageIDs;

        private const string PROJECT_ID = "Aemsoft.Hypo.Logger";
        private const string MSG_SOURCE = PROJECT_ID + ".Logger";
        #endregion

        #region Constructor

        static Logger()
        {
            Init();
        }
        
        #endregion

        public static string SendLogFilename
        {
            get
            {
                return m_strSendLogFilename;
            }

            set
            {
                m_strSendLogFilename = value;
            }

        } 

        #region Methods

        public static void Dispose()
        {
            if (Messages != null)
            {
                Messages.Clear();
                Messages = null;
            }
            if (MessageIDs != null)
            {
                MessageIDs.Clear();
                MessageIDs = null;
            }
        }
     
        public   static void Init()
        {
            
            try
            {
                g_AppExeName = PROJECT_ID;
                g_ComputerName = System.Environment.MachineName;               
                Messages = new System.Collections.Generic.Dictionary<string, string>(1024);
                MessageIDs = new System.Collections.Generic.Dictionary<string, string>(1024);
                loadAppSettings();
            }
            catch (Exception ex)
            {
                string strMsgError = ex.Message; 
                throw ex;
            }
        }

        private static void loadAppSettings()
        {
            g_LogPath = System.Configuration.ConfigurationManager.AppSettings["log_path"] + "";
            if (!g_LogPath.EndsWith("\\"))
            {
                g_LogPath += "\\";
            }
            g_EmailRecipient = System.Configuration.ConfigurationManager.AppSettings["email_recipients"] + "";            
            g_HostName = System.Configuration.ConfigurationManager.AppSettings["email_hostname"] + "";           
            g_SendEmail = System.Configuration.ConfigurationManager.AppSettings["send_email"] + "" == "1";
        }

        #endregion

        #region LogError

        public static bool LogError(
                                    string p_source, 
                                    string p_subject, 
                                    string p_message, 
                                    ErrorLevelConst p_level,
                                    string p_workstation_id, 
                                    bool p_send_email
                                   )
        {
            string l_log_file_name;
            try
            {  
                l_log_file_name = g_LogPath + g_AppExeName + " " + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
                System.IO.File.AppendAllText(l_log_file_name,
                                             "<error>\r\n"
                                             + "  <time><![CDATA[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ms") + "]]></time>\r\n"
                                             + "  <project_id><![CDATA[" + PROJECT_ID + "]]></project_id>\r\n"
                                             + "  <source_id><![CDATA[" + p_source + "]]></source_id>\r\n"
                                             + "  <level><![CDATA[" + p_level + "]]></level>\r\n"
                                             + "  <subject><![CDATA[" + p_subject + "]]></subject>\r\n"
                                             + "  <message><![CDATA[" + p_message + "]]></message>\r\n"
                                             + "  <server_id><![CDATA[" + g_ComputerName + "]]></server_id>\r\n"
                                             + "  <workstation_id><![CDATA[" + p_workstation_id + "]]></workstation_id>\r\n"
                                             + "  <uid><![CDATA[" + Guid.NewGuid().ToString() + "]]></uid>\r\n"
                                             + "</error>");
                if (p_send_email && g_SendEmail)
                {
                    SendEmail(g_AppExeName + "@" + g_ComputerName, g_EmailRecipient,
                              p_subject + " (" + p_source + ")", p_message, "", "",
                              System.Net.Mail.MailPriority.Normal, false,
                              ErrorBehaviorConst.IgnoreError);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool LogError(string p_source, string p_subject, string p_message, ErrorLevelConst p_level)
        {
            return LogError(p_source, p_subject, p_message, ErrorLevelConst.Low, "", true);
        }

        public static bool LogError(string p_source, string p_subject, string p_message)
        {
            return LogError(p_source, p_subject, p_message, ErrorLevelConst.Low, "", false);
        }

        public static string ComputerName()
        {
            return g_ComputerName;
        }
        #endregion
        
        #region SendEmail

        public static bool IsValidMail(string p_email)
        {
            System.Net.Mail.MailAddress l_mail = null;
            try
            {
                l_mail = new System.Net.Mail.MailAddress(p_email);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                l_mail = null;
            }
        }

        public static bool SendEmail(string p_from, 
                                     string p_to, 
                                     string p_subject, 
                                     string p_body,
                                     string p_cc, 
                                     string p_attachments,
                                     System.Net.Mail.MailPriority p_priority,
                                     bool p_isbodyhtml, 
                                     ErrorBehaviorConst p_error_behavior)
        {
            const string l_my_name = "SendEmail";

            System.Net.Mail.MailMessage m;            
            System.Net.Mail.SmtpClient s;   
            string[] l_attachments;

            try
            {
                if (g_EmailRecipient == "")
                {
                    LogError(MSG_SOURCE + "." + l_my_name, "error", "Recipient email is missing!" , ErrorLevelConst.Critical);
                    return false;
                }
                if (p_to.Length == 0) p_to = g_EmailRecipient;
                if (p_cc.Length == 0) p_cc = g_EmailRecipient;
                m = new System.Net.Mail.MailMessage(p_from, p_to, p_subject, p_body);
                l_attachments = p_attachments.Split('*');
                for (int i = 0; i <= l_attachments.Length - 1; i++)
                {
                    if (l_attachments[i].Length > 0 && System.IO.File.Exists(l_attachments[i]))
                    {
                        m.Attachments.Add(new System.Net.Mail.Attachment(l_attachments[i]));
                    }
                }
                m.Priority = p_priority;
                m.IsBodyHtml = p_isbodyhtml;
                m.CC.Add(p_cc);
                s = new System.Net.Mail.SmtpClient();
                s.Host = g_HostName;
                if (g_HostName == "")
                {
                    LogError(MSG_SOURCE + "." + l_my_name, "error", "Host name email is missing!");
                    return false;

                }
                s.Send(m);
                return true;
            }
            catch (Exception ex)
            {
                LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return false;
            }
        }

        public static bool SendEmail(string p_from, 
                                     string p_to, 
                                     string p_subject, 
                                     string p_body,
                                     string p_cc, 
                                     string[] p_attachments,
                                     System.Net.Mail.MailPriority p_priority,
                                     bool p_isbodyhtml, 
                                     ErrorBehaviorConst p_error_behavior)
        {
            const string l_my_name = "SendEmail (2)";
            System.Net.Mail.MailMessage m = null;
            System.Net.Mail.SmtpClient s = null;
            string[] l_recipients;
            try
            {
                if (p_to.Length == 0)
                {
                    LogError(MSG_SOURCE + "." + l_my_name, "error", "Recipient email is missing!");
                    return false;
                }
                m = new System.Net.Mail.MailMessage();
                m.From = new System.Net.Mail.MailAddress(p_from);
                l_recipients = p_to.Split(';');
                for (int i = 0; i < l_recipients.Length; i++)
                {
                    if (l_recipients[i].Length > 0 && IsValidMail(l_recipients[i]))
                    {
                        m.To.Add(l_recipients[i]);
                    }
                }
                m.Subject = p_subject;
                m.Body = p_body;
                if (p_attachments != null)
                {
                    for (int i = 0; i <= p_attachments.Length - 1; i++)
                    {
                        if (p_attachments[i].Length > 0 && System.IO.File.Exists(p_attachments[i]))
                        {
                            m.Attachments.Add(new System.Net.Mail.Attachment(p_attachments[i]));
                        }
                    }
                }
                m.Priority = p_priority;
                m.IsBodyHtml = p_isbodyhtml;
                if (p_cc.Length > 0)
                {
                    m.CC.Add(p_cc);
                }
                s = new System.Net.Mail.SmtpClient();
                s.Send(m);
                return true;
            }
            catch (Exception ex)
            {
                LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return false;
            }
            finally
            {
                if (m != null)
                {
                    m.Dispose();
                    m = null;
                }
                s = null;
            }
        }
    
        //SMTP server : Mail.aemsoft.com  or make it works with gmail
        //                     SMTP port : 25
        //                     Username/Password : none   

        public static bool SendEmail(string p_from, 
                                     string p_to, 
                                     string p_subject, 
                                     string p_body,
                                     string p_cc, 
                                     string[] p_attachments,
                                     System.Net.Mail.MailPriority p_priority,
                                     bool p_isbodyhtml, 
                                     string p_smtp_server, 
                                     int p_smtp_port, 
                                     string p_smtp_user,
                                     string p_smtp_password, 
                                     ErrorBehaviorConst p_error_behavior)
        {
            const string l_my_name = "SendEmail (3)";
            System.Net.Mail.MailMessage m = null;
            System.Net.Mail.SmtpClient s = null;
            System.Net.NetworkCredential l_credential = null;
            string[] l_recipients;
            try
            {
                if (p_to.Length == 0)
                {
                    LogError(MSG_SOURCE + "." + l_my_name, "error", "Recipient email is missing!");
                    return false;
                }
                if (p_smtp_server.Length == 0)
                {
                    SendEmail(p_from, p_to, p_subject, p_body, p_cc, p_attachments, p_priority, p_isbodyhtml, p_error_behavior);
                }
                m = new System.Net.Mail.MailMessage();
                m.From = new System.Net.Mail.MailAddress(p_from);
                l_recipients = p_to.Split(';');
                for (int i = 0; i < l_recipients.Length; i++)
                {
                    if (l_recipients[i].Length > 0 && IsValidMail(l_recipients[i]))
                    {
                        m.To.Add(l_recipients[i]);
                    }
                }
                m.Subject = p_subject;
                m.Body = p_body;
                if (p_attachments != null)
                {
                    for (int i = 0; i <= p_attachments.Length - 1; i++)
                    {
                        if (p_attachments[i].Length > 0 && System.IO.File.Exists(p_attachments[i]))
                        {
                            m.Attachments.Add(new System.Net.Mail.Attachment(p_attachments[i]));
                        }
                    }
                }
                m.Priority = p_priority;
                m.IsBodyHtml = p_isbodyhtml;
                if (p_cc.Length > 0)
                {
                    m.CC.Add(p_cc);
                }
                s = new System.Net.Mail.SmtpClient();
                s.Host = p_smtp_server;
                s.Port = p_smtp_port;
                if (p_smtp_user != null && p_smtp_password != null)
                {
                    l_credential = new System.Net.NetworkCredential(p_smtp_user, p_smtp_password);
                    s.Credentials = l_credential;
                }
                s.Send(m);
                return true;
            }
            catch (Exception ex)
            {
                LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return false;
            }
            finally
            {
                if (m != null)
                {
                    m.Dispose();
                    m = null;
                }
                l_credential = null;
                s = null;
            }
        }
        #endregion
      
        #region LogMethod

        
        public static  FunctionResult<bool> LogMethod(int intIndex , string strUser, string strAction, string strDescription )
        {
            //intIndex = 1 Header
            //intIndex = 0 no Header 
            //intIndex = 2 no Footer
         
            const string name = "LogMethod";
            FunctionResult<bool> l_result = new FunctionResult<bool>(FunctionResultInitValue.SystemError);
            string strLog;
            string strHeader;
            string strFooter ="" ;
            try 
            {
                if (intIndex == 1)
                {
                    strHeader = "<Trace commenced on \"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ms") + "\""+"\r\n\r\n";
                }
                else
                {
                    strHeader = "";
                }
                strLog = strHeader
                      + "\t\t User=\"" + System.Web.HttpUtility.HtmlEncode(strUser) + "\" "
                      + "Action=\"" + System.Web.HttpUtility.HtmlEncode(strAction) + "\t "
                      +  System.Web.HttpUtility.HtmlEncode(strDescription) + "\"\r\n";
                if (intIndex == 1)
                {                    
                    strFooter = "";
                }
                if (intIndex == 2)
                {
                    strFooter = "/>\r\n ";                    
                }
                strLog = strLog + strFooter ;

                string strPath = m_strSendLogFilename;
                System.IO.File.AppendAllText(strPath, strLog);

                l_result.ErrorMessageID = "";
                l_result.Result = true;
                return l_result;
            
            }
            catch (Exception ex)
            {
                LogError(MSG_SOURCE + "." + name, "error", ex.Message);
                return l_result;
            }
            finally
            {
            }
        }

        #endregion

        #region LogAction

        public static  FunctionResult<bool> LogAction(string p_user_type,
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

                string strPath = @"Logs\\" + m_strSendLogFilename;
                System.IO.File.AppendAllText(strPath, l_log);                

                l_result.ErrorMessageID = "";
                l_result.Result = true;
                return l_result;
            }
            catch (Exception ex)
            {
                 LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                 return l_result;
            }
            finally
            {
            }
        }
        #endregion        
    }
}