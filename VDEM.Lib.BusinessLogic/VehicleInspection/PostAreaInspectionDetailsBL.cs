using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.BusinessLogic.VehicleInspection
{
    
    public class PostAreaInspectionDetailsBL : BusinessLogicBC
    {
        public PostAreaInspectionDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic Save Area Inspection Details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int PostAreaInspectionDetails(ref PostAreaInspectionDetailsIP ip, ref PostAreaInspectionDetailsOP op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            String oTempFilePath = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            SqlQueryTemplate = @"DECLARE @AREA_NAME NVARCHAR(50)
                                    DECLARE @PK_ID_VEHICLE INT
                                    DECLARE @PK_ID_PROCESS INT
                                    DECLARE @ABNORMAL_CONDITION_NAME NVARCHAR(50)
                                    DECLARE @INSPECTION_CHECK_ITEM NVARCHAR(50)
                                    DECLARE @INSPECTION_DEPT NVARCHAR(50)
                                    DECLARE @PHOTO_PATH NVARCHAR(100)
									DECLARE @PRIORITY NVARCHAR(100)

                                    SELECT @ABNORMAL_CONDITION_NAME = AC.ABNORMAL_CONDITION_NAME,@INSPECTION_CHECK_ITEM = IC.VEHICLE_INSPECTION_CHECK_ITEM,
                                    @PHOTO_PATH = IC.PHOTO_PATH,@INSPECTION_DEPT = UDM.USER_DEPARTMENT_NAME 
                                    FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP CGACM
                                    LEFT JOIN TB_M_ABNORMAL_CONDITION AC ON CGACM.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                    LEFT JOIN TB_M_INSP_CHECKITEM IC ON CGACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                                    LEFT JOIN TB_M_USER_DEPT_MASTER UDM ON IC.PK_ID_DEPARTMENT = UDM.PK_ID WHERE CGACM.IS_ACTIVE = 1 AND CGACM.PK_ID = {3}

                                    SELECT @PK_ID_PROCESS = PK_ID FROM TB_M_PROCESS_MASTER WHERE IS_ACTIVE = 1 AND PROCESS_CODE = '{1}'
                                    SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WHERE URN = '{2}'
                                    SELECT @AREA_NAME = AREA_NAME FROM TB_M_AREA_MASTER WHERE IS_ACTIVE = 1 AND PK_ID = {4}
									SELECT @PRIORITY = DEFECT_PRIORITY_NAME FROM TB_M_DEFECT_PRIORITY_MASTER WHERE IS_ACTIVE = 1 AND PK_ID = {7}

                                    INSERT INTO TB_R_VEH_DEFECT_H(
                                    PK_ID_CHEKITEM_GR_ABR_CON,PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_PROIRITY,VEHICLE_AREA,INSPECTION_CHECK_ITEM,
                                    ABNORMILITY_CONDITION,DEFECT_PHOTO_PATH,ACTUAL_VALUE,INSPECTION_DEPT,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE
                                    )
                                    VALUES({3},@PK_ID_VEHICLE,@PK_ID_PROCESS,{5},{6},@PRIORITY,@AREA_NAME,@INSPECTION_CHECK_ITEM,@ABNORMAL_CONDITION_NAME,@PHOTO_PATH,{9},
                                    @INSPECTION_DEPT,'{1}',{8},'{0}',GETDATE())";

            foreach (CheckItemDetails ocheckItem in ip.areaInspectionDetails)
            {
                sParamValues = new List<string>();
                sParamValues.Add(ip.userId);
                sParamValues.Add(ip.processCode);
                sParamValues.Add(ip.vehicleURN);
                sParamValues.Add(ocheckItem.chkItemAbnConId.ToString());
                sParamValues.Add(ocheckItem.areaId.ToString());
                sParamValues.Add(ocheckItem.declarationType.ToString());
                sParamValues.Add(ip.defectSource.ToString());
                sParamValues.Add(ocheckItem.isClosed.ToString());
                sParamValues.Add(ocheckItem.actualValue.ToString());
                SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());

                QuerLists.Add(SqlQuery);
                log.Info("Area defect Query: " + SqlQuery);
            }

            log.Info("Start PostAreaInspectionDetails() Execute Insert queries UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
            log.Info("Area defects Count: " + QuerLists.Count);

            rc = dbc.ExecuteSql(ref errorMessage, QuerLists);

            log.Info("Start PostAreaInspectionDetails() Execute Insert queries UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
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
