using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class PutIQPRGenerationNewBL : BusinessLogicBC
    {
        public PutIQPRGenerationNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutIQPRGenerationNew(ref PutIQPRGenerationNewIP ip, ref PutIQPRGenerationNewOP op)
        {
            if (ip.iqprGeneration.PK_ID != 0) 
            {
                rc = PutIQPRGenerationEdit(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            TB_M_IQPR_GENERATION newCode = new TB_M_IQPR_GENERATION();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            int genNewId = 0;

            if (newCode.PK_ID != 0)
            {
                string[] result = newCode.IQPR_NO.Split('-');
                genNewId = Convert.ToInt32(result[3]);
            }

            string photoFile = ip.iqprGeneration.DEFECT_IMAGE;

            List<TB_M_IQPR_GENERATION> tmpIqpr = new List<TB_M_IQPR_GENERATION>();
            ip.iqprGeneration.DEFECT_IMAGE = "";
            ip.iqprGeneration.UPDATE_DATE = DateTime.Now;
            ip.iqprGeneration.CREATED_DATE = DateTime.Now;
            ip.iqprGeneration.IS_ACTIVE = true;
            tmpIqpr.Add(ip.iqprGeneration);

            tmpIqpr[0].IQPR_NO = GenerateIqprNumber(genNewId, ip.shopCode);

            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprGeneration = tmpIqpr[0];

            ///IQPR Generation and update
            List<TB_M_IQPR_GENERATION> tmpIQPRuP = new List<TB_M_IQPR_GENERATION>();
            tmpIQPRuP.Add(op.iqprGeneration);
           

            ///check for photo
            if (!string.IsNullOrEmpty(photoFile)) 
            {
                string oTempFilePath =  ip.iqprImagePath + "IQPR_" + op.iqprGeneration.PK_ID + ".jpg";
                byte[] imgarr = Convert.FromBase64String(photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                tmpIQPRuP[0].DEFECT_IMAGE = ip.iqprImagePath + "IQPR_" + op.iqprGeneration.PK_ID + ".jpg";
            }

            rc = dbc.Save(ref errorMessage, ref tmpIQPRuP);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprGeneration = tmpIQPRuP[0];

            TB_M_IQPR_STATUS tmpIqprStatus = new TB_M_IQPR_STATUS();
            tmpIqprStatus.PK_ID_IQPR_GEN = op.iqprGeneration.PK_ID;
            tmpIqprStatus.IS_IQPR_GENERATED = false;
            tmpIqprStatus.IS_IQPR_REPLY= false;
            tmpIqprStatus.IS_IQPR_AUDIT= false;
            tmpIqprStatus.IS_IQPR_CLOSED= false;
            tmpIqprStatus.IS_ACTIVE = true;
            tmpIqprStatus.CREATED_BY = ip.iqprGeneration.CREATED_BY;
            tmpIqprStatus.CREATED_DATE = DateTime.Now;
            tmpIqprStatus.UPDATE_BY = ip.iqprGeneration.UPDATE_BY;
            tmpIqprStatus.UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpIqprStatus);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprGeneration.PK_ID;
            Tuple<int, string> tempValue = PutIqprTransaction(ip.iqprTransaction);
            if (tempValue.Item1 < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = tempValue.Item2;
                op.returnValue = tempValue.Item1;
                return rc;
            }

            return rc;
        }

        public int PutIQPRGenerationEdit(ref PutIQPRGenerationNewIP ip, ref PutIQPRGenerationNewOP op)
        {
            List<TB_M_IQPR_GENERATION> tmpIqpr = new List<TB_M_IQPR_GENERATION>();
            whereCondition = "WHERE PK_ID = " + ip.iqprGeneration.PK_ID.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            tmpIqpr[0].PLANT_NAME = ip.iqprGeneration.PLANT_NAME;
            tmpIqpr[0].MODEL = ip.iqprGeneration.MODEL;
            tmpIqpr[0].DEFECT_CREATED_DATE = ip.iqprGeneration.DEFECT_CREATED_DATE;
            tmpIqpr[0].SHIFT = ip.iqprGeneration.SHIFT;
            tmpIqpr[0].ASSY_NO = ip.iqprGeneration.ASSY_NO;
            tmpIqpr[0].BODY_NO = ip.iqprGeneration.BODY_NO;
            tmpIqpr[0].COLOUR = ip.iqprGeneration.COLOUR;
            tmpIqpr[0].SUFFIX = ip.iqprGeneration.SUFFIX;
            tmpIqpr[0].VIN = ip.iqprGeneration.VIN;
            tmpIqpr[0].PROBLEM_DATE = ip.iqprGeneration.PROBLEM_DATE;
            tmpIqpr[0].DEFECT_RESP = ip.iqprGeneration.DEFECT_RESP;
            tmpIqpr[0].DEFECT_RANK = ip.iqprGeneration.DEFECT_RANK;
            tmpIqpr[0].DEFECT_IDENTIFIED_BY = ip.iqprGeneration.DEFECT_IDENTIFIED_BY;
            tmpIqpr[0].DEFECT_IDENTIFIED_LINE = ip.iqprGeneration.DEFECT_IDENTIFIED_LINE;
            tmpIqpr[0].DEFECT_VERIFIED_BY = ip.iqprGeneration.DEFECT_VERIFIED_BY;
            tmpIqpr[0].DEFECT_CATEGORY = ip.iqprGeneration.DEFECT_CATEGORY;
            tmpIqpr[0].REPLY_DUE_DATE = ip.iqprGeneration.REPLY_DUE_DATE;
            tmpIqpr[0].DEFECT_TITLE = ip.iqprGeneration.DEFECT_TITLE;
            tmpIqpr[0].ABNORMAL_CONDITION = ip.iqprGeneration.ABNORMAL_CONDITION;
            tmpIqpr[0].DEFECT_DESCRIPTION = ip.iqprGeneration.DEFECT_DESCRIPTION;
            tmpIqpr[0].STANDARD = ip.iqprGeneration.STANDARD;
            tmpIqpr[0].ACTUAL = ip.iqprGeneration.ACTUAL;
            tmpIqpr[0].INFORMATION_GIVEN_TO = ip.iqprGeneration.INFORMATION_GIVEN_TO;
            tmpIqpr[0].UPDATE_BY = ip.iqprGeneration.UPDATE_BY;
            tmpIqpr[0].UPDATE_DATE = DateTime.Now;

            if (!string.IsNullOrEmpty(ip.iqprGeneration.DEFECT_IMAGE))
            {
                string FilePath =  ip.iqprImagePath + "IQPR_" + tmpIqpr[0].PK_ID + ".jpg";
                if ((System.IO.File.Exists(FilePath)))
                {
                    System.IO.File.Delete("IQPR_" + tmpIqpr[0].PK_ID + ".jpg");
                }
                byte[] imgarr = Convert.FromBase64String(ip.iqprGeneration.DEFECT_IMAGE);
                System.IO.File.WriteAllBytes(FilePath, imgarr);
                tmpIqpr[0].DEFECT_IMAGE = ip.iqprImagePath + "IQPR_" + tmpIqpr[0].PK_ID + ".jpg"; ;
            }

            tmpIqpr[0].IQPR_NO = UpdateIqprNumber(tmpIqpr[0].IQPR_NO, ip.shopCode);

            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprGeneration = tmpIqpr[0];

            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprGeneration.PK_ID;
            Tuple<int, string> tempValue = PutIqprTransaction(ip.iqprTransaction);
            if (tempValue.Item1 < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = tempValue.Item2;
                op.returnValue = tempValue.Item1;
                return rc;
            }

            return rc;
        }

        private string GenerateIqprNumber(int primaryId , string shopCode)
        {
            string generatedNumber = "QI-" + shopCode + "-";
            DateTime date = DateTime.Now;
            string formattedDate = date.ToString("ddMMyy");
            primaryId = primaryId + 1;
            string formattedNumber = primaryId.ToString().PadLeft(3, '0');

            generatedNumber = generatedNumber + formattedDate + "-" + formattedNumber;
            return generatedNumber;
        }

        private string UpdateIqprNumber(string iqprNo, string shopCode)
        {
            string[] parts = iqprNo.Split('-');
            string updatedIqpr = parts[0] + "-" + shopCode + "-" + parts[2] + "-" + parts[3];
            return updatedIqpr;
        }

        public Tuple<int, string> PutIqprTransaction(TB_M_IQPR_TRANSACTION transaction)
        {
            DataTable oData = new DataTable();
            string strQuery = @"SELECT SHIFT_NAME FROM TB_M_SHIFT_MASTER WHERE PK_ID = 
                                (SELECT PK_ID_SHIFT FROM TB_M_CALENDER_MASTER
                                WHERE FROM_DATE <= getdate() AND TO_DATE >= getdate() AND PK_ID_SHIFT_TIMING = (SELECT TOP 1 PK_ID FROM TB_M_SHIFT_TIMING_MASTER
                                WHERE CONVERT(TIME,FROM_TIME) <= CAST(getdate() AS TIME) AND CONVERT(TIME,TO_TIME) >= CAST(getdate() AS TIME)))";
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                Tuple<int, string> temp1 = Tuple.Create(rc, errorMessage);
                return temp1;
            }

            string shift = oData.Rows[0]["SHIFT_NAME"].ToString();

            TB_M_IQPR_TRANSACTION tmpTrans = new TB_M_IQPR_TRANSACTION();
            tmpTrans = transaction;
            tmpTrans.SHIFT = shift;
            tmpTrans.IS_ACTIVE = true;
            tmpTrans.CREATED_DATE = DateTime.Now;
            tmpTrans.UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpTrans);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                Tuple<int, string> temp = Tuple.Create(rc, errorMessage);
                return temp;
            }

            Tuple<int, string> tempT = Tuple.Create(rc, "success");
            return tempT;
        }
    }
}
