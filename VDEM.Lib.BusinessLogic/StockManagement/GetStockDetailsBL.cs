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
    public class GetStockDetailsBL : BusinessLogicBC
    {
        public GetStockDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific suffix.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing suffix data</returns>
        public int GetStockDetails(ref GetStockDetailsIP ip, ref GetStockDetailsOP op)
        {

            List<TB_M_LOCATION_TYPE> tmpLocation = new List<TB_M_LOCATION_TYPE>();
            whereCondition = "Where PK_ID > 0 and IS_ACTIVE =  1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLocation);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            whereCondition = "Where PK_ID > 0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            DataTable tmpYardVehicles = new DataTable();
            string SqlQuery = @"select distinct(TVEH.VIN),VEH.BODY_NO,VEH.SUFFIX_CD,VEH.COLOR_CD,VEH.PK_ID_LOCATION,VEH.LOCATION_SCANNED_TIME,
                                VEH.CREATED_DATE,VEH.GALC_RO_DATE from TB_R_TARGET_VEH TVEH
                                left join VW_R_VEHICLE VEH on TVEH.VIN = VEH.VIN
                                left join TB_M_LOCATION_TYPE LT on LT.PK_ID = VEH.PK_ID_LOCATION";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpYardVehicles);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEHICLE> tmpVehiclesForYard = new List<VW_R_VEHICLE>();
            if (tmpYardVehicles.Rows != null && tmpYardVehicles.Rows.Count > 0)
            {
                foreach (DataRow row in tmpYardVehicles.Rows)
                {
                    VW_R_VEHICLE tmpkt = new VW_R_VEHICLE();
                    tmpkt.VIN = row["VIN"].ToString();
                    tmpkt.BODY_NO = row["BODY_NO"].ToString();
                    tmpkt.SUFFIX_CD = row["SUFFIX_CD"].ToString();
                    tmpkt.COLOR_CD = row["COLOR_CD"].ToString();
                    if (!string.IsNullOrEmpty(row["PK_ID_LOCATION"].ToString()))
                    {
                        tmpkt.PK_ID_LOCATION = Convert.ToDecimal(row["PK_ID_LOCATION"]);
                    }
                    if (!string.IsNullOrEmpty(row["LOCATION_SCANNED_TIME"].ToString()))
                    {
                        tmpkt.LOCATION_SCANNED_TIME = Convert.ToDateTime(row["LOCATION_SCANNED_TIME"]);
                    }
                    if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                    {
                        tmpkt.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["GALC_RO_DATE"].ToString()))
                    {
                        tmpkt.GALC_RO_DATE = Convert.ToDateTime(row["GALC_RO_DATE"]);
                    }
                    
                    tmpVehiclesForYard.Add(tmpkt);
                }
            }


                    List<decimal> locPkId = new List<decimal>();

            locPkId = tmpLocation.Select(x => x.PK_ID).Distinct().ToList();

            List<stockDetails> tmpStockDeatail = new List<stockDetails>();
            int plantStockCount = 0;
            int yardStockCount = 0;
            int totalCount = 0;
            int slotCount = 0;
            for(int i=0; i<locPkId.Count; i++)
            {
                stockDetails tmp = new stockDetails();

                tmp.PK_ID = locPkId[i].ToString();
                tmp.LOCATION_NAME = tmpLocation.FirstOrDefault(x => x.PK_ID == locPkId[i]).LOCATION_NAME;
                tmp.SLOTS = tmpLocation.FirstOrDefault(x => x.PK_ID == locPkId[i]).SLOTS;
                tmp.PLANT_STOCK = tmpVehicle.Where(X => X.PK_ID_LOCATION == locPkId[i] && X.GALC_RO_DATE == null).Count().ToString();
                tmp.YARD_STOCK = tmpVehiclesForYard.Where(X => X.PK_ID_LOCATION == locPkId[i] && X.GALC_RO_DATE != null).Count().ToString();
                tmp.TOTAL = (Convert.ToInt16(tmp.PLANT_STOCK) + Convert.ToInt16(tmp.YARD_STOCK)).ToString();
                plantStockCount += Convert.ToInt16(tmp.PLANT_STOCK);
                yardStockCount += Convert.ToInt16(tmp.YARD_STOCK);
                totalCount += Convert.ToInt16(tmp.TOTAL);
                slotCount += Convert.ToInt16(tmp.SLOTS);
                tmpStockDeatail.Add(tmp);
            }

            if(tmpStockDeatail.Count > 0)
            {
                stockDetails tmp = new stockDetails();
                tmp.PK_ID = "0";
                tmp.LOCATION_NAME = "TOTAL";
                tmp.PLANT_STOCK = plantStockCount.ToString();
                tmp.YARD_STOCK = yardStockCount.ToString();
                tmp.SLOTS = slotCount.ToString();
                tmp.TOTAL = totalCount.ToString();
                tmpStockDeatail.Add(tmp);
            }

            op.stockdetail = tmpStockDeatail;

            return rc;
        }
    }
}
