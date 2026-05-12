using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkathenList;
using System.Data;

namespace VDEM.Lib.BusinessLogic.HenkatenList
{
    public  class GetHenkathenListBL : BusinessLogicBC
    {
        public GetHenkathenListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetHenkathenList(ref GetHenkathenListIP ip,ref GetHenkathenListOP op)
        {
            DataTable tmpDtHenkathenList = new DataTable();
            HenkathenList oHenkathenList = null;
            string SqlQuery = string.Empty;
            decimal pkId = 0;
            decimal pkIdProcess = 0;
            try
            {
                SqlQuery = @"DECLARE    @PK_ID_LINE INT, 
                                        @PK_ID_PROCESS INT, 
                                        @PK_ID_GROUP INT;

                                SET @PK_ID_GROUP = {0};
                                SET @PK_ID_LINE = {1};
                                SET @PK_ID_PROCESS = {2};

                                IF @PK_ID_LINE > 0
                                BEGIN
                                    SELECT 
                                        H.PK_ID,
                                        H.HENKATEN_DESCRIPTION,
                                        H.HENKATEN_REG_NO,
                                        H.PK_ID_PROCESS,
                                        P.PROCESS_NAME
                                    FROM 
                                        TB_R_HENKATEN_DETAILS H
                                    JOIN 
                                        TB_M_PROCESS_MASTER P
                                    ON 
                                        H.PK_ID_PROCESS = P.PK_ID
                                    WHERE 
                                        H.PK_ID_LINE = @PK_ID_LINE AND H.IS_CLOSED = 0 AND H.IS_HENKATEN_DECLARED = 1 order by H.PK_ID desc;
		                                end;

                                    IF @PK_ID_PROCESS > 0 
                                    BEGIN
                                        SELECT 
                                            H.PK_ID,
                                            H.HENKATEN_DESCRIPTION,
                                            H.HENKATEN_REG_NO,
                                            H.PK_ID_PROCESS,
                                            P.PROCESS_NAME
                                        FROM 
                                            TB_R_HENKATEN_DETAILS H
                                        JOIN 
                                            TB_M_PROCESS_MASTER P
                                        ON 
                                            H.PK_ID_PROCESS = P.PK_ID
                                        WHERE 
                                             H.PK_ID_PROCESS = @PK_ID_PROCESS AND H.IS_CLOSED = 0 AND H.IS_HENKATEN_DECLARED = 1 order by H.PK_ID desc;
                                    END;

                                    IF @PK_ID_GROUP > 0
                                    BEGIN
                                        SELECT 
                                            H.PK_ID,
                                            H.HENKATEN_DESCRIPTION,
                                            H.HENKATEN_REG_NO,
                                            H.PK_ID_PROCESS,
                                            P.PROCESS_NAME
                                        FROM 
                                            TB_R_HENKATEN_DETAILS H
                                        JOIN 
                                            TB_M_PROCESS_MASTER P
                                        ON 
                                            H.PK_ID_PROCESS = P.PK_ID
                                        WHERE 
                                                H.PK_ID_LINE IN (
                                                    SELECT DISTINCT PK_ID_LINE 
                                                    FROM TB_M_PROCESS_GROUP_MAP 
                                                    WHERE PK_ID_GROUP = @PK_ID_GROUP
                                                ) AND H.IS_CLOSED = 0 AND H.IS_HENKATEN_DECLARED = 1 order by H.PK_ID desc;
                                    END;";
                List<string> sParams = new List<string>();
                sParams.Add(ip.pkIdGroup.ToString());
                sParams.Add(ip.pkIdLine.ToString());
                sParams.Add(ip.pkIdProcess.ToString());
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDtHenkathenList);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpDtHenkathenList.Rows != null && tmpDtHenkathenList.Rows.Count > 0)
                {
                    op.HenkathenList = new List<HenkathenList>();
                    foreach (DataRow dr in tmpDtHenkathenList.Rows)
                    {
                        oHenkathenList = new HenkathenList();
                        decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                        decimal.TryParse(dr["PK_ID_PROCESS"].ToString(), out pkIdProcess);
                        oHenkathenList.pkIdHenkathen = pkId;
                        oHenkathenList.pkIdProcess = pkIdProcess;
                        oHenkathenList.processName = dr["PROCESS_NAME"].ToString();
                        oHenkathenList.henkatenRegNo = dr["HENKATEN_REG_NO"].ToString();
                        oHenkathenList.henkatenDescription = dr["HENKATEN_DESCRIPTION"].ToString();
                        op.HenkathenList.Add(oHenkathenList);
                    }
                }
            }
            catch (Exception ex)
            {
            }
                return rc;
        }
    }
}
