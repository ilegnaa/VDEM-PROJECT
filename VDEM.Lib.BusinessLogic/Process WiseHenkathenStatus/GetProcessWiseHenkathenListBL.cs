using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ProcessWiseHenkathenStatus;

namespace VDEM.Lib.BusinessLogic.Process_WiseHenkathenStatus
{
    public class GetProcessWiseHenkathenListBL : BusinessLogicBC
    {

        public GetProcessWiseHenkathenListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetProcessWiseHenkathenList(ref GetProcessWiseHenkathenListIP ip, ref GetProcessWiseHenkathenListOP op)
        {

           whereCondition += " WHERE SM.IS_ACTIVE = 1 AND PM.IS_ACTIVE = 1 AND SM.PK_ID_PLANT = " + ip.plantPkId + " AND PM.PK_ID_DIVISION = " + ip.divisionPkId ;

            if (ip.shiftPkId != "ALL")
            {
                whereCondition += " AND SM.PK_ID = " + ip.shiftPkId;
            }
            if (ip.linePkId != "ALL")
            {
                whereCondition += " AND PM.PK_ID_LINE = " + ip.linePkId;
            }
            if (ip.groupPkId != "ALL")
            {
                whereCondition += " AND PGM.PK_ID_GROUP = " + ip.groupPkId;
            }
            if (ip.processPkId != "ALL")
            {
                whereCondition += " AND PM.PK_ID = " + ip.processPkId;
            }
            whereCondition += " ORDER BY LM.DISPLAY_SEQUENCE, SM.SHIFT_NAME,GM.GROUP_NAME, PM.PROCESS_CODE,hd.PK_ID";

            string createdDate = DateTime.ParseExact(ip.createdDate,
                               "dd-MM-yyyy", CultureInfo.InvariantCulture)
                               .ToString("yyyy-MM-dd");

            string SqlQuery = @"
                SELECT 
                    PM.PK_ID_PLANT,
                    PM.PK_ID_DIVISION,
                    PM.PK_ID_LINE,
                    PGM.PK_ID_GROUP,
                    SM.PK_ID AS PK_ID_SHIFT,
                    PM.PK_ID AS PK_ID_PROCESS,
                    CASE 
	                WHEN ISNULL(HD.HENKATEN_REG_NO,'') <>'' THEN HD.HENKATEN_REG_NO 
	                ELSE CASE 
			                WHEN HD.IS_HENKATEN_DECLARED=0 THEN 'No Change' 
			                ELSE 'Not Declared' END
	                END AS HENKATEN_REG_NO,
                    HD.HENKATEN_DESCRIPTION,
                    HD.CREATED_BY,
                    HD.CREATED_DATE,
                    HD.HENKATEN_ACTION,
                    CASE 
	                    WHEN HD.IS_CLOSED = 1 OR HD.IS_HENKATEN_DECLARED = 0 THEN 'COMPLETED' 
	                    WHEN HD.IS_HENKATEN_DECLARED <>0 AND HD.IS_CLOSED = 0 THEN 'IN PROGRESS' 
	                    ELSE ''
	                END AS IS_CLOSED
                    FROM 
                        TB_M_PROCESS_MASTER PM
                    CROSS JOIN 
                        TB_M_SHIFT_MASTER SM
                    LEFT JOIN 
                        TB_M_PROCESS_GROUP_MAP PGM
                        ON PM.PK_ID = PGM.PK_ID_PROCESS 
	                    AND PGM.IS_ACTIVE = 1
                    LEFT JOIN TB_M_GROUP_MASTER GM on gm.PK_ID=pgm.PK_ID_GROUP
                    LEFT JOIN 
                        TB_R_HENKATEN_DETAILS HD
                        ON PM.PK_ID = HD.PK_ID_PROCESS 
	                    AND SM.PK_ID = HD.PK_ID_SHIFT 
	                    AND CAST(HD.CREATED_DATE AS DATE) = CAST('" + createdDate + "' AS DATE)"
	                    +" AND SM.PK_ID = HD.PK_ID_SHIFT  " +
                        " LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE " + whereCondition + ";";

            // Execute the query
            DataTable tmpHenkaten = new DataTable();
            int rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpHenkaten);

            // Handle errors
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            // Populate the result
            if (tmpHenkaten.Rows.Count > 0)
            {
                foreach (DataRow row in tmpHenkaten.Rows)
                {
                    PROCESS_WISE_HENKATEN tmpkt = new PROCESS_WISE_HENKATEN
                    {
                        PK_ID_PLANT = row["PK_ID_PLANT"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_PLANT"]) : 0,
                        PK_ID_DIVISION = row["PK_ID_DIVISION"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_DIVISION"]) : 0,
                        PK_ID_LINE = row["PK_ID_LINE"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_LINE"]) : 0,
                        PK_ID_GROUP = row["PK_ID_GROUP"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_GROUP"]) : 0,
                        PK_ID_SHIFT = row["PK_ID_SHIFT"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_SHIFT"]) : 0,
                        PK_ID_PROCESS = row["PK_ID_PROCESS"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_PROCESS"]) : 0,
                        HENKATEN_REG_NO = row["HENKATEN_REG_NO"] != DBNull.Value ? row["HENKATEN_REG_NO"].ToString() : string.Empty,
                        HENKATEN_DESCRIPTION = row["HENKATEN_DESCRIPTION"] != DBNull.Value ? row["HENKATEN_DESCRIPTION"].ToString() : string.Empty,
                        CREATED_BY = row["CREATED_BY"] != DBNull.Value ? row["CREATED_BY"].ToString() : string.Empty,
                        CREATED_DATE = row["CREATED_DATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATED_DATE"]) : null,
                        HENKATEN_ACTION = row["HENKATEN_ACTION"] != DBNull.Value ? row["HENKATEN_ACTION"].ToString() : string.Empty,
                        IS_CLOSED = row["IS_CLOSED"] != DBNull.Value ? row["IS_CLOSED"].ToString() : string.Empty,

                    };

                    op.processWiseHenkaten.Add(tmpkt);
                }
            }

            return rc;
        }

    }
    }

