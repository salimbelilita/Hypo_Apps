using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Aemsoft.Hypo.Common;

using LOG = Aemsoft.Hypo.Logger;
  
namespace Aemsoft.Hypo.Data
{
    public class SQLEntity
    {
        #region Internal Fields

        public  const string  PROJECT_ID = "Aemsoft.Hypo.Data";
        private const string  MSG_SOURCE = PROJECT_ID + ".SQLEntity";

        private   string                              m_strConnectionString;       
        private   System.Data.SqlClient.SqlConnection m_Conn = null;
        private   string                              m_ServerName = string.Empty ;
        private   string                              m_DataBaseName = string.Empty;
        
        #endregion
        
        #region Constructor

        public SQLEntity(string ConnectionString)
        {            
            m_strConnectionString = ConnectionString;
            SqlUserEnv();
        }
        #endregion
        
        #region Public properties

        public virtual string  ServerName 
		{
			get
			{
				return m_ServerName;
			}
            set
            {
                m_ServerName = value;            
            }
		
		}
        
        public virtual string  DataBaseName 
		{
			get
			{
				return m_DataBaseName;
			}
            set
            {
                m_DataBaseName = value; 
            }
		
		}

        #endregion

        #region SQLServer  Methods

        private void SqlUserEnv()
        {
            System.Data.SqlClient.SqlConnection ObjConn = null;
            try
            {               
                ObjConn = new SqlConnection(m_strConnectionString);
                m_DataBaseName = ObjConn.Database;
                m_ServerName = ObjConn.DataSource;
            }
            catch (Exception ex)
            {
                string strError = ex.Message;
            }
            finally
            {
                if (ObjConn != null)
                {
                    if (ObjConn.State == System.Data.ConnectionState.Open)
                        ObjConn.Close();
                    ObjConn.Dispose();
                    ObjConn = null;
                }            
            }
        }

        public  SqlConnection GetConnection(ErrorBehaviorConst p_error_behavior)
        {
           
            try
            {
                m_Conn = new SqlConnection(m_strConnectionString);                 
                m_Conn.Open();
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_MethodName , "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return null;
            }        
            return m_Conn;
        }
        
        public  void CloseConnection()
        {  
            try
            {
                if (m_Conn != null)
                {
                    if (m_Conn.State == System.Data.ConnectionState.Open)
                        m_Conn.Close();
                    m_Conn.Dispose();
                    m_Conn = null;
                }
            }
            catch (Exception ex)
            {   
              //  LOG.LogError(MSG_SOURCE + "." + l_MethodName, "error", ex.Message);
            }
        }        

        public static System.Data.DataSet GetDataSet(string p_qry, System.Data.SqlClient.SqlConnection p_cn,
                                                     ErrorBehaviorConst p_error_behavior)
        {
        
            System.Data.SqlClient.SqlDataAdapter l_da = null;
            System.Data.DataSet l_ds = null;
            try
            {
                l_da = new System.Data.SqlClient.SqlDataAdapter(p_qry, p_cn);
                l_ds = new DataSet();
                l_da.Fill(l_ds);
                return l_ds;
            }
            catch (Exception ex)
            {
                //LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return null;
            }
            finally
            {
                if (l_da != null)
                {
                    l_da.Dispose();
                    l_da = null;
                }
            }
        }

        public static System.Data.DataTable GetDataTable(string p_qry, System.Data.SqlClient.SqlConnection p_cn,
                                                         ErrorBehaviorConst p_error_behavior)
        {
           
            System.Data.SqlClient.SqlDataAdapter l_da = null;
            System.Data.DataTable l_dt = null;
            try
            {
                l_da = new System.Data.SqlClient.SqlDataAdapter(p_qry, p_cn);
                l_dt = new DataTable();
                l_da.Fill(l_dt);
                return l_dt;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return null;
            }
            finally
            {
                if (l_da != null)
                {
                    l_da.Dispose();
                    l_da = null;
                }
            }
        }

        public static DataTable GetDataTable(string p_query,
                                                         SQLParameter[] p_parameters,
                                                         System.Data.SqlClient.SqlConnection p_cn,
                                                         ErrorBehaviorConst p_error_behavior)
        {
         
            System.Data.SqlClient.SqlCommand l_cmd = null;
            System.Data.SqlClient.SqlParameter l_parameter;
            DataTable l_dt = null;
            System.Data.SqlClient.SqlDataAdapter l_da = null;
            int i;
            try
            {
                l_cmd = p_cn.CreateCommand();
                for (i = 0; i < p_parameters.Length; i++)
                {
                    l_parameter = l_cmd.Parameters.AddWithValue(p_parameters[i].Name, p_parameters[i].Value);
                    l_parameter.SqlDbType = p_parameters[i].Type;
                }
                l_cmd.CommandText = p_query;
                l_dt = new DataTable();
                l_da = new System.Data.SqlClient.SqlDataAdapter(l_cmd);
                l_da.Fill(l_dt);
                return l_dt;
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return null;
            }
            finally
            {
                if (l_cmd != null)
                {
                    l_cmd.Dispose();
                    l_cmd = null;
                }
                if (l_da != null)
                {
                    l_da.Dispose();
                    l_da = null;
                }
            }
        }

