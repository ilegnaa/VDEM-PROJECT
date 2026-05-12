using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.SpecCheckItemFamily;
using System.Linq;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemFamily
{
    public class GetSpecCheckItemFamilyListBL : BusinessLogicBC
    {
        public GetSpecCheckItemFamilyListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetSpecCheckItemFamilyList(ref GetSpecCheckItemFamilyListIP ip, ref GetSpecCheckItemFamilyListOP op)
        {
            if (ip.plantpkid != "ALL")
            {
                whereCondition += " and SF.PK_ID_PLANT = " + ip.plantpkid;
            }
            if (ip.modelpkid != "ALL")
            {
                whereCondition += " and SF.PK_ID_MODEL = " + ip.modelpkid;
            }
            if (ip.familyName != "ALL")
            {
                whereCondition += " and SF.FAMILY_NAME = '" + ip.familyName + "' ";
            }
            if (ip.suffixpkid != "ALL")
            {
                whereCondition += " and SF.SUFFIX_NAME = '" + ip.suffixpkid + "' ";
            }

            string SqlQuery = @"SELECT SF.PK_ID, PM.PLANT_NAME, MM.MODEL_NAME , SC.SPEC_CHECK_ITEM_NAME , 
                                SF.FAMILY_NAME, SF.BASE_VALUE,SF.SUFFIX_NAME
                                FROM TB_M_SPECITEM_FAMILY SF
                                LEFT JOIN TB_M_PLANT_MASTER PM ON SF.PK_ID_PLANT = PM.PK_ID
                                LEFT JOIN TB_M_MODEL_MASTER MM ON SF.PK_ID_MODEL = MM.PK_ID
                                LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SC ON SF.PK_ID_SPECITEM = SC.PK_ID 
                                WHERE SF.PK_ID > 0 AND SF.IS_ACTIVE = 1 AND SF.BASE_VALUE = 1 " + whereCondition;

            DataTable tmpSpecFamily = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpSpecFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecFamily.Rows != null && tmpSpecFamily.Rows.Count > 0)
            {
                foreach (DataRow row in tmpSpecFamily.Rows)
                {
                    SPECITEM_FAMILY tmpSpec = new SPECITEM_FAMILY();
                    tmpSpec.PK_ID = (decimal)row["PK_ID"];
                    tmpSpec.PLANT_NAME = row["PLANT_NAME"].ToString();
                    tmpSpec.MODEL_NAME = row["MODEL_NAME"].ToString();
                    tmpSpec.SPEC_CHECK_ITEM_NAME = row["SPEC_CHECK_ITEM_NAME"].ToString();
                    tmpSpec.FAMILY_NAME = row["FAMILY_NAME"].ToString();
                    tmpSpec.SUFFIX_NAME = row["SUFFIX_NAME"].ToString();
                    tmpSpec.BASE_VALUE = (bool)row["BASE_VALUE"];
                    op.specFamilyMaster.Add(tmpSpec);
                }
            }

            return rc;
        }
    }
}
