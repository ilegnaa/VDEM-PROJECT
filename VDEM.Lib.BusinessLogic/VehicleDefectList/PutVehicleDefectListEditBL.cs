using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleDefectList;
using System.Collections.Generic;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.VehicleDefectList
{
    public class PutVehicleDefectListEditBL : BusinessLogicBC
    {
        public PutVehicleDefectListEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to update VehicleDefectList.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleDefectListEdit(ref PutVehicleDefectListEditIP ip, ref PutVehicleDefectListEditOP op)
        {
            var defectId = string.Join(",", ip.DefectID.ToArray());

            List<TB_R_VEH_DEFECT_D> tmpDefectList = new List<TB_R_VEH_DEFECT_D>();

            if (ip.DefectID.Count > 1)
            {
                whereCondition = "WHERE PK_ID IN (" + defectId + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectList);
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
                TB_R_VEH_DEFECT_D tmpDefect = new TB_R_VEH_DEFECT_D();
                whereCondition = "WHERE PK_ID = " + defectId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefect);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpDefect.PK_ID != 0)
                {
                    tmpDefectList.Add(tmpDefect);
                }
            }

            List<TB_R0_VEH_DEFECT_D> tmpR0Defect = new List<TB_R0_VEH_DEFECT_D>();
            whereCondition = "WHERE PK_ID in (" + defectId + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0Defect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefectList.Count > 0)
            {
                List<TB_R_VEH_DEFECT_D> defcttble = new List<TB_R_VEH_DEFECT_D>();
                defcttble.AddRange(tmpDefectList);

                foreach (var item in defcttble)
                {
                    item.PK_ID = 0;
                    item.PK_ID_RESP_SHOP = ip.ShopID;
                    item.PK_ID_RANK = ip.RankID;
                    item.UPDATE_BY = ip.userId;
                    item.UPDATE_DATE = DateTime.Now;
                }

                rc = dbc.Save(ref errorMessage, ref defcttble);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            if (tmpR0Defect.Count > 0)
            {
                List<TB_R_VEH_DEFECT_D> defctRtble = new List<TB_R_VEH_DEFECT_D>();

                foreach (var item in tmpR0Defect)
                {
                    TB_R_VEH_DEFECT_D newTab = new TB_R_VEH_DEFECT_D();
                    newTab.PK_ID = 0;
                    newTab.PK_ID_RESP_SHOP = ip.ShopID;
                    newTab.PK_ID_RANK = ip.RankID;
                    newTab.UPDATE_BY = ip.userId;
                    newTab.UPDATE_DATE = DateTime.Now;

                    newTab.PK_ID_VEH_DEFECT = item.PK_ID_VEH_DEFECT;
                    newTab.PK_ID_LINE = item.PK_ID_LINE;
                    newTab.REPAIRED_BY = item.REPAIRED_BY;
                    newTab.ACTUAL_VALUE = item.ACTUAL_VALUE;
                    newTab.REINSPECTION_COUNT = item.REINSPECTION_COUNT;
                    newTab.REMARKS = item.REMARKS;
                    newTab.REINSPECTION_DECISION = item.REINSPECTION_DECISION;
                    newTab.CREATED_BY = item.CREATED_BY;
                    newTab.CREATED_DATE = item.CREATED_DATE;
                    defctRtble.Add(newTab);
                }

                rc = dbc.Save(ref errorMessage, ref defctRtble);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }


                List<string> tmpQueryList = new List<string>();
                var deId = string.Join(",", defctRtble.Select(x=>x.PK_ID).ToArray());
                string Query = @"INSERT INTO TB_R0_VEH_DEFECT_D SELECT VDD.* FROM TB_R_VEH_DEFECT_D VDD WHERE VDD.PK_ID in (" + deId + ")";
                tmpQueryList.Add(Query);

                rc = dbc.ExecuteSql(ref errorMessage, tmpQueryList);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string awe = string.Join(",", defctRtble.Select(x => x.PK_ID).ToArray());
                whereCondition = "Where PK_ID in ( " + awe + " )";
                rc = dbc.DeleteAllRowsCondition(ref errorMessage, "TB_R_VEH_DEFECT_D", whereCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

            }

            op.returnValue = 2;
            
            return rc;
        }
    }
}
