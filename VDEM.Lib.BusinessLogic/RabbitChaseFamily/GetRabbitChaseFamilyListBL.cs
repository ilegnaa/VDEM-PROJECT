using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.RabbitChaseFamilyMaster;

namespace VDEM.Lib.BusinessLogic.RabbitChaseFamily
{
    public class GetRabbitChaseFamilyListBL : BusinessLogicBC
    {
        public GetRabbitChaseFamilyListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch RabbitChaseFamilyList data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing RabbitChaseFamilyList data</returns>
        public int GetRabbitChaseFamilyList(ref GetRabbitChaseFamilyListIP ip, ref GetRabbitChaseFamilyListOP op)
        {
            if (ip.plantpkid != "ALL")
            {
                whereCondition += " and RF.PK_ID_PLANT = " + ip.plantpkid;
            }
            if (ip.divisionpkid != "ALL")
            {
                whereCondition += " and RF.PK_ID_DIVISION = " + ip.divisionpkid;
            }

            if (ip.departmentpkid != "ALL")
            {
                whereCondition += " and RF.PK_ID_DEPARTMENT = " + ip.departmentpkid;
            }

            if (ip.linepkid != "ALL")
            {
                whereCondition += " and RF.PK_ID_LINE = " + ip.linepkid;
            }

            if (ip.familyName != "ALL")
            {
                whereCondition += " and RF.FAMILY_NAME = '" + ip.familyName + "' ";
            }

            string SqlQuery = @"SELECT RF.PK_ID,PM.PLANT_NAME, DM.DIVISION_NAME,UD.USER_DEPARTMENT_NAME,
                                LM.LINE_NAME , PRM.PROCESS_NAME , 
                                RF.FAMILY_NAME, RF.IS_ACTIVE
                                FROM TB_M_RABBITCHASE_FAMILY RF
                                LEFT JOIN TB_M_PLANT_MASTER PM ON RF.PK_ID_PLANT = PM.PK_ID
                                LEFT JOIN TB_M_DIVISION_MASTER DM ON RF.PK_ID_DIVISION = DM.PK_ID
                                LEFT JOIN TB_M_USER_DEPT_MASTER UD ON RF.PK_ID_DEPARTMENT = UD.PK_ID
                                LEFT JOIN TB_M_LINE_MASTER LM ON RF.PK_ID_LINE = LM.PK_ID
                                LEFT JOIN TB_M_PROCESS_MASTER PRM ON RF.PK_ID_PROCESS = PRM.PK_ID
                                WHERE RF.PK_ID > 0 AND RF.PROCESS_ORDER = 1 " + whereCondition + " Order By LM.DISPLAY_SEQUENCE, RF.FAMILY_NAME";

            DataTable tmpRabbitChaseFamily = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpRabbitChaseFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpRabbitChaseFamily.Rows != null && tmpRabbitChaseFamily.Rows.Count > 0)
            {
                foreach (DataRow row in tmpRabbitChaseFamily.Rows)
                {
                    RABBITCHASE_FAMILY tmpRabbitChase = new RABBITCHASE_FAMILY();
                    tmpRabbitChase.PK_ID = (decimal)row["PK_ID"];
                    tmpRabbitChase.PLANT_NAME = row["PLANT_NAME"].ToString();
                    tmpRabbitChase.DIVISION_NAME = row["DIVISION_NAME"].ToString();
                    tmpRabbitChase.DEPARTMENT_NAME = row["USER_DEPARTMENT_NAME"].ToString();
                    tmpRabbitChase.LINE_NAME = row["LINE_NAME"].ToString();
                    tmpRabbitChase.FAMILY_NAME = row["FAMILY_NAME"].ToString();
                    tmpRabbitChase.IS_ACTIVE = row["IS_ACTIVE"].ToString();
                    op.rabbitChaseFamilyMaster.Add(tmpRabbitChase);
                }
            }

            return rc;
        }
    }
}
