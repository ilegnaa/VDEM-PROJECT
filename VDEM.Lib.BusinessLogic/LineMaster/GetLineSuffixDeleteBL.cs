using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LineMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.LineMaster
{
    public class GetLineSuffixDeleteBL : BusinessLogicBC
    {
        public GetLineSuffixDeleteBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch delete of specific model color.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetLineSuffixDelete(ref GetLineSuffixDeleteIP ip, ref GetLineSuffixDeleteOP op)
        {
            DataSet tmpData = new DataSet();
            List<string> QuerLists = new List<string>();

            string pkIds = string.Join(",", ip.pkId);

            QuerLists.Add($@"
                SELECT COUNT(*) as tmpSubSuffix
                FROM TB_M_SUB_ASSEMBLY_SFX_MAP
                WHERE PK_ID_SUB_ASSEMBLY IN (
                    SELECT PK_ID
                    FROM TB_M_SUB_ASSEMBLY_PART_MASTER
                    WHERE PK_ID_LINE = {ip.pkIdLine}
                )
                AND PK_ID_SUFFIX IN ({pkIds})
                AND IS_ACTIVE = 1;
            ");


            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);

            if (tmpData.Tables.Count > 0)
            {
                bool isReturn = false;
                if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSubSuffix"]) > 0)
                {
                    isReturn = true;
                    if (op.returnMessage != null)
                    {
                        op.returnMessage = op.returnMessage + ",Sub Assembly Part Mapped";
                    }
                    else
                    {
                        op.returnMessage = "This suffix is referenced to sub-assembly parts";
                    }
                }

                if (isReturn == true)
                {
                    op.returnValue = -2;
                    return -2;
                }
            }

            //TB_M_SUFFIX_MASTER tmp = new TB_M_SUFFIX_MASTER();
            //string con = "where PK_ID IN (" + pkIds + ")";
            //log.Info("whereCondition :  " + con);
            //rc = dbc.Select(ref errorMessage, con, ref tmp);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            var deletedRecords = new List<object>();
            foreach (var pkId in ip.pkId)
            {
                var deletedRecord = new
                {
                    PK_ID = pkId,
                    IS_ACTIVE = false,
                    UPDATE_DATE = DateTime.Now,
                };
                deletedRecords.Add(deletedRecord);
            }

            op.deletedRecords = deletedRecords;
            op.returnValue = 1;
            return rc;
        }
    }
}