using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.BusinessLogic.VehicleInspection
{
    public class PostSpecInspectionDetailsBL : BusinessLogicBC
    {
        public PostSpecInspectionDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic Save Spec Inspection Details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int PostSpecInspectionDetails(ref PostSpecInspectionDetailsIP ip, ref PostSpecInspectionDetailsOP op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();

            SqlQueryTemplate = @"DECLARE @PK_ID_VEHICLE INT
                                    DECLARE @PK_ID_PROCESS INT
                                    DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(50)
                                    DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(50)
                                    DECLARE @INSPECTION_DEPT NVARCHAR(50)
                                    DECLARE @PHOTO_PATH NVARCHAR(100)

                                    SELECT @ABNORMAL_CONDITION_NAME = SPEC_CONDITION,@PHOTO_PATH = PHOTO_PATH FROM TB_M_SPEC_CONDITION SC WHERE IS_ACTIVE = 1 AND PK_ID = {4}

                                    SELECT @INSPECTION_CHECK_ITEM = SCMTR.SPEC_CHECK_ITEM_NAME,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_SPEC_CHECKLIST_MAPPING SCM
                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCMTR ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMTR.PK_ID 
                                    JOIN TB_M_USER_DEPT_MASTER UDM ON SCMTR.PK_ID_DEPARTMENT = UDM.PK_ID WHERE SCM.IS_ACTIVE = 1 AND SCM.PK_ID = {3}

                                    SELECT @PK_ID_PROCESS = PK_ID FROM TB_M_PROCESS_MASTER WHERE IS_ACTIVE = 1 AND PROCESS_CODE = '{1}'
                                    SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WHERE URN = '{2}'

                                    INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_SPEC_CHECK_ITEM_MAP,PK_ID_SELECTED_SPEC_CON,PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,
                                    INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,
                                    CREATED_BY,CREATED_DATE)
                                    values({3},{4},@PK_ID_VEHICLE,@PK_ID_PROCESS,{5},{6},@INSPECTION_CHECK_ITEM,@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,@INSPECTION_DEPT,'{1}',{7},'{0}',GETDATE())";

            foreach (SpecificationDetails oSpecDetails in ip.specInspectionDetails)
            {
                sParamValues = new List<String>();
                sParamValues.Add(ip.userId);
                sParamValues.Add(ip.processCode);
                sParamValues.Add(ip.vehicleURN);
                sParamValues.Add(oSpecDetails.specCheckItemMapId.ToString());
                sParamValues.Add(oSpecDetails.selectedSpecConditionId.ToString());
                sParamValues.Add(oSpecDetails.declarationType.ToString());
                sParamValues.Add(ip.defectSource.ToString());
                sParamValues.Add(oSpecDetails.isClosed.ToString());
                SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());

                QuerLists.Add(SqlQuery);
                log.Info("Spec defects Query: " + SqlQuery);
            }
            log.Info("Start PostSpecInspectionDetails() Execute Insert queries UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            log.Info("Specs Count: " + QuerLists.Count);
            rc = dbc.ExecuteSql(ref errorMessage, QuerLists);

            log.Info("End PostSpecInspectionDetails() Execute Insert queries UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            if (rc < 0)
            {
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            return rc;
        }
    }
}
