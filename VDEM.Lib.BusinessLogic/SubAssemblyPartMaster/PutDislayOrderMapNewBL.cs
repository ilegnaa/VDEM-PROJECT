using System;
using VDEM.Lib.Database;
using System.Collections.Generic;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SubAssemblyMaster;
using System.Linq;
using System.Text;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    public class PutDislayOrderMapNewBL : BusinessLogicBC
    {
        public PutDislayOrderMapNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Save check
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Check Item group abnormal condition data</returns>
        public int PutDislayOrderMapNew(ref PutDislayOrderMapNewIP ip, ref PutDislayOrderMapNewOP op)
        {

            //List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpSub = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();

            //DataTable marriageUpdateTable = new DataTable();
            //marriageUpdateTable.Columns.Add("PK_ID", typeof(int));
            //marriageUpdateTable.Columns.Add("MARRIAGE_DISPLAY_ORDER", typeof(int));

            //foreach (var item in ip.grpsubasemblydata)
            //{
            //    if (item.PK_ID == 0)
            //    {
            //        op.returnMessage = "PK_ID is Equal To Zero, Primary Key ID = " + item.PK_ID.ToString();
            //        op.returnValue = -1;
            //        return -1;
            //    }

            //    marriageUpdateTable.Rows.Add(item.PK_ID, item.MARRIAGE_DISPLAY_ORDER);
            //}

            //// Build SQL update string from DataTable
            //StringBuilder updateQuery = new StringBuilder();

            //foreach (DataRow row in marriageUpdateTable.Rows)
            //{
            //    int pkId = (int)row["PK_ID"];
            //    int marriageDisplayOrder = (int)row["MARRIAGE_DISPLAY_ORDER"];

            //    updateQuery.Append($@"
            //    UPDATE TB_M_SUB_ASSEMBLY_PART_MASTER
            //    SET MARRIAGE_DISPLAY_ORDER = {marriageDisplayOrder}
            //    WHERE PK_ID = {pkId};
            //");
            //}

            //string finalQuery = updateQuery.ToString();

            //int rc = dbc.ExecuteSql(ref errorMessage, finalQuery);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //op.returnMessage = "Marriage display order updated successfully.";
            //op.returnValue = 1;

            //return rc;
            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpSubAssembly = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = " Where PK_ID_PROCESS_MASTER = '" + ip.grpsubasemblydata[0].PK_ID_PROCESS_MASTER + "'and  PK_ID_MODEL = '" + ip.grpsubasemblydata[0].PK_ID_MODEL + "' and IS_ACTIVE = 1 order by MARRIAGE_DISPLAY_ORDER ASC";

            int rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in ip.grpsubasemblydata)
            {
                if (item.PK_ID == 0)
                {
                    op.returnMessage = "PK_ID is Equal To Zero, Primary Key ID = " + item.PK_ID.ToString();
                    op.returnValue = -1;
                    return -1;
                }

             
                var existingRecord = tmpSubAssembly.FirstOrDefault(x => x.PK_ID == item.PK_ID);
                if (existingRecord != null)
                {
                    existingRecord.MARRIAGE_DISPLAY_ORDER = item.MARRIAGE_DISPLAY_ORDER;
                }
            }
            rc = dbc.Save(ref errorMessage, ref tmpSubAssembly);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.returnMessage = "Marriage display order updated successfully.";
            op.returnValue = 1;
            return rc;

        }
    }
}