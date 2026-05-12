using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VDEM.Mobile.Interfaces;
using Xamarin.Forms;

namespace VDEM.Mobile
{
    public class LogUtils
    {
        string logFilePath = null;
        string apiFile = null;
        public LogUtils()
        {
            try
            {
                string path = DependencyService.Get<IAccessFileService>().WriteLog();

                //Log new Logic
                var isNewFile = DependencyService.Get<IAccessFileService>().HandleLogFile();
                if (isNewFile)
                {
                    //if (!Application.Current.Properties.ContainsKey("LogFileName"))
                    //{
                    //    Application.Current.Properties.Add("LogFileName", "VDEM.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt");
                    //}
                    //else
                    Application.Current.Properties["LogFileName"] = "VDEM.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt";

                    //if (!Application.Current.Properties.ContainsKey("ApiLogFileName"))
                    //{
                    //    Application.Current.Properties.Add("ApiLogFileName", "VDEMAPI.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt");
                    //}
                    //else
                    Application.Current.Properties["ApiLogFileName"] = "VDEMAPI.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt";
                }
                else
                {
                    if (!Application.Current.Properties.ContainsKey("LogFileName"))
                        Application.Current.Properties.Add("LogFileName", "VDEM.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt");
                    if (!Application.Current.Properties.ContainsKey("ApiLogFileName"))
                        Application.Current.Properties.Add("ApiLogFileName", "VDEMAPI.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt");
                }
                logFilePath = System.IO.Path.Combine(path, Application.Current.Properties["LogFileName"] as string);
                apiFile = System.IO.Path.Combine(path, Application.Current.Properties["ApiLogFileName"] as string);

                //var LogFileExistingList = new List<string>();

                //if (Application.Current.Properties.ContainsKey("LogFileList"))
                //{
                //     LogFileExistingList = Application.Current.Properties["LogFileList"] as List<string>;
                //    LogFileExistingList.Add(Application.Current.Properties["LogFileName"] as string);
                //    Application.Current.Properties["LogFileList"] = LogFileExistingList;
                //}
                //else
                //{
                //    LogFileExistingList.Add(Application.Current.Properties["LogFileName"] as string);
                //    Application.Current.Properties.Add("LogFileList", LogFileExistingList);
                //}

                //var ApiLogFileExistingList = new List<string>();
                //if (Application.Current.Properties.ContainsKey("ApiLogFileList"))
                //{
                //    ApiLogFileExistingList = Application.Current.Properties["ApiLogFileList"] as List<string>;
                //    ApiLogFileExistingList.Add(Application.Current.Properties["ApiLogFileName"] as string);
                //    Application.Current.Properties["ApiLogFileList"] = ApiLogFileExistingList;
                //}
                //else
                //{
                //    ApiLogFileExistingList.Add(Application.Current.Properties["ApiLogFileName"] as string);
                //    Application.Current.Properties.Add("ApiLogFileList", ApiLogFileExistingList);

                //}

                //logFilePath = System.IO.Path.Combine(path, Application.Current.Properties["LogFileName"] as string);
                //apiFile = System.IO.Path.Combine(path, Application.Current.Properties["ApiLogFileName"] as string);

                if (!System.IO.File.Exists(logFilePath))
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(logFilePath, true))
                    {
                        writer.WriteLine("Starting logging at " + DateTime.Now.ToString());
                    }
                }
                if (!System.IO.File.Exists(apiFile))
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(apiFile, true))
                    {
                        writer.WriteLine("Starting logging at " + DateTime.Now.ToString());
                    }
                }
                //if (Application.Current.Properties.ContainsKey("APILogCreatedDate"))
                //{
                //    var date = Application.Current.Properties["LogCreatedDate"] as string;
                //    var dateRang = Convert.ToDateTime(date).AddDays(5);
                //    if (dateRang < DateTime.Now)
                //    {
                //        if (Application.Current.Properties.ContainsKey("LogFileList"))
                //        {
                //            var LogFileList = Application.Current.Properties["LogFileList"] as List<string>;
                //            foreach (var i in LogFileList)
                //            {
                //                File.Delete(i);
                //            }
                //        }

                //        //File.Delete(logFilePath);
                //        if (Application.Current.Properties.ContainsKey("ApiLogFileList"))
                //        {
                //            var ApiLogFileList = Application.Current.Properties["ApiLogFileList"] as List<string>;
                //            foreach (var i in ApiLogFileList)
                //            {
                //                File.Delete(i);
                //            }
                //        }

                //        //File.Delete(apiFile);
                //    }
                //    else
                //    {
                //        FileInfo logfile1 = new FileInfo(logFilePath);
                //        FileInfo apilogfile = new FileInfo(apiFile);
                //        if (logfile1.Length > 5000000)
                //        {
                //            if (Application.Current.Properties.ContainsKey("LogFileName"))
                //            {
                //                var LogFileList = new List<string>();
                //                if(Application.Current.Properties.ContainsKey("LogFileList"))
                //                {
                //                    LogFileList = Application.Current.Properties["LogFileList"] as List<string>;
                //                    LogFileList.Add(Application.Current.Properties["LogFileName"] as string);
                //                    Application.Current.Properties["LogFileList"] = LogFileList;
                //                }
                //                else
                //                {
                //                    LogFileList.Add(Application.Current.Properties["LogFileName"] as string);
                //                    Application.Current.Properties.Add("LogFileList", LogFileList);

                //                }
                //                Application.Current.Properties["LogFileName"] = "VDEM.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt";
                //            }
                //            else
                //                Application.Current.Properties.Add("LogFileName", "VDEM.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt");
                //        }
                //        if(apilogfile.Length > 5000000)
                //        {
                //            if (Application.Current.Properties.ContainsKey("ApiLogFileName"))
                //            {
                //                var ApiLogFileExistList = new List<string>();
                //                if (Application.Current.Properties.ContainsKey("ApiLogFileList"))
                //                {
                //                     ApiLogFileExistList = Application.Current.Properties["ApiLogFileList"] as List<string>;
                //                    ApiLogFileExistList.Add(Application.Current.Properties["ApiLogFileName"] as string);
                //                    Application.Current.Properties["ApiLogFileList"] = ApiLogFileExistList;
                //                }
                //                else
                //                {
                //                    ApiLogFileExistList.Add(Application.Current.Properties["ApiLogFileName"] as string);
                //                    Application.Current.Properties.Add("ApiLogFileList", ApiLogFileExistList);

                //                }
                //                Application.Current.Properties["ApiLogFileName"] = "VDEMAPI.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt";
                //            }
                //            else
                //                Application.Current.Properties.Add("ApiLogFileName", "VDEMAPI.Log_" + DateTime.Today.Date.ToString("dd/MM/yyyy").Replace("/", "_") + ".txt");
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {

            }
        }

        public void Log(string message, string source, string data)
        {
            string logText = "Message: " + message + "/ Source: " + source + "/ Data: " + data;
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(logFilePath, true))
            {
                writer.WriteLine(DateTime.Now.ToString() + " " + DateTime.Now.Millisecond + " : " + logText);
            }
        }

        public void APILog(string source, string message, string data, string reqT, string respT)
        {
            string logText = " Source: " + source + "/ Message: " + message + "/ Data: " + data + "/ Request: " + reqT + "/ Response: " + respT;
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(apiFile, true))
            {
                writer.WriteLine(DateTime.Now.ToString() + " " + DateTime.Now.Millisecond + " : " + logText);
            }
        }
    }
}
