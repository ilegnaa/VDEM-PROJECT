using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutTransactionWebRevertBL : BusinessLogicBC
    {
        public PutTransactionWebRevertBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Revert a TransactionWeb.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransactionWebRevert(ref PutTransactionWebRevertIP ip, ref PutTransactionWebRevertOP op)
        {
            
            string DefectID = string.Join(",", ip.vehDefectPkid);
            List<int> tmpID = ip.vehDefectPkid.Select(int.Parse).ToList();

            List<TB_R_VEH_DEFECT_H> tmpDefectsH = new List<TB_R_VEH_DEFECT_H>();
            whereCondition = "Where PK_ID in (" + DefectID + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectsH);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string tmpPrevdefectId = string.Join(",",tmpDefectsH.Select(x=> Convert.ToInt32(x.PK_ID_DEFECT_REF)).ToList());

            var veh_Pk_Id = tmpDefectsH.Select(t => t.PK_ID_VEHICLE.ToString()).ToList();
            string PK_Id_Veh = veh_Pk_Id.FirstOrDefault();


            List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
            whereCondition = "Where PK_ID in (" + PK_Id_Veh + ") AND KAKU_STATUS=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpvehicle.Count() > 0)
            {
                log.Error("Error: " + errorMessage);
                rc = 7;
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                //If our condition got matches, we are returning the Kaku line Id as return value.
                return rc;
            }

            whereCondition = "UPDATE TB_R_VEH_DEFECT_H SET IS_CLOSED = 'False', UPDATE_BY = '" + ip.createdUserName + "' WHERE PK_ID in (" + DefectID + ")";
            rc = dbc.ExecureNonQuery(ref errorMessage, whereCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_R_VEH_DEFECT_D> tmpDefects = new List<TB_R_VEH_DEFECT_D>();
            whereCondition = " Where PK_ID_VEH_DEFECT in (" + DefectID + ") ORDER BY CREATED_DATE";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> SelectedID = new List<decimal>();

            foreach (int item in tmpID)
            {
                var tmpList = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item).ToList();
                var lastItem = tmpList[tmpList.Count - 1];
                SelectedID.Add(lastItem.PK_ID);
            }

            string DeleteId = string.Join(",", SelectedID);
            whereCondition = "WHERE PK_ID in (" + DeleteId + ")";
            rc = dbc.DeleteAllRowsCondition(ref errorMessage, "TB_R_VEH_DEFECT_D", whereCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if(!string.IsNullOrEmpty(tmpPrevdefectId) && tmpPrevdefectId != "0") 
            {
                string prevdefectwhereCondition = "UPDATE TB_R_VEH_DEFECT_H SET IS_CLOSED = 'False', UPDATE_BY = '" + ip.createdUserName + "' WHERE PK_ID in (" + tmpPrevdefectId + ")";
                rc = dbc.ExecureNonQuery(ref errorMessage, prevdefectwhereCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                List<TB_R_VEH_DEFECT_D> tmpprevDefects = new List<TB_R_VEH_DEFECT_D>();
                whereCondition = " Where PK_ID_VEH_DEFECT in (" + tmpPrevdefectId + ") ORDER BY CREATED_DATE";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpprevDefects);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<decimal> SelectedPrevdefectID = new List<decimal>();
                List<int> tmpPrevdefectID = tmpDefectsH.Select(x => Convert.ToInt32(x.PK_ID_DEFECT_REF)).ToList();

                foreach (int item in tmpPrevdefectID)
                {
                    var tmpList = tmpprevDefects.Where(x => x.PK_ID_VEH_DEFECT == item).ToList();
                    var lastItem = tmpList[tmpList.Count - 1];
                    SelectedPrevdefectID.Add(lastItem.PK_ID);
                }
                string prevdefectdeleteId = string.Join(",", SelectedPrevdefectID);
                whereCondition = "WHERE PK_ID in (" + prevdefectdeleteId + ")";
                rc = dbc.DeleteAllRowsCondition(ref errorMessage, "TB_R_VEH_DEFECT_D", whereCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

            }
            if(tmpDefectsH[0].DECLARATION_TYPE == 9 && tmpDefectsH[0].PK_ID_SUBASSEMBLY!=0)
            {
                string SqlQuery = @"
                                 UPDATE TB_R_SUBASSEMBLY SET PK_ID_VEHICLE=null WHERE PK_ID={1}
                                 UPDATE TB_R_VEHICLE_QUEUE SET PK_ID_VEHICLE=null,IS_ACTIVE=1 WHERE PK_ID_SUBASSY={1}
                                 UPDATE TB_R_VEH_ENTRY_COUNT SET PK_ID_VEHICLE=null WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_VEH_PR_SCAN_HIST SET PK_ID_VEHICLE=null WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_VEH_DEFECT_H SET PK_ID_SUBASSEMBLY=null,IS_CLOSED=0 WHERE PK_ID={2}
                                 UPDATE TB_R_VEH_DEFECT_H SET PK_ID_VEHICLE=null WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_HENKATEN_DETAILS
                                        SET 
                                            START_PK_ID_VEHICLE = CASE 
                                                WHEN START_PK_ID_SUB_ASSY = {1} THEN null
                                                ELSE START_PK_ID_VEHICLE 
                                            END,
                                            END_PK_ID_VEHICLE = CASE 
                                                WHEN END_PK_ID_SUB_ASSY = {1} THEN null 
                                                ELSE END_PK_ID_VEHICLE 
                                            END
                                        WHERE 
                                            START_PK_ID_SUB_ASSY = {1} 
                                            OR END_PK_ID_SUB_ASSY = {1} 
                                UPDATE TB_R_HENKATEN_VEHICLE_MAP SET PK_ID_VEHICLE=null WHERE PK_ID_SUBASSY={1}
                                UPDATE TB_R_CRITICAL_CHECKITEMS SET PK_ID_VEHICLE=null WHERE PK_ID_SUB_ASSY={1}
                                 ";
                List<string> param = new List<string>();
                param.Add(tmpDefectsH[0].PK_ID_VEHICLE.ToString());
                param.Add(tmpDefectsH[0].PK_ID_SUBASSEMBLY.ToString());
                param.Add(tmpDefectsH[0].PK_ID.ToString());
                SqlQuery = String.Format(SqlQuery, param.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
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
