using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkatenManagement;
using VDEM.Lib.Database;
using System.Data;


namespace VDEM.Lib.BusinessLogic.HenkatenManagement
{

    public class DeclareNoChangeBL : BusinessLogicBC
    {
        public DeclareNoChangeBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
    
        public int UpdateHenkatenAsNoChange(ref DeclareNoHenkatenIP ip, ref DeclareNoHenkatenOP op)
        {
            try
            {
                String SqlQueryTemplate = String.Empty;
                String Sqlcurrentshiftquery = String.Empty;
                String SqlQuery = String.Empty;
                DataTable tmpdtTable = new DataTable();
                DataTable currentdtTable = new DataTable();
                List<String> QuerLists = new List<String>();
                DataSet oDsResults = new DataSet();
                List<String> sParamValues = null;
                TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
                HenkatenProcessDetails henkatenProcessDetails = new HenkatenProcessDetails();
                List<HenkatenProcessDetails> henkatenProcessList = new List<HenkatenProcessDetails>();
                List<CurentHenkatenDetails> CurentHenkatenDetails = new List<CurentHenkatenDetails>();
                TB_M_SHIFT_MASTER tmpShiftDetails = new TB_M_SHIFT_MASTER();
                
               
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
                        ip.shiftID = shiftId;
                    }

                    whereCondition = "  WHERE PK_ID = " + ip.shiftID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShiftDetails);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                
                SqlQueryTemplate = @"DECLARE @PK_ID_PLANT NUMERIC(18,0)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @PK_ID_SHIFT NUMERIC(18,0)
                                        DECLARE @IS_HENKATEN_DECLARED BIT
                                        DECLARE @CODE VARCHAR(100)
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @CREATED_BY VARCHAR(100)
                                        DECLARE @SOURCE NUMERIC(18,0)
                                        
                                        

                                        SET @PK_ID_PLANT = {0}
                                        SET @PK_ID_LINE = {1}
                                        SET @PK_ID_PROCESS = {2}
                                        SET @PK_ID_SHIFT = {3}
                                        SET @IS_HENKATEN_DECLARED = {4}
                                        SET @PK_ID_DIVISION = '{5}'
                                        SET @CREATED_BY = '{6}'
                                        SET @SOURCE = {7}

                                       

                                        INSERT INTO TB_R_HENKATEN_DETAILS(
                                        PK_ID_PLANT, PK_ID_LINE, PK_ID_PROCESS, PK_ID_SHIFT, IS_HENKATEN_DECLARED,
                                        CREATED_BY,CREATED_DATE, PK_ID_DIVISION, SOURCE_TYPE)
                                        VALUES(@PK_ID_PLANT,@PK_ID_LINE,@PK_ID_PROCESS,@PK_ID_SHIFT,@IS_HENKATEN_DECLARED,
                                        @CREATED_BY,GETDATE(), @PK_ID_DIVISION, @SOURCE)

                                        SELECT @@IDENTITY PK_ID";
                var processid = ip.PK_ID_PROCESS[0];
                whereCondition = " WHERE PK_ID = " + processid + " AND IS_ACTIVE = 1";
                tbmProcessDtls = new TB_M_PROCESS_MASTER();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
                if (rc < 0)
                {
                    return rc;
                }
                foreach (var process in ip.PK_ID_PROCESS)
                {
                    sParamValues = new List<string>();
                    sParamValues.Add(tbmProcessDtls.PK_ID_PLANT.ToString());
                    sParamValues.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                    sParamValues.Add(process.ToString());
                    sParamValues.Add(ip.shiftID.ToString());
                    sParamValues.Add("0");
                    sParamValues.Add(tbmProcessDtls.PK_ID_DIVISION.ToString());
                    sParamValues.Add(ip.userId.ToString());
                    sParamValues.Add(ip.SOURCE.ToString());
                    SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());
                    QuerLists.Add(SqlQuery);

                }
                if (QuerLists.Count > 0)
                {
                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
                }
                if (rc < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                // current shift henkathen details


                //string QuerLists1 = @" SELECT PK_ID_PROCESS, HENKATEN_REG_NO, IS_HENKATEN_DECLARED, IS_CLOSED,PK_ID_DIVISION FROM TB_R_HENKATEN_DETAILS 
                //                          WHERE PK_ID_SHIFT='" + ip.shiftID.ToString() + "'  AND CONVERT(DATE, Created_Date) = CONVERT(DATE, GETDATE())" ;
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
                if (rc<0)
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
                        CurentHenkatenDetails details = new CurentHenkatenDetails();
                        details.PK_ID_PROCESS = Convert.ToDecimal(dr["PK_ID_PROCESS"]);
                        details.HENKATEN_REG_NO = dr["HENKATEN_REG_NO"].ToString();
                        details.IS_HENKATHEN_DECLARED = (bool)dr["IS_HENKATEN_DECLARED"];
                        details.IS_CLOSED = (bool)dr["IS_CLOSED"];
                        details.PK_ID_DIVISION = Convert.ToDecimal(dr["PK_ID_DIVISION"]);
                        CurentHenkatenDetails.Add(details);
                    }
                }
                op.CurentHenkatenDetails = CurentHenkatenDetails;

                return rc;



            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
               
                op.returnValue = -2;
                return -2;
            }


        }

       
    }
}
