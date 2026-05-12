using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenManagement;

namespace VDEM.Lib.BusinessLogic.HenkatenManagement
{
    public class GetShiftWiseProcessdetailsBL:BusinessLogicBC
    {
        public GetShiftWiseProcessdetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        
        public int GetShiftWiseProcessdetails(ref ShiftWiseProcessDetailsIP ip, ref ShiftWiseProcessdetailsOP op)
        {
            try
            {
                String SqlQueryTemplate = String.Empty;
                String Sqlcurrentshiftquery = String.Empty;
                String SqlQuery = String.Empty;
                DataTable tmpdtTable = new DataTable();
                DataTable currentdtTable = new DataTable();
                List<String> QuerLists = new List<String>();
                List<ShiftHenkatenDetails> CurrentHenkatenDetails = new List<ShiftHenkatenDetails>();
                List<ShiftHenkatenDetails> OpenHenkatenList = new List<ShiftHenkatenDetails>();

                #region ShiftDetails
                if (!string.IsNullOrEmpty(ip.userId))
                {
                    DataTable oDtShiftDetails = new DataTable();
                    SqlQuery = @"DECLARE @PK_ID_SHIFT_TIMING INT
                            SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
                            Convert(Time, GetDate()) <= TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())

                            SELECT UM.USER_ID,SHIFT_DETAILS.PK_ID PK_ID_SHIFT,SHIFT_DETAILS.SHIFT_NAME FROM TB_M_USER_MASTER UM
                            JOIN TB_M_SHIFT_MASTER SM ON UM.PK_ID_SHIFT = SM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON UM.PK_ID_PLANT = PM.PK_ID
                            OUTER APPLY
                            (
	                            SELECT SM.PK_ID,SM.SHIFT_NAME FROM TB_M_CALENDER_MASTER CM
	                            JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = CM.PK_ID_SHIFT
	                            WHERE CM.PK_ID_PLANT = UM.PK_ID_PLANT AND GETDATE() >= FROM_DATE AND GETDATE() <= TO_DATE AND PK_ID_SHIFT_TIMING = @PK_ID_SHIFT_TIMING
                            ) SHIFT_DETAILS
                            WHERE UM.USER_ID = '{0}'";

                    List<string> sParams = new List<string>();
                    sParams.Add(ip.userId.ToString());
                    SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtShiftDetails);
                    if (oDtShiftDetails != null && oDtShiftDetails.Rows.Count > 0)
                    {
                        int shiftId = 0;
                        int.TryParse(oDtShiftDetails.Rows[0]["PK_ID_SHIFT"].ToString(), out shiftId);
                        ip.shiftID = Convert.ToString(shiftId);
                    }
                }
                #endregion