        public static System.Data.SqlClient.SqlDataReader GetDataReader(string p_qry,
                                                                        System.Data.SqlClient.SqlConnection p_cn,
                                                                        System.Data.CommandBehavior p_behavior,
                                                                        ErrorBehaviorConst p_error_behavior)
        {
            
            System.Data.SqlClient.SqlCommand l_cmd = null;
            System.Data.SqlClient.SqlDataReader l_dr = null;
         
            try
            {
                l_cmd = p_cn.CreateCommand();
                l_cmd.CommandText = p_qry;
                l_dr = l_cmd.ExecuteReader(p_behavior);
                return l_dr;
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return null;
            }
            finally
            {
                if (l_cmd != null)
                {
                    l_cmd.Dispose();
                    l_cmd = null;
                }
                l_dr = null;
            }
        }

        public static FunctionResult<int> ExecuteQuery(string p_query, System.Data.SqlClient.SqlConnection p_cn,
                                                       ErrorBehaviorConst p_error_behavior)
        {

            System.Data.SqlClient.SqlCommand l_cmd = null;
            FunctionResult<int> l_result = new FunctionResult<int>(FunctionResultInitValue.SystemError);
            try
            {
                l_cmd = p_cn.CreateCommand();
                l_cmd.CommandText = p_query;
                l_result.Result = l_cmd.ExecuteNonQuery();
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return l_result;
            }
            finally
            {
                if (l_cmd != null)
                {
                    l_cmd.Dispose();
                    l_cmd = null;
                }
            }
        }

        public static FunctionResult<int> ExecuteQuery(string p_query, System.Data.SqlClient.SqlConnection p_cn,
                                                       System.Data.SqlClient.SqlTransaction p_tran,
                                                       ErrorBehaviorConst p_error_behavior)
        {
           
            System.Data.SqlClient.SqlCommand l_cmd = null;
            FunctionResult<int> l_result = new FunctionResult<int>(FunctionResultInitValue.SystemError);
            try
            {
                l_cmd = p_cn.CreateCommand();
                l_cmd.Transaction = p_tran;
                l_cmd.CommandText = p_query;
                l_result.Result = l_cmd.ExecuteNonQuery();
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return l_result;
            }
            finally
            {
                if (l_cmd != null)
                {
                    l_cmd.Dispose();
                    l_cmd = null;
                }
            }
        }

        public static FunctionResult<int> ExecuteCommand(string p_query,
                                                         SQLParameter[] p_parameters,
                                                         System.Data.SqlClient.SqlConnection p_cn,
                                                         ErrorBehaviorConst p_error_behavior)
        {
          
            System.Data.SqlClient.SqlCommand l_cmd = null;
            System.Data.SqlClient.SqlParameter l_parameter;
            FunctionResult<int> l_result = new FunctionResult<int>(FunctionResultInitValue.SystemError);
            int i;
            try
            {
                l_cmd = p_cn.CreateCommand();
                for (i = 0; i < p_parameters.Length; i++)
                {
                    l_parameter = l_cmd.Parameters.AddWithValue(p_parameters[i].Name, p_parameters[i].Value);
                    l_parameter.SqlDbType = p_parameters[i].Type;
                }
                l_cmd.CommandText = p_query;
                l_result.Result = l_cmd.ExecuteNonQuery();
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
               // LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return l_result;
            }
            finally
            {
                if (l_cmd != null)
                {
                    l_cmd.Dispose();
                    l_cmd = null;
                }
            }
        }

        public static FunctionResult<int> ExecuteCommand(string p_query,
                                                         SQLParameter[] p_parameters,
                                                         System.Data.SqlClient.SqlConnection p_cn,
                                                         System.Data.SqlClient.SqlTransaction p_tran,
                                                         ErrorBehaviorConst p_error_behavior)
        {
       
            System.Data.SqlClient.SqlCommand l_cmd = null;
            System.Data.SqlClient.SqlParameter l_parameter;
            FunctionResult<int> l_result = new FunctionResult<int>(FunctionResultInitValue.SystemError);
            int i;
            try
            {
                l_cmd = p_cn.CreateCommand();
                l_cmd.Transaction = p_tran;
                for (i = 0; i < p_parameters.Length; i++)
                {
                    l_parameter = l_cmd.Parameters.AddWithValue(p_parameters[i].Name, p_parameters[i].Value);
                    l_parameter.SqlDbType = p_parameters[i].Type;
                }
                l_cmd.CommandText = p_query;
                l_result.Result = l_cmd.ExecuteNonQuery();
                l_result.ErrorMessageID = "";
                return l_result;
            }
            catch (Exception ex)
            {
              //  LOG.LogError(MSG_SOURCE + "." + l_my_name, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) throw ex;
                return l_result;
            }
            finally
            {
                if (l_cmd != null)
                {
                    l_cmd.Dispose();
                    l_cmd = null;
                }
            }
        }      

        public static string[] GetTablesName()
        {           
            string connectionString = "";
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            DataTable dts = connection.GetSchema("Tables");

            List<string> result = new List<string>();
            foreach (DataRow r in dts.Rows)
            {
                string tableType = r["TABLE_TYPE"].ToString();
                if (tableType == "BASE TABLE")
                {
                    result.Add(r["TABLE_NAME"].ToString());
                }
            }
            connection.Close();
            return result.ToArray();
        }

        public static string[] GetColumnsName(string tableName)
        {
            string connectionString = "";

            SqlConnection connection = new SqlConnection(connectionString);

            string[] restrictions = new string[4] { connection.Database, null, tableName, null };

            connection.Open();

            DataTable dt = connection.GetSchema("Columns", restrictions);
            List<string> result = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                result.Add(row["COLUMN_NAME"].ToString());
            }
            connection.Close();
            return result.ToArray();
        }

        public static void FillDataTable(DataTable table, string selectStatement)
        {
            string connectionString = "";
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(selectStatement, connection);
            da.Fill(table);
            connection.Close();
        }
        #endregion
    }
       
}
