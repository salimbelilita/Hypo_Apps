using System;
using System.Data;

namespace Aemsoft.Hypo.Common
{
    #region Global Declarations
    public enum LanguageConst
    {
        en = 0,
        fr = 1
    }
    public enum TaskStatus
    {
        OnProcess,
        Cancel,
        Success,
        Faild
    }
    public enum ErrorBehaviorConst
    {
        RaiseError = 0,
        IgnoreError = 1
    }
    public enum ErrorLevelConst
    {
        Critical = 0,
        High = 1,
        Medium = 2,
        Low = 3,
        Warning = 4,
        Info = 5,
        Debug = 6
    }   
    public enum AttributeEvaluation
    {
        True = 0,
        False = 1,
        RunNow = 2,
        CallMeAgain = 3
    }

    public enum JobExecResult
    {
        // Summary:
        //     The Process Job  run successfully.
        Success = 0,
        //
        // Summary:
        //     The Process Job  run failed.
        Failure = 1,
        //
        // Summary:
        //     The Process Job  run completion.
        Completion = 2,
        //
        // Summary:
        //     The Process Job  was cancelled.
        Canceled = 3
    }

    public enum TaskFunctionResult
    {
        Success = 0,
        Failure = 1,
        Terminate = 2,
        Canceled = 3
    }
    public enum FunctionResultInitValue
    {
        SystemError = 0
    }
    public struct FunctionResult<T>
    {
        public T Result;
        public string ErrorMessage;
        public string ErrorMessageID;

        public FunctionResult(T p_result, string p_error_message_id)
        {
            Result = p_result;
            ErrorMessageID = p_error_message_id;
            ErrorMessage = "";
        }

        public FunctionResult(FunctionResultInitValue p_init)
        {
            Result = default(T);
            ErrorMessageID = "*.*.system_error";
            ErrorMessage = "";
        }
    }
    public struct SequencerTaskContext
    {
        public string SchedulerID;
        public string JobID;
        public string TaskID;
        public DateTime StartTime;
        public DateTime EndTime;
        public System.Collections.Generic.Dictionary<string, string> Settings;
    }

    public struct SQLParameter
    {
        public string Name;
        public object Value;
        public SqlDbType Type;

        public SQLParameter(string p_name, object p_value, SqlDbType p_type)
        {
            Name  = p_name;
            Type  = p_type;
            Value = p_value;
        }

        public SQLParameter(string p_name, object p_value, SqlDbType p_type, int p_length)
        {
            Name = p_name;
            Type = p_type;
            if (p_type == SqlDbType.Char || p_type == SqlDbType.VarChar || p_type == SqlDbType.NChar || p_type == SqlDbType.NVarChar)
            {
                if (p_value.ToString().Length > p_length)
                {
                    Value = p_value.ToString().Substring(0, p_length);
                }
                else
                {
                    Value = p_value;
                }
            }
            else
            {
                Value = p_value;
            }
        }
    }
    
    #endregion

    public class DataType
    {
        public DataType()
        {
        }
        public static readonly string DelimToken = "|";

        public static string Timestamp
        {
            get
            {
                string ret = "";
                ret += DateTime.Now.Year;
                ret += DateTime.Now.Month;
                ret += DateTime.Now.Day;
                ret += DateTime.Now.Hour;
                ret += DateTime.Now.Minute;
                ret += DateTime.Now.Second;
                return ret;
            }
        }

        public static string DateTimeFormat = "MM/dd/yyyy HH:mm:ss";
        public static string DateFormat = "MM/dd/yyyy";
        public static string TimeFormat = "HH:mm";

        public static bool IsValidDate(DateTime dateTime)
        {
            DateTime startDate = new DateTime(1753, 1, 1);
            DateTime endDate = new DateTime(9999, 12, 31);

            if (dateTime.Date > startDate.Date && dateTime < endDate.Date)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        static public bool IsSet(string value)
        {
            return ((value != null) && (value.Trim() != ""));
        }

        static public bool IsNotSet(string value)
        {
            return !IsSet(value);
        }


        public static string GetSafeValue(string stringValue)
        {
            if (stringValue == null)
            {
                return "";
            }
            else
            {
                return stringValue;
            }

        }

        public static string[] SplitStringToArray(string parseString, string token)
        {
            if (parseString.IndexOf(token) == -1)
            {
                string[] oneString = { parseString };
                return oneString;
            }
            else
            {
                string[] strArray = parseString.Split(token.ToCharArray());
                return strArray;

            }
        }
    }
}