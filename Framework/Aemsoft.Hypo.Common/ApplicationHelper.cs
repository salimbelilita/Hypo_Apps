using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Aemsoft.Hypo.Common
{
    public static class ApplicationHelper
    {
        public const string ABOUT_TEXT_LAUNCHER1 = "LAUNCHER" + "";
        public const string ABOUT_TEXT_LAUNCHER2 = "LAUNCHER ";
        public const string ABOUT_TEXT_LAUNCHER3 = "";
        public const string ABOUT_TEXT_LAUNCHER4 = "Copyright © Aemsoft Canada Inc. 2010";
        public const string ABOUT_TEXT_LAUNCHER5 = "Comments are welcome and can be sent to sbelilita@aemsoft.com";
        public const string ABOUT_TEXT_LAUNCHER6 = "http://www.aemsoft.com";

        public static string GetAppPath()
        {
            string path;
            Uri uri = new Uri(typeof(ApplicationHelper).Assembly.CodeBase);
            path = Path.GetDirectoryName(uri.LocalPath);
            return path;
        }

}
}
