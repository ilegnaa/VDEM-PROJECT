using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleTransaction;
using System.Data;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
   
    public class GetInspMissVehicleDetailsBL : BusinessLogicBC
    {
        public GetInspMissVehicleDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific vehicle.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing vehicle data</returns>
        public int GetInspMissVehicleDetails(ref GetInspMissVehicleDetailsIP ip, ref GetInspMissVehicleDetailsOP op)
        {
            string SqlQuery = string.Empty;
            List<string> sParams = new List<string>();
            DataTable tmpdtTable = new DataTable();
            TB_M_PROCESS_MASTER tB_M_PROCESS_MASTER = new TB_M_PROCESS_MASTER();
            whereCondition = " Where PROCESS_CODE = '" + ip.processCode + "'";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_PROCESS_MASTER);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tB_M_PROCESS_MASTER != null && tB_M_PROCESS_MASTER.IS_MANDATORY == true)
            {
                if (ip.IsSubAssy)
                {
                    SqlQuery = @"DECLARE @PK_ID_PROCESS NUMERIC(18,0)

                         SET @PK_ID_PROCESS = {0}
                        SELECT 
                            VEH.PK_ID,
                            VEH.BODY_NO,
                            VEH.SUB_ASSEMBLY_PART_NUMBER,
                            VEH.ASSEMBLY_SEQ_NO
                        FROM 
                            TB_R_SUBASSEMBLY VEH
                        INNER JOIN 
                            TB_R_VEH_DEFECT_H DEFECT ON VEH.PK_ID = DEFECT.PK_ID_SUBASSEMBLY
                        WHERE 
                            DEFECT.IS_CLOSED = 0
                            AND DEFECT.PK_ID_SUBASSEMBLY IS NOT NULL
                            AND DECLARATION_TYPE = 5
                            AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0)
                            AND PK_ID_PROCESS = @PK_ID_PROCESS
                        ORDER BY 
                            VEH.PK_ID ASC
                                                  ;";

                }
                else
                {
                    SqlQuery = @"DECLARE @PK_ID_PROCESS NUMERIC(18,0)

                         SET @PK_ID_PROCESS = {0}
                        SELECT 
                            VEH.PK_ID,
                            VEH.BODY_NO,
                            VEH.VIN,
                            VEH.ASSEMBLY_SEQ_NO
                        FROM 
                            TB_R_VEHICLE VEH
                        INNER JOIN 
                            TB_R_VEH_DEFECT_H DEFECT ON VEH.PK_ID = DEFECT.PK_ID_VEHICLE
                        WHERE 
                            DEFECT.IS_CLOSED = 0
                            AND DEFECT.PK_ID_VEHICLE IS NOT NULL
                            AND DECLARATION_TYPE = 5
                            AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0)
                            AND PK_ID_PROCESS = @PK_ID_PROCESS
                        ORDER BY 
                            VEH.PK_ID ASC
                                                  ;";
                }
                

                sParams = new List<string>();
                sParams.Add(tB_M_PROCESS_MASTER.PK_ID.ToString());


                tmpdtTable = new DataTable();
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpdtTable);

                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                foreach (DataRow row in tmpdtTable.Rows)
                {
                    double VehicleId = 0;
                    PendingVehicleDetails pendingVehicle = new PendingVehicleDetails();
                    pendingVehicle.BODY_NO = row["BODY_NO"].ToString();
                    if (ip.IsSubAssy)
                    {
                        pendingVehicle.VIN_NO = row["SUB_ASSEMBLY_PART_NUMBER"].ToString();
                    }
                    else
                    {
                        pendingVehicle.VIN_NO = row["VIN"].ToString();

                    }
                    pendingVehicle.ASSY_NO = row["ASSEMBLY_SEQ_NO"].ToString();
                    double.TryParse(row["PK_ID"].ToString(), out VehicleId);
                    pendingVehicle.PK_ID_VEHICLE = VehicleId;
                    op.pendingVehicleDetails.Add(pendingVehicle);

                }
            }
            
            return rc;
        }
    }
}
