using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.StockManagement;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using VDEM.Lib.Interface.TransactionDataDump;

namespace VDEM.Lib.BusinessLogic.StockManagement
{
    public class GetVehDetailsForStockReportBL : BusinessLogicBC
    {
        public GetVehDetailsForStockReportBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch vehicle details for stock management report
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing vehcile and its defect data</returns>
        public int GetVehDetailsForStockReport(ref GetVehDetailsForStockReportIP ip, ref GetVehDetailsForStockReportOP op)
            {

            DataTable tmpVehDetails = new DataTable();
            string SqlQuery = @"select VEH.BODY_NO, VEH.SUFFIX_CD, VEH.COLOR_CD, VEH.VIN,
                                VEH.GALC_RO_DATE,VEH.PK_ID_LOCATION ,LT.LOCATION_NAME,VEH.LOCATION_SCANNED_TIME,
								VDH.INSPECTION_CHECK_ITEM
                                from VW_R_VEHICLE VEH 
                                left join TB_R_TARGET_VEH TVEH on TVEH.VIN = VEH.VIN
                                left join TB_M_LOCATION_TYPE LT on LT.PK_ID = VEH.PK_ID_LOCATION
								left join VW_R_VEH_DEFECT_H VDH on VDH.PK_ID_VEHICLE = VEH.PK_ID
                                where VEH.PK_ID_LOCATION" ;

            if (ip.locationPKId == "0")
            {
                SqlQuery += " > 0 and VEH.GALC_RO_DATE is  null order by VEH.PK_ID";
            }
            else
            {
                SqlQuery += " = " + ip.locationPKId + " and VEH.GALC_RO_DATE is  null order by VEH.PK_ID";
            }


            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpVehDetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }



            List<vehicleDetailsForStockReport> vehDetails = new List<vehicleDetailsForStockReport>();
            if (tmpVehDetails.Rows != null && tmpVehDetails.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehDetails.Rows)
                {
                    vehicleDetailsForStockReport tmpkt = new vehicleDetailsForStockReport();
                    tmpkt.BODY_NO = row["BODY_NO"].ToString();
                    tmpkt.SUFFIX = row["SUFFIX_CD"].ToString();
                    tmpkt.COLOR = row["COLOR_CD"].ToString();
                    tmpkt.VIN = row["VIN"].ToString();
                    tmpkt.DEFECT_1 = row["INSPECTION_CHECK_ITEM"].ToString();
                    tmpkt.LOCATION = row["LOCATION_NAME"].ToString();
                    tmpkt.TRACKED_TIME = row["LOCATION_SCANNED_TIME"].ToString();
                    vehDetails.Add(tmpkt);

                }

            }

            DataTable tmpVehDetailsForYard = new DataTable();
            string SqlQuery1 = @"select VEH.BODY_NO,VEH.SUFFIX_CD,VEH.COLOR_CD,TVEH.VIN,
                                VEH.GALC_RO_DATE,VEH.PK_ID_LOCATION ,LT.LOCATION_NAME,VEH.LOCATION_SCANNED_TIME,
                                VDH.INSPECTION_CHECK_ITEM
                                from TB_R_TARGET_VEH TVEH
                                left join VW_R_VEHICLE VEH on TVEH.VIN = VEH.VIN
                                left join TB_M_LOCATION_TYPE LT on LT.PK_ID = VEH.PK_ID_LOCATION
                                left join VW_R_VEH_DEFECT_H VDH on VDH.PK_ID_VEHICLE = VEH.PK_ID
                                where VEH.PK_ID_LOCATION";
            if(ip.locationPKId == "0")
            {
                SqlQuery1 += " > 0 and VEH.GALC_RO_DATE is not null order by VEH.PK_ID";
            }
            else
            {
                SqlQuery1 += " = " + ip.locationPKId + " and VEH.GALC_RO_DATE is not null order by VEH.PK_ID";
            }
            

            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref tmpVehDetailsForYard);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehDetailsForYard.Rows != null && tmpVehDetailsForYard.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehDetailsForYard.Rows)
                {
                    vehicleDetailsForStockReport tmpkt = new vehicleDetailsForStockReport();
                    tmpkt.BODY_NO = row["BODY_NO"].ToString();
                    tmpkt.SUFFIX = row["SUFFIX_CD"].ToString();
                    tmpkt.COLOR = row["COLOR_CD"].ToString();
                    tmpkt.VIN = row["VIN"].ToString();
                    tmpkt.DEFECT_1 = row["INSPECTION_CHECK_ITEM"].ToString();
                    tmpkt.LOCATION = row["LOCATION_NAME"].ToString();
                    tmpkt.TRACKED_TIME = row["LOCATION_SCANNED_TIME"].ToString();
                    vehDetails.Add(tmpkt);

                }

            }

            List<string> vinNumbers = new List<string>();

            vinNumbers = vehDetails.Select(x=> x.VIN).Distinct().ToList();

            //vehDetails.RemoveAll(x=> x.DEFECT_1 == null || x.DEFECT_1 != "");

            List<vehicleDetailsForStockReport> tmpList = new List<vehicleDetailsForStockReport>();
            List<vehicleDetailsForStockReport> finalList = new List<vehicleDetailsForStockReport>();

            for (int i = 0;i< vinNumbers.Count; i++)
            {
               vehicleDetailsForStockReport tmp = new vehicleDetailsForStockReport();

                tmpList = vehDetails.Where(x=> x.VIN == vinNumbers[i]).ToList();

                tmp.BODY_NO = tmpList[0].BODY_NO.ToString();
                tmp.SUFFIX = tmpList[0].SUFFIX.ToString();
                tmp.COLOR = tmpList[0].COLOR.ToString();
                tmp.VIN = tmpList[0].VIN.ToString();
                tmp.LOCATION = tmpList[0].LOCATION.ToString();
                tmp.TRACKED_TIME = tmpList[0].TRACKED_TIME.ToString();

                for(int j=0; j<tmpList.Count; j++)
                {
                    if (j == 0)
                    {
                        tmp.DEFECT_1 = tmpList[j].DEFECT_1;
                    }
                    if (j == 1)
                    {
                        tmp.DEFECT_2 = tmpList[j].DEFECT_1;
                    }
                    if (j == 2)
                    {
                        tmp.DEFECT_3 = tmpList[j].DEFECT_1;
                    }
                    if (j == 3)
                    {
                        tmp.DEFECT_4 = tmpList[j].DEFECT_1;
                    }
                    if (j == 4)
                    {
                        tmp.DEFECT_5 = tmpList[j].DEFECT_1;
                    }
                    if (j == 5)
                    {
                        break;  
                    }

                }
                finalList.Add(tmp);
            }

            op.vehicleDetailsForStockReport = finalList;

            return rc;
        }
    }
}
