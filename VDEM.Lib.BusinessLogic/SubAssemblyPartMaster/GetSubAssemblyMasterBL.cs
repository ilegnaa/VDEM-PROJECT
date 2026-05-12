using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SubAssemblyMaster;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    public class GetSubAssemblyMasterBL : BusinessLogicBC
    {
        public GetSubAssemblyMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for line master
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for line master</returns>
        public int GetSubAssemblyMaster(ref GetSubAssemblyMasterIP ip, ref GetSubAssemblyMasterOP op)
        {
            List<TB_M_SUB_ASSEMBLY_PART_MASTER> subAssemblyMaster = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = " Where PK_ID > 0 order by SUB_ASSEMBLY_PART_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref subAssemblyMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.subAssemblyMaster = subAssemblyMaster;

            List<TB_M_USER_DEPT_MASTER> tmpDepartment = new List<TB_M_USER_DEPT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by USER_DEPARTMENT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDepartment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.departmentMaster = tmpDepartment;

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_COMPANY_MASTER> tmpCompany = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by COMPANY_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.companyMaster = tmpCompany;

            List<TB_M_AREA_MAIN> areaMaster = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by AREA_MAIN_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref areaMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMaster = areaMaster;


            List<TB_M_DEFECT_RANK_MASTER> rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFECT_RANK_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref rankMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.rankMaster = rankMaster;

            List<TB_M_DEFECT_RESP_MASTER> respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFECT_RESP_SHOP_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref respMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.respMaster = respMaster;


            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_PROCESS_MASTER> processMaster = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PROCESS_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref processMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = processMaster;

            List<TB_M_ABNORMAL_CONDITION> abnormalMaster = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ABNORMAL_CONDITION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref abnormalMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalMaster = abnormalMaster;

            List<TB_M_DEFECT_CATAGORY_MASTER> defectCategoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFECT_CATAGORY_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref defectCategoryMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectCategoryMaster = defectCategoryMaster;

            List<TB_M_ZONE_MASTER> zoneMaster = new List<TB_M_ZONE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ZONE_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref zoneMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.zoneMaster = zoneMaster;

            List<TB_M_LINE_MASTER> tmpMarriageLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 and IS_SUBLINE = 0 order by DISPLAY_SEQUENCE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMarriageLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.marriageLineMaster = tmpMarriageLine;

            List<TB_M_PROCESS_MASTER> defectprocessMaster = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PROCESS_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref defectprocessMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectprocessMaster = defectprocessMaster;

            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by MODEL_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            List<TB_M_LINE_SFX_MAP> tmpLineSfx = new List<TB_M_LINE_SFX_MAP>();
            whereCondition = " Where IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfx);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineSfxMap = tmpLineSfx;
            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_SUFFIX_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_MANUAL_SFX_MAP> tmpMan = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (var item in tmpMan)
            {
                item.VEHICLE_MANUAL_CODE = tmpSuffix.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
            }

            op.suffixMaster = tmpMan.OrderBy(x => x.VEHICLE_MANUAL_CODE).ToList();
            List<TB_M_SUB_ASSEMBLY_SFX_MAP> subAssemblySuffixMap = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
            whereCondition = " Where IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref subAssemblySuffixMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.subAssemblySuffixMap = subAssemblySuffixMap;
            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE =1 order by KATASHIKI_CD ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.katashikiMaster = tmpKatashiki;
            return rc;
        }
    }
}