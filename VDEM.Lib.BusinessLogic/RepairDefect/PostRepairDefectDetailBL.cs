using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VehicleInspection;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.RepairDefectDetails;
using VDEM.Lib.Interface.VehicleInspection;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VDEM.Lib.BusinessLogic.RepairDefect
{
    public class PostRepairDefectDetailBL : BusinessLogicBC
    {
        public PostRepairDefectDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to fetch Process Inspection Summary on daily basis
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all process summary detais</returns>
        public int PostRepairDefectDetails(ref PostDefectDetailsIP ip, ref PostDefectDetailsOP op)

        {

            List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
            TB_M_PROCESS_MASTER tmpProcess = new TB_M_PROCESS_MASTER();
            TB_M_LINE_MASTER tmpLine = new TB_M_LINE_MASTER();
            whereCondition = "WHERE PK_ID = " + ip.pkIdVehicleDefectH.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefectH.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.pkIdVehicleDefectH.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpDefectH[0].IS_CLOSED == true)
            {
                op.returnMessage = "Defect No: " + ip.pkIdVehicleDefectH.ToString() + " is already closed by:" + tmpDefectH[0].UPDATE_BY;
                op.returnValue = -1;
                return -1;
            }
            if (ip.SubAssyMarriageDefectDetails != null && ip.SubAssyMarriageDefectDetails.Count > 0)
            {
                PostInspectionDefectsDetailsIP ipd = new PostInspectionDefectsDetailsIP();
                ipd.vehicleVIN = ip.VIN;
                ipd.shiftId = ip.shiftId;
                ipd.processCode = ip.processCode;
                whereCondition = " where PK_ID = " + tmpDefectH[0].PK_ID_PROCESS;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                whereCondition = " where PK_ID = " + tmpProcess.PK_ID_LINE;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                ipd.DivisionId = Convert.ToInt32(tmpLine.PK_ID_DIVISION);
                ipd.lineCode = tmpLine.LINE_CODE;
                ipd.userId = ip.userId;
                ipd.subAssyMarriageDefects = ip.SubAssyMarriageDefectDetails;
                PostInspectionDefectsDetailsOP opd = new PostInspectionDefectsDetailsOP();
                PostInspectionDefectsDetailsBL bl1 = new PostInspectionDefectsDetailsBL(ref dbc);
                
                rc = bl1.PostInspectionDefectsDetails(ref ipd, ref opd);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

            }

            if (ip.inLineRepairDecision?.ToUpper() == "REPAIR COMPLETE" || ip.inLineRepairDecision?.ToUpper() == "NOT A DEFECT")

            {
                string wherCon = "UPDATE TB_R_VEH_DEFECT_H SET IS_CLOSED = 1, UPDATE_DATE = GETDATE(), UPDATE_BY = '" + ip.userId + "' where PK_ID = "+ip.pkIdVehicleDefectH;
                rc = dbc.ExecuteSql(ref errorMessage, wherCon);
                if (rc < 0)
                {
                    log.Error("Error: Photo path updation" + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                
            }

           
            List<TB_R_VEH_DEFECT_D> tmpDefect = new List<TB_R_VEH_DEFECT_D>();
            TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
            whereCondition = " WHERE PK_ID = '" + tmpDefectH[0].PK_ID_PROCESS + "' AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }
            if (tbmProcessDtls == null && tbmProcessDtls.PK_ID_LINE == 0)
            {
                op.returnMessage = "Invalid process code";
                op.returnValue = -1;
                return rc;
            }

            TB_R_VEH_DEFECT_D vehDefect = new TB_R_VEH_DEFECT_D();
            vehDefect.PK_ID_RESP_SHOP = tmpDefectH[0].PK_ID_DEFECT_RESP_SHOP == 0 ? null : tmpDefectH[0].PK_ID_DEFECT_RESP_SHOP;
            vehDefect.PK_ID_RANK = tmpDefectH[0].PK_ID_DEFECT_RANK == 0 ? null : tmpDefectH[0].PK_ID_DEFECT_RANK;
            vehDefect.CREATED_DATE = DateTime.Now;
            vehDefect.UPDATE_DATE = DateTime.Now;
            vehDefect.PK_ID_VEH_DEFECT = tmpDefectH[0].PK_ID;
            vehDefect.PK_ID_LINE = tbmProcessDtls.PK_ID_LINE;
            vehDefect.REINSPECTION_DECISION = ip.inLineRepairDecision;
            vehDefect.CREATED_BY = ip.userId;
            vehDefect.UPDATE_BY = ip.userId;
            vehDefect.INLINE_REPAIR_COMMENT = ip.inLineRepairComment;
            vehDefect.INLINE_REPAIR_DECISION = "";
            vehDefect.REPAIRED_BY = ip.userId;
            vehDefect.REPAIRED_AUTH_BY = ip.userId;
            tmpDefect.Add(vehDefect);

            rc = dbc.Save(ref errorMessage, ref tmpDefect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.returnMessage = "Successfully inserted defect details";
            op.returnValue = 1;
            return 1;

        }
    }
}




    



