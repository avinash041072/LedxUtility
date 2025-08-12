using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Ledx.WindowsService
{
    static class WinServiceUtil
    {
        #region LogManager
        /// <summary>
        /// Write Web API Logs
        /// </summary>
        /// <param name="Message"></param>
        public static void WriteWinServiceLogs(string Message)
        {
            StreamWriter sw = null;
            try
            {
                //string dirPath = @"D:\project\ManagLog";
                string dirPath = HttpContext.Current.Server.MapPath("/Logs");
                string fileName = dirPath + "\\ExceptionLog.log";

                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);
                else if (!File.Exists(fileName))
                    File.Create(fileName);

                sw = new StreamWriter(fileName, true);

                sw.WriteLine(DateTime.Now.ToString() + ": " + Message);
            }
            catch
            {

            }
            finally
            {
                if (sw != null)
                {
                    sw.Close();
                    sw.Dispose();
                    sw = null;
                }
            }
        }
        #endregion
    }
}
