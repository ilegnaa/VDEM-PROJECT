using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VinmsSearch;
using System.Collections.Generic;
using System.Data;
using System;
using System.IO;

namespace VDEM.Lib.BusinessLogic.VinmsSearch
{
    public class GetPDFDownloadBL : BusinessLogicBC
    {
        public GetPDFDownloadBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch vehicle master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetPDFDownload(ref GetPDFDownloadIP ip, ref GetPDFDownloadOP op)
        {
            DirectoryInfo dir = new DirectoryInfo(ip.pdfToPath);
            foreach (FileInfo fi in dir.GetFiles())
            {
                fi.Delete();
            }
            foreach (DirectoryInfo d in dir.GetDirectories())
            {
                d.Delete(true);
            }
            string vinno = ip.vinNumber;
            string time = System.DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string filePath = ip.pdfToPath +"VIN_" + time;
            DirectoryInfo di = Directory.CreateDirectory(filePath);
           
            string destinationDirectory = filePath + "\\";

            string csvFileCheck = ip.pdfFromPath + vinno + ".csv";
            bool iscsvExist = File.Exists(csvFileCheck);
            if (iscsvExist == true)
            {
                File.Copy(csvFileCheck, destinationDirectory + Path.GetFileName(csvFileCheck));
            }

            List<string> tmpList = new List<string>();
            bool ispresent = true;
            string incrementno = ip.vinNumber;
            do
            {
                string existCheck = ip.pdfFromPath + incrementno + ".pdf";
                bool isExist = File.Exists(existCheck);
                if (isExist == true)
                {
                    tmpList.Add(incrementno);
                    string[] imageName = incrementno.Split('_');
                    if (imageName.Length > 1)
                    {
                        int number = Convert.ToInt32(imageName[imageName.Length - 1]) + 1;
                        incrementno = vinno + "_" + number;
                    }
                    else
                    {
                        incrementno = vinno + "_1";
                    }
                }
                else
                {
                    ispresent = false;
                }

            }
            while (ispresent == true);


            for (int i = 0; i < tmpList.Count; i++)
            {
                string copyFile = ip.pdfFromPath + tmpList[i] + ".pdf";
                File.Copy(copyFile, destinationDirectory + Path.GetFileName(copyFile));
            }
            System.IO.Compression.ZipFile.CreateFromDirectory(filePath, filePath + ".zip");
            op.filePath = ip.tempPdfPath + time + ".zip";

            string rootpath = Directory.GetCurrentDirectory();
            string checksheetTemppath = Path.Combine(rootpath, ip.CheckSheetTempLocation.TrimStart('\\'));
            if (!Directory.Exists(checksheetTemppath))
            {
                Directory.CreateDirectory(checksheetTemppath);
            }
            string destinationFilePath = Path.Combine(checksheetTemppath, Path.GetFileName(op.filePath));
            DirectoryInfo Dinfo = new DirectoryInfo(checksheetTemppath);
            if (Dinfo.Exists)
            {
                foreach (FileInfo file in Dinfo.GetFiles())
                {
                    file.Delete();
                }
            }
            if (!File.Exists(op.filePath))
            {
                rc = -1;
                log.Error("CheckSheet does not exist in the path:" + op.filePath);
                return rc;
            }
            File.Copy(op.filePath, destinationFilePath, true);
            
            op.filePath = Path.Combine(ip.CheckSheetTempLocation, Path.GetFileName(op.filePath));
            log.Info("CheckSheet for the VIN:" + ip.vinNumber + " Copied to root folder successfully");

            return rc;
        }
    }
}
