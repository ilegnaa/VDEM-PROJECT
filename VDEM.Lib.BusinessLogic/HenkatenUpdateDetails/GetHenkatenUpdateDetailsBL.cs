using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenDetails;
using VDEM.Lib.Interface.HenkatenUpdateDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenUpdateDetails
{
    public class GetHenkatenUpdateDetailsBL : BusinessLogicBC
    {
        public GetHenkatenUpdateDetailsBL(ref DBConnection dbco) 
        {
            dbc = dbco;
        }
        public int GetHenkatenUpdateDetails(ref GetUpdateDetailsIP ip, ref GetUpdateDetailsOP op)
        {
            try
            {
                DataTable tmphenDetails = new DataTable();
                string SqlQuery = string.Empty;
                SqlQuery = @"   DECLARE @PK_ID INT;
                                SET @PK_ID = {0};

                                SELECT 
                                    pm.PROCESS_NAME AS process_Name,
                                    hd.HENKATHEN_NAME AS henkaten_Name,
                                    hc.HENKATHEN_CATEGORY_NAME AS henkaten_CategoryName,
                                    hd.PK_ID_HENKATEN_CATEGORY AS category_id,
                                    hc_cond.HENKATHEN_CONDITION_NAME AS henkaten_ConditionName,
                                    hd.PK_ID_HENKATEN_CONDITION AS condition_id,
                                    hd.HENKATEN_ACTION AS henkaten_Action,
                                    hd.HENKATEN_DESCRIPTION AS henkaten_Descritption,
                                    ha.ACTION_DESCRIPTION AS action_Descritption,
                                    hd.PK_ID_PROCESS
                                FROM 
                                    TB_R_HENKATEN_DETAILS hd
                                LEFT JOIN 
                                    TB_M_PROCESS_MASTER pm
                                    ON hd.PK_ID_PROCESS = pm.PK_ID
                                LEFT JOIN 
                                    TB_M_HENKATHEN_CATEGORY hc
                                    ON hd.PK_ID_HENKATEN_CATEGORY = hc.PK_ID
                                LEFT JOIN 
                                    TB_M_HENKATHEN_CONDITION hc_cond
                                    ON hd.PK_ID_HENKATEN_CONDITION = hc_cond.PK_ID
                                LEFT JOIN 
                                    TB_R_HENKATEN_ACTION ha
                                    ON hd.PK_ID = ha.PK_ID_HENKATEN
                                WHERE 
                                    hd.PK_ID = @PK_ID;
                            ";
                List<string> sParams = new List<string>();
                sParams.Add(ip.pk_Id_Henkaten.ToString());
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmphenDetails);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmphenDetails.Rows != null && tmphenDetails.Rows.Count > 0)
                {
                    int category_id = 0, condition_id = 0, process_id=0;
                    int.TryParse(tmphenDetails.Rows[0]["category_id"].ToString(), out category_id);
                    int.TryParse(tmphenDetails.Rows[0]["condition_id"].ToString(), out condition_id);
                    int.TryParse(tmphenDetails.Rows[0]["PK_ID_PROCESS"].ToString(), out process_id);
                    op.process_Name = tmphenDetails.Rows[0]["process_Name"].ToString();
                    op.henkaten_Name = tmphenDetails.Rows[0]["henkaten_Name"].ToString();
                    op.henkaten_CategoryName = tmphenDetails.Rows[0]["henkaten_CategoryName"].ToString();
                    op.category_id = category_id;
                    op.henkaten_ConditionName = tmphenDetails.Rows[0]["henkaten_ConditionName"].ToString(); ;
                    op.condition_id = condition_id ;
                    op.henkaten_Action = tmphenDetails.Rows[0]["henkaten_Action"].ToString();
                    op.henkaten_Descritption = tmphenDetails.Rows[0]["henkaten_Descritption"].ToString();
                    op.action_Descritption = tmphenDetails.Rows[0]["action_Descritption"].ToString();
                    op.processID = process_id;
                }
            }
            catch (Exception ex)
            {
                
            }
            return rc;
        }
    }
}
