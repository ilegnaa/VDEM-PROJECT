using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetVehicleExportValidationBL : BusinessLogicBC
    {
        private int _CngInspectionValue;
        public GetVehicleExportValidationBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetTransactionWebDetailIP ip)
        {
            
            _CngInspectionValue = ip.CngInspection;
           
        }
        /// <summary>
        /// Business logic to fetch detail of specific TransactionWeb.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb data</returns>
        public int GetVehicleExportValidation(ref GetTransactionWebDetailIP ip, ref GetTransactionWebDetailOP op)
        {
            Initialize(ip);
            TB_R_VEHICLE tmpVehicle = new TB_R_VEHICLE();
            whereCondition = " Where VIN = '" + ip.vinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.isVehKaku = tmpVehicle.EXPORT_STATUS ? true : false;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_LINE_SFX_MAP> tmpLineSfxMap = new List<TB_M_LINE_SFX_MAP>();
            whereCondition = " Where PK_ID > 0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfxMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var LineValue = tmpLine.FirstOrDefault(x => x.IS_POSTPLANTISNP == true);
            tmpVehicle.MANUAL_CD = (!string.IsNullOrWhiteSpace(tmpVehicle.MANUAL_CD)) ? tmpVehicle.MANUAL_CD : "#";
            string inputStr = tmpVehicle.SUFFIX_CD + tmpVehicle.MANUAL_CD;
            #region CNG inspection commented in P1
            if (tmpLine.SingleOrDefault(x => x.PK_ID == _CngInspectionValue)?.IS_MANDATORY == true)
            {
                var modelCode = ip.PK_ID_MODEL;
                var cngline = tmpLineSfxMap.SingleOrDefault(x => x.PK_ID_LINE == _CngInspectionValue && x.PK_ID_MODEL == modelCode);
                if (cngline != null)
                {
                    List<string> Suffixes = cngline.SUFFIX_STR.Split(',').ToList();
                    if (Suffixes.Any(x => x == "ALL"))
                    {
                        op.isCngVehicle = true;
                    }
                    else
                    {
                        op.isCngVehicle = Suffixes.Any(x => x == inputStr);
                    }
                }
            }
            #endregion
            if (LineValue != null)
            {
                var modelID = ip.PK_ID_MODEL;
                var selectedline = tmpLineSfxMap.FirstOrDefault(x => x.PK_ID_LINE == LineValue.PK_ID && x.PK_ID_MODEL == modelID);
                if (selectedline != null)
                {
                    List<string> Suffixes = selectedline.SUFFIX_STR.Split(',').ToList();
                    if (Suffixes.Any(x => x == "ALL"))
                    {
                        op.isExportVehicle = true;
                    }
                    else
                    {
                        op.isExportVehicle = Suffixes.Any(x => x == inputStr);
                    }
                }
            }

            return rc;
        }
    }
}
