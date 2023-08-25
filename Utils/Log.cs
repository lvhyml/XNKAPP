using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Utils
{
    public class Log
    {
        private static string StartPath
        {
            get
            {
                string location = Assembly.GetExecutingAssembly().Location;
                return location.Substring(0, location.LastIndexOf(@"\"));
            }
        }

        public static void LogError(string methodName, string error)
        {
            FileStream fs = null;
            StreamWriter st = null;
            try
            {

                string content = string.Format("{0}:\t{1}\n {2}\n\n", DateTime.Now.ToString("HH:mm:ss.fff"), methodName, error);

                string FolderLog = $"{StartPath}\\SystemLog\\{DateTime.Now.ToString("yyyy_MM_dd")}";
                if (!Directory.Exists(FolderLog))
                    Directory.CreateDirectory(FolderLog);
                string fileLog = string.Format("{0}\\error_log.txt", FolderLog);
                if (!File.Exists(fileLog))
                {
                    fs = File.Create(fileLog);
                    fs.Close();
                }
                st = new StreamWriter(fileLog, true);
                st.WriteLine(content.ToString());
                st.Flush();
                st.Close();
            }
            catch
            {
            }
            finally
            {
                if (fs != null)
                    fs.Close();
                if (st != null)
                    st.Close();
            }
        }
    }
}
