using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.QHold;
using System.Collections.Generic;
using System;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class PutReasonQholdNewBL : BusinessLogicBC
    {
        public PutReasonQholdNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        //public int PutReasonQholdNewOld(ref PutReasonQholdNewIP ip, ref PutReasonQholdNewOP op)
        //{
        //    if (ip.reasonQhold.PK_ID != 0)
        //    {
        //        op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.reasonQhold.PK_ID.ToString();
        //        op.returnValue = -1;
        //        return -1;
        //    }

        //    TB_M_REASON_QHOLD newCode = new TB_M_REASON_QHOLD();
        //    whereCondition = "order by PK_ID desc";
        //    rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
        //    if (rc < 0)
        //    {
        //        op.returnMessage = errorMessage;
        //        op.returnValue = rc;
        //        return rc;
        //    }

        //    int genNewId = 0;
        //    string genNewCode = "";

        //    if (newCode.PK_ID != 0)
        //    {
        //        string[] result = newCode.QHOLD_NO.Split('-');

        //        if (result.Length >= 4)
        //        {
        //            string numericPart = new string(result[3].Where(char.IsDigit).ToArray());
        //            string nonNumericPart = new string(result[3].Where(c => !char.IsDigit(c)).ToArray());
        //            if (!string.IsNullOrEmpty(numericPart))
        //            {
        //                genNewId = Convert.ToInt32(numericPart);
        //            }
        //            genNewCode = genNewId.ToString() + nonNumericPart;
        //        }
        //    }

        //    string photoFile = ip.reasonQhold.DEFECT_IMAGE;

        //    List<TB_M_REASON_QHOLD> tmpQHold = new List<TB_M_REASON_QHOLD>();
        //    ip.reasonQhold.DEFECT_IMAGE = "";
        //    ip.reasonQhold.CREATED_DATE = DateTime.Now;

        //    tmpQHold.Add(ip.reasonQhold);

        //    tmpQHold[0].QHOLD_NO = GenerateQholdNumber(genNewId, ip.shopCode, ip.reasonQhold.SHIFT_NAME);

        //    rc = dbc.Save(ref errorMessage, ref tmpQHold);
        //    if (rc < 0)
        //    {
        //        log.Error("Error: " + errorMessage);
        //        op.returnMessage = errorMessage;
        //        op.returnValue = rc;
        //        return rc;
        //    }
        //    op.reasonQhold = tmpQHold[0];

        //    if (!string.IsNullOrEmpty(photoFile))
        //    {
        //        List<TB_M_REASON_QHOLD> tmpQHoldPhoto = new List<TB_M_REASON_QHOLD>();

        //        string oTempFilePath = ip.QholdImagePath + op.reasonQhold.PK_ID + "_QHold" + ".jpg";
        //        byte[] imgarr = Convert.FromBase64String(photoFile);
        //        System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

        //        tmpQHoldPhoto.Add(op.reasonQhold);
        //        tmpQHoldPhoto[0].DEFECT_IMAGE = ip.QholdImagePath + op.reasonQhold.PK_ID + "_QHold" + ".jpg";

        //        rc = dbc.Save(ref errorMessage, ref tmpQHoldPhoto);
        //        if (rc < 0)
        //        {
        //            op.returnMessage = errorMessage;
        //            op.returnValue = rc;
        //            return rc;
        //        }
        //        op.reasonQhold = tmpQHoldPhoto[0];
        //    }
        //    return rc;
        //}

        public int PutReasonQholdNew(ref PutReasonQholdNewIP ip, ref PutReasonQholdNewOP op)
        {
            //if (ip.reasonQhold.PK_ID != 0)
            //{
            //    op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.reasonQhold.PK_ID.ToString();
            //    op.returnValue = -1;
            //    return -1;
            //}

            TB_M_REASON_QHOLD existingQholdNo = new TB_M_REASON_QHOLD();
            string whereCondition = $"WHERE PK_ID = {ip.reasonQhold.PK_ID}";
            int rc = dbc.Select(ref errorMessage, whereCondition, ref existingQholdNo);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string photoFile = ip.reasonQhold.DEFECT_IMAGE;
            List<TB_M_REASON_QHOLD> tmpQHold = new List<TB_M_REASON_QHOLD>();
            ip.reasonQhold.DEFECT_IMAGE = "";
            ip.reasonQhold.CREATED_DATE = DateTime.Now;

            if (string.IsNullOrEmpty(existingQholdNo.QHOLD_NO))
            {
                TB_M_REASON_QHOLD newCode = new TB_M_REASON_QHOLD();
                string newQholdWhereCondition = "ORDER BY PK_ID DESC";
                rc = dbc.Select(ref errorMessage, newQholdWhereCondition, ref newCode);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                int genNewId = 0;
                if (!string.IsNullOrEmpty(newCode.QHOLD_NO))
                {
                    string[] result = newCode.QHOLD_NO.Split('-');
                    if (result.Length >= 4)
                    {
                        string numericPart = new string(result[3].Where(char.IsDigit).ToArray());
                        if (!string.IsNullOrEmpty(numericPart))
                        {
                            genNewId = Convert.ToInt32(numericPart);
                        }
                    }
                }
                ip.reasonQhold.QHOLD_NO = GenerateQholdNumber(genNewId, ip.shopCode, ip.reasonQhold.SHIFT_NAME);
            }
            else
            {
                ip.reasonQhold.QHOLD_NO = existingQholdNo.QHOLD_NO;
            }
            tmpQHold.Add(ip.reasonQhold);
          
            rc = dbc.Save(ref errorMessage, ref tmpQHold);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.reasonQhold = tmpQHold[0];


            // Save VIN details
            //if (ip.VinDetails != null && ip.VinDetails.Count > 0)
            //{
            //    List<TB_M_QHOLDLOG_VIN> vinList = new List<TB_M_QHOLDLOG_VIN>();

            //    foreach (var vin in ip.VinDetails)
            //    {
            //        vin.PK_ID_REASON = op.reasonQhold.PK_ID;
            //        vinList.Add(vin);
            //    }

            //    rc = dbc.Save(ref errorMessage, ref vinList);
            //    if (rc < 0)
            //    {
            //        op.returnMessage = errorMessage;
            //        op.returnValue = rc;
            //        return rc;
            //    }
            //}

            if (ip.VinDetails != null && ip.VinDetails.Count > 0)
            {
                List<TB_M_QHOLDLOG_VIN> vinList = new List<TB_M_QHOLDLOG_VIN>();

                foreach (var vin in ip.VinDetails)
                {
                    string qholdApplyStatus = "Apply pending";
                    string query = $@"
                        SELECT 
                            KAKU_STATUS 
                        FROM 
                            VW_R_VEHICLE 
                        WHERE 
                            VIN = '{vin.VIN}'";

                    DataTable statusTable = new DataTable();

                    rc = dbc.ExecuteSql(ref errorMessage, query, ref statusTable);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (statusTable.Rows.Count > 0)
                    {
                        DataRow row = statusTable.Rows[0];
                        int kakuStatus = Convert.ToInt32(row["KAKU_STATUS"]);

                        if (kakuStatus == 0)
                        {
                            //qholdApplyStatus = "Applied";
                            //vin.QHOLD_APPLY_DATETIME = DateTime.Now;
                        }
                        else if (kakuStatus == 1)
                        {
                            qholdApplyStatus = "Kaku Complete - Not Applied";
                        }
                    }
                    vin.QHOLD_APPLY_STATUS = qholdApplyStatus;
                    vin.PK_ID_REASON = op.reasonQhold.PK_ID;
                    vinList.Add(vin);
                }

                rc = dbc.Save(ref errorMessage, ref vinList);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            if (!string.IsNullOrEmpty(photoFile))
            {
                List<TB_M_REASON_QHOLD> tmpQHoldPhoto = new List<TB_M_REASON_QHOLD>();
                string oTempFilePath = ip.QholdImagePath + op.reasonQhold.PK_ID + "_QHold" + ".jpg";
                byte[] imgarr = Convert.FromBase64String(photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

                tmpQHoldPhoto.Add(op.reasonQhold);
                tmpQHoldPhoto[0].DEFECT_IMAGE = ip.QholdImagePath + op.reasonQhold.PK_ID + "_QHold" + ".jpg";

                rc = dbc.Save(ref errorMessage, ref tmpQHoldPhoto);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.reasonQhold = tmpQHoldPhoto[0];
            }

            return rc;
        }

        private string GenerateQholdNumber(int primaryId, string shopCode, string SHIFT_NAME)
        {
            string generatedNumber = "QH-" + SHIFT_NAME + "-";
            DateTime date = DateTime.Now;
            string formattedDate = date.ToString("ddMMyy");
            primaryId = primaryId + 1;
            string formattedNumber = primaryId.ToString().PadLeft(3, '0');

            generatedNumber = generatedNumber + formattedDate + "-" + formattedNumber + "(" + shopCode + ")";
            return generatedNumber;
        }
    }
}
