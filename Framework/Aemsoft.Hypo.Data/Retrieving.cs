using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Aemsoft.Hypo.Common;
using Aemsoft.Hypo.Data;

using LOG = Aemsoft.Hypo.Logger;

namespace Aemsoft.Hypo.Data
{
    public class Retrieving
    {

        #region Internal Fields
        public  const  string PROJECT_ID             = "Aemsoft.Hypo.Data";
        private const  string MSG_SOURCE             = PROJECT_ID + ".Retrieving";
        private string        m_strCompanyDateBefore = string.Empty;
        private string        m_strCompanyDateAfter  = string.Empty;
        

        private System.Data.SqlClient.SqlConnection m_SqlConnection = null;
        
        #endregion

        #region Constructor
        public Retrieving()
        {
        }
        #endregion

        #region Public properties and Method

        public string CompanyDateBefore
        {
            get
            {
                if (m_strCompanyDateBefore == "")
                {
                    return "";
                }
                else
                    return m_strCompanyDateBefore;
            }
        }

        public string CompanyDateAfter            
        {
            get
            {
                if (m_strCompanyDateAfter == "")
                {
                    return "";
                }
                else
                    return m_strCompanyDateAfter;
            }
        }
        
       

        public System.Data.SqlClient.SqlConnection SqlConnection
        {   
            set 
            {
                m_SqlConnection =  value;
            }
        }
        

        public void GetCompanyDateBefore(ErrorBehaviorConst p_error_behavior )
        {
            string l_Qry = "SELECT TOP(1) LEFT (CONVERT (VARCHAR ,NEXT_NP_DATE  , 126) ,10) AS  NEXT_NP_DATE FROM COMPANY WHERE COMPANY = 'COMPANY'";
            
            try
            {

                System.Data.DataSet l_dataset = null;
                l_dataset = SQLEntity.GetDataSet(l_Qry, m_SqlConnection, ErrorBehaviorConst.RaiseError);
                foreach (DataRow drCurrent in l_dataset.Tables[0].Rows)
                {
                        m_strCompanyDateBefore = drCurrent["NEXT_NP_DATE"].ToString();                   
                }
            }
            catch(Exception ex )
            {              
               // LOG.LogError(MSG_SOURCE + "." + l_MethodName, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError) 
                    throw ex;
            }
        }

        public void GetCompanyDateAfter(ErrorBehaviorConst p_error_behavior)
        {
            string l_Qry = "SELECT Max(  LEFT (CONVERT (VARCHAR ,CompanyDate  , 126) ,10) ) AS CpyDate from [cust].[TBL_NP_SNAPSHOT_HISTORY] where Loan = 'OLS-B' and Batch_ID IS NULL";
        
            try
            {
                System.Data.DataSet l_dataset = null;
                l_dataset = SQLEntity.GetDataSet(l_Qry, m_SqlConnection, ErrorBehaviorConst.RaiseError);
                foreach (DataRow drCurrent in l_dataset.Tables[0].Rows)
                {
                    m_strCompanyDateAfter = drCurrent["CpyDate"].ToString();
                }
            }
            catch (Exception ex)
            {
                //LOG.LogError(MSG_SOURCE + "." + MethodName, "error", ex.Message);
                if (p_error_behavior == ErrorBehaviorConst.RaiseError)
                    throw ex;
            }
        }
           #endregion
    }

}
