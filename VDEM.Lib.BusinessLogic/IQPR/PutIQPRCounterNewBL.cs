using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System;
using System.Linq;
using System.IO;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class PutIQPRCounterNewBL : BusinessLogicBC
    {
        public PutIQPRCounterNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutIQPRCounterNew(ref PutIQPRCounterNewIP ip, ref PutIQPRCounterNewOP op)
        {
            List<TB_M_IQPR_COUNTERMEASURE> tmpIqpr = new List<TB_M_IQPR_COUNTERMEASURE>();
            ip.iqprCounter.PK_ID = 0;
            ip.iqprCounter.UPDATE_DATE = DateTime.Now;
            ip.iqprCounter.CREATED_DATE = DateTime.Now;
            ip.iqprCounter.IS_WINDOWCLOSED = false;
            ip.iqprCounter.IS_ACTIVE = true;
            tmpIqpr.Add(ip.iqprCounter);
            rc = dbc.Save(ref errorMessage, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprCounter = tmpIqpr[0];

            PutIQPRGenerationNewBL BLnew = new PutIQPRGenerationNewBL(ref dbc);
            ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprCounter.PK_ID_IQPR_GEN;
            Tuple<int, string> tempValue = BLnew.PutIqprTransaction(ip.iqprTransaction);
            if (tempValue.Item1 < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = tempValue.Item2;
                op.returnValue = tempValue.Item1;
                return rc;
            }

            List<TB_M_IQPR_COUNTERMEASURE> tmpIqprList = new List<TB_M_IQPR_COUNTERMEASURE>();
            whereCondition = "Where PK_ID_IQPR_GEN = " + op.iqprCounter.PK_ID_IQPR_GEN.ToString() + " and IS_WINDOWCLOSED = 0 order by COUNTER_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqprList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_SHIFT_MASTER> shiftdetails = new List<TB_M_SHIFT_MASTER>();
            whereCondition = "Where IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref shiftdetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            bool isthreeshift = shiftdetails.Count ==3?true:false;
            if (ip.iqprCounter.AUDIT_RESULT == "NG")
            {
                foreach (var item in tmpIqprList)
                {
                    item.IS_WINDOWCLOSED = true;
                    item.UPDATE_DATE = DateTime.Now;
                }
                rc = dbc.Save(ref errorMessage, ref tmpIqprList);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            else
            {
                DateTime startingDate = tmpIqprList[0].COUNTER_DATE;
                DateTime windowEnd = startingDate.AddDays(30);
                DateTime enteredDate = ip.iqprCounter.COUNTER_DATE;

                bool timePassed = false;

                if (enteredDate > windowEnd)
                {
                    timePassed = true;
                }

                if (timePassed)
                {
                    foreach (var item in tmpIqprList)
                    {
                        item.IS_WINDOWCLOSED = true;
                        item.UPDATE_DATE = DateTime.Now;
                    }
                    rc = dbc.Save(ref errorMessage, ref tmpIqprList);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                else
                {
                    var groupedRecords = tmpIqprList.GroupBy(record => new { record.COUNTER_DATE, record.SHIFT_NAME });
                    int yShiftCount = groupedRecords.Count(group => group.Key.SHIFT_NAME == "Y" && group.Key.COUNTER_DATE >= startingDate && group.Key.COUNTER_DATE <= windowEnd);
                    int wShiftCount = groupedRecords.Count(group => group.Key.SHIFT_NAME == "W" && group.Key.COUNTER_DATE >= startingDate && group.Key.COUNTER_DATE <= windowEnd);

                    int oShiftCount = isthreeshift?groupedRecords.Count(group=> group.Key.SHIFT_NAME=="O" && group.Key.COUNTER_DATE >= startingDate && group.Key.COUNTER_DATE <= windowEnd):-1;

                    if (yShiftCount >= 15 && wShiftCount >= 15 && (oShiftCount>=15 || oShiftCount== -1))
                    {
                        TB_M_IQPR_STATUS tmpIqprStatus = new TB_M_IQPR_STATUS();
                        whereCondition = "Where PK_ID_IQPR_GEN = " + op.iqprCounter.PK_ID_IQPR_GEN.ToString() + " order by PK_ID";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqprStatus);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        PutIQPRStatusUpdateIP ipdc = new PutIQPRStatusUpdateIP();
                        PutIQPRStatusUpdateOP opdc = new PutIQPRStatusUpdateOP();
                        tmpIqprStatus.IS_IQPR_CLOSED = true;
                        tmpIqprStatus.UPDATE_BY = ip.iqprCounter.UPDATE_BY;
                        ipdc.iqprStatus = tmpIqprStatus;
                        PutIQPRStatusUpdateBL BL = new PutIQPRStatusUpdateBL(ref dbc);
                        rc = BL.PutIQPRStatusUpdate(ref ipdc, ref opdc);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        PutIQPRGenerationNewBL BLtran = new PutIQPRGenerationNewBL(ref dbc);
                        ip.iqprTransaction.PK_ID_IQPR_GEN = op.iqprCounter.PK_ID_IQPR_GEN;
                        ip.iqprTransaction.IQPR_SECTION = "Countermeasure Sustainance";
                        ip.iqprTransaction.IQPR_ACTION = "Submit";
                        ip.iqprTransaction.REMARKS = "Closed";
                        ip.iqprTransaction.CREATED_BY = "VDEM";
                        ip.iqprTransaction.UPDATE_BY = "VDEM";
                        Tuple<int, string> tempValuetran = BLtran.PutIqprTransaction(ip.iqprTransaction);
                        if (tempValuetran.Item1 < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = tempValuetran.Item2;
                            op.returnValue = tempValuetran.Item1;
                            return rc;
                        }
                    }
                }
            }

            return rc;
        }

        public int PutIQPRScannedCopies(ref PutIQPRCounterNewIP ip, ref PutIQPRCounterNewOP op)
        {
            try
            {
                string operationType = ip.operationType;
                string folderName = ip.iqprNumber;
                string folderPath = Path.Combine(ip.applicationPath, folderName);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                else
                {
                    if (operationType.Equals("delete", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (var file in Directory.GetFiles(folderPath))
                        {
                            System.IO.File.Delete(file);
                        }
                    }
                }

                int index = 1;
                int filesCount = Directory.GetFiles(folderPath).Count();

                foreach (var pdfFile in ip.pdfFiles)
                {
                    var uniqueFileName = GetUniqueFileName(pdfFile.FileName, folderPath);
                    var filePath = Path.Combine(folderPath, uniqueFileName);
                    System.IO.File.WriteAllBytes(filePath, pdfFile.Content.ToArray());
                    index++;
                }

                PutIQPRGenerationNewBL BLnew = new PutIQPRGenerationNewBL(ref dbc);
                ip.iqprTransaction.PK_ID_IQPR_GEN = Convert.ToDecimal(ip.iqprID);
                Tuple<int, string> tempValue = BLnew.PutIqprTransaction(ip.iqprTransaction);
                if (tempValue.Item1 < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = tempValue.Item2;
                    op.returnValue = tempValue.Item1;
                    return rc;
                }

                return 1;
            }
            catch (Exception ex)
            {
                log.Error("Error: " + ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = -2;
                return -2;
            }
        }

        private string GetUniqueFileName(string fileName, string folderPath)
        {
            string uniqueFileName = fileName;

            int counter = 1;
            while (System.IO.File.Exists(Path.Combine(folderPath, uniqueFileName)))
            {
                uniqueFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{counter}{Path.GetExtension(fileName)}";
                counter++;
            }

            return uniqueFileName;
        }
    }
}