                //string QuerLists1 = @" SELECT PK_ID_PROCESS, HENKATEN_REG_NO, IS_HENKATEN_DECLARED, IS_CLOSED,PK_ID_DIVISION FROM TB_R_HENKATEN_DETAILS 
                //                          WHERE PK_ID_SHIFT='" + ip.shiftID.ToString() + "'  AND CONVERT(DATE, Created_Date) = CONVERT(DATE, GETDATE()) ";
                string QuerLists1 = @"
                                WITH LATESTDECLARATION AS 
                                    (
                                     SELECT *, RANK() OVER (PARTITION BY PK_ID_PROCESS ORDER BY CREATED_DATE DESC) AS LatestRank 
                                     FROM TB_R_HENKATEN_DETAILS
                                     WHERE PK_ID_SHIFT = {0} AND CONVERT(DATE, Created_Date) = CONVERT(DATE, GETDATE())
                                    )
                                SELECT HD.PK_ID_PROCESS, HD.HENKATEN_REG_NO, HD.IS_HENKATEN_DECLARED, HD.IS_CLOSED, HD.PK_ID_DIVISION 
                                FROM TB_R_HENKATEN_DETAILS HD
                                JOIN LATESTDECLARATION LD ON LD.PK_ID = HD.PK_ID
                                WHERE HD.PK_ID_SHIFT = {0} AND CONVERT(DATE, HD.Created_Date) = CONVERT(DATE, GETDATE()) AND LD.LatestRank = 1;
                ";
                List<string> sParams1 = new List<string>();
                sParams1.Add(ip.shiftID.ToString());
                QuerLists1 = string.Format(QuerLists1, sParams1.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, QuerLists1, ref currentdtTable);
                if (rc < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (currentdtTable.Rows.Count > 0)
                {
                    
                    foreach (DataRow dr in currentdtTable.Rows)
                    {
                        ShiftHenkatenDetails details = new ShiftHenkatenDetails();
                        details.PK_ID_PROCESS = Convert.ToDecimal(dr["PK_ID_PROCESS"]);
                        details.HENKATEN_REG_NO = dr["HENKATEN_REG_NO"].ToString();
                        details.IS_HENKATHEN_DECLARED = (bool)dr["IS_HENKATEN_DECLARED"];
                        details.IS_CLOSED = (bool)dr["IS_CLOSED"];
                        details.PK_ID_DIVISION = Convert.ToDecimal(dr["PK_ID_DIVISION"]);
                        CurrentHenkatenDetails.Add(details);
                    }
                }
                op.CurrentShiftHenkatenDetails = CurrentHenkatenDetails;

                string QueryList2 = @"
                    WITH CTE AS
                            (
                            SELECT PK_ID,SHIFT_NAME,
                                CAST(CONVERT(DATE, GETDATE()) AS DATETIME) + CAST(FROM_TIME AS DATETIME) AS FROM_TIME,
                                CAST(CONVERT(DATE, GETDATE()) AS DATETIME) + CAST(TO_TIME AS DATETIME) AS TO_TIME,
                                IS_ACTIVE
                            FROM TB_M_SHIFT_TIMING_MASTER
                            WHERE CONVERT(TIME, GETDATE()) BETWEEN FROM_TIME AND TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())

                            )
                            SELECT H.PK_ID, H.PK_ID_PROCESS, H.HENKATEN_REG_NO, H.IS_HENKATEN_DECLARED, H.IS_CLOSED,H.PK_ID_DIVISION,H.HENKATEN_DESCRIPTION FROM TB_R_HENKATEN_DETAILS AS H
                            WHERE H.IS_HENKATEN_DECLARED = 1 AND H.START_PK_ID_SUB_ASSY IS NULL AND H.IS_CLOSED=0 
                                AND  EXISTS ( SELECT 1 FROM CTE
                                    WHERE H.Created_Date NOT BETWEEN CTE.FROM_TIME AND CTE.TO_TIME
                                );

                ";
                rc = dbc.ExecuteSql(ref errorMessage, QueryList2, ref tmpdtTable);
                if (rc < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (tmpdtTable.Rows.Count > 0)
                {
                    foreach (DataRow dr in tmpdtTable.Rows)
                    {
                        ShiftHenkatenDetails details = new ShiftHenkatenDetails();
                        details.PK_ID = Convert.ToDecimal(dr["PK_ID"]);
                        details.PK_ID_PROCESS = Convert.ToDecimal(dr["PK_ID_PROCESS"]);
                        details.HENKATEN_REG_NO = dr["HENKATEN_REG_NO"].ToString();
                        details.IS_HENKATHEN_DECLARED = (bool)dr["IS_HENKATEN_DECLARED"];
                        details.IS_CLOSED = (bool)dr["IS_CLOSED"];
                        details.PK_ID_DIVISION = Convert.ToDecimal(dr["PK_ID_DIVISION"]);
                        details.HENKATEN_DESCRIPTION = dr["HENKATEN_DESCRIPTION"].ToString();
                        OpenHenkatenList.Add(details);
                    }
                }
                op.OpenHenkatenList = OpenHenkatenList;

            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = -2;
                return -2;
            }
                return rc;
        }

       

    }
}
