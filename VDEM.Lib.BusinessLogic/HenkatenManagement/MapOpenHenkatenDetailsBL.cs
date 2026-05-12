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
    public class MapOpenHenkatenDetailsBL : BusinessLogicBC
    {
        public MapOpenHenkatenDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int MapPrevOpenHenkaten(ref MapOpenHenkatenDetailsIP ip, ref MapOpenHenkatenDetailsOP op)
        {
            string SqlInsertQueryTemplate = string.Empty;
            List<String> QuerLists = new List<String>();
            List<String> sParamValues = null;
            String SqlQuery = String.Empty;
            DataSet oDsResults = new DataSet();
            DataTable currentdtTable = new DataTable();
            List<CurentHenkatenDetails> CurrentshiftHenkatenDetails = new List<CurentHenkatenDetails>();

            try
            {
                if (ip.PK_ID_HENKATEN_PREV.Count != 0 || (ip.PK_ID_HENKATEN_REF_MAP != null && ip.PK_ID_HENKATEN_REF_MAP.Count > 0))
                {
                    if(ip.SOURCE == 2)
                    {
                        string prevkenaten = string.Join(",", ip.PK_ID_HENKATEN_PREV);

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
                                WHERE UM.USER_ID = '{0}' ";

                        List<string> sParams = new List<string>();
                        sParams.Add(ip.User_Id.ToString());
                        SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtShiftDetails);
                        if (oDtShiftDetails != null && oDtShiftDetails.Rows.Count > 0)
                        {
                            int shiftId = 0;
                            int.TryParse(oDtShiftDetails.Rows[0]["PK_ID_SHIFT"].ToString(), out shiftId);
                            ip.shiftID = shiftId;

                        }

                        List<TB_R_HENKATEN_DETAILS> tmphenkdetails = new List<TB_R_HENKATEN_DETAILS>();
                        whereCondition = @"WHERE PK_ID_PROCESS=" + ip.PK_ID_PROCESS + " AND PK_ID_HENKATEN_REF IN (" + prevkenaten + ") AND CONVERT(DATE,Created_Date)=CONVERT(DATE,Getdate()) AND PK_ID_SHIFT=" + ip.shiftID;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmphenkdetails);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                        if (tmphenkdetails.Count > 0)
                        {
                            op.returnValue = 10;
                            op.returnMessage = "Open Henkaten already Mapped to Current Shift Process";
                            return 10;
                        }


                    }

                    SqlInsertQueryTemplate = @"DECLARE @PK_ID_PLANT NUMERIC(18,0)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @PK_ID_SHIFT NUMERIC(18,0)
                                        DECLARE @IS_HENKATEN_DECLARED BIT
                                        DECLARE @CODE VARCHAR(100)
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @CREATED_BY VARCHAR(100)
                                        DECLARE @SOURCE NUMERIC(18,0)
                                        DECLARE @PK_ID_HENKATEN_REF NUMERIC(18,0)
                                        
                                        SET @PK_ID_PLANT = {0}
                                        SET @PK_ID_LINE = {1}
                                        SET @PK_ID_PROCESS = {2}
                                        SET @PK_ID_SHIFT = {3}
                                        SET @IS_HENKATEN_DECLARED = {4}
                                        SET @PK_ID_DIVISION = '{5}'
                                        SET @CREATED_BY = '{6}'
                                        SET @SOURCE = {7}
                                        SET @PK_ID_HENKATEN_REF={8}
                                       

                                        INSERT INTO TB_R_HENKATEN_DETAILS(
                                        PK_ID_PLANT, PK_ID_LINE, PK_ID_PROCESS, PK_ID_SHIFT, IS_HENKATEN_DECLARED,
                                        CREATED_BY,CREATED_DATE, PK_ID_DIVISION, SOURCE_TYPE,PK_ID_HENKATEN_REF)
                                        VALUES(@PK_ID_PLANT,@PK_ID_LINE,@PK_ID_PROCESS,@PK_ID_SHIFT,@IS_HENKATEN_DECLARED,
                                        @CREATED_BY,GETDATE(), @PK_ID_DIVISION, @SOURCE,@PK_ID_HENKATEN_REF)
                                        ";
                if(ip.SOURCE == 2)
                {

                    foreach (var Henkaten in ip.PK_ID_HENKATEN_PREV)
                    {
                        sParamValues = new List<string>();
                        sParamValues.Add(ip.PK_ID_PLANT.ToString());
                        sParamValues.Add(ip.PK_ID_LINE.ToString());
                        sParamValues.Add(ip.PK_ID_PROCESS.ToString());
                        sParamValues.Add(ip.shiftID.ToString());
                        sParamValues.Add("0");
                        sParamValues.Add(ip.divisionId.ToString());
                        sParamValues.Add(ip.userId.ToString());
                        sParamValues.Add(ip.SOURCE.ToString());
                        sParamValues.Add(Henkaten.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                        QuerLists.Add(SqlQuery);

                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(ip.User_Id))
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
                                WHERE UM.USER_ID = '{0}' ";

                        List<string> sParams = new List<string>();
                        sParams.Add(ip.User_Id.ToString());
                        SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtShiftDetails);
                        if (oDtShiftDetails != null && oDtShiftDetails.Rows.Count > 0)
                        {
                            int shiftId = 0;
                            int.TryParse(oDtShiftDetails.Rows[0]["PK_ID_SHIFT"].ToString(), out shiftId);
                            ip.shiftID = shiftId;

                        }
                    }
                    foreach (var processId in ip.PK_ID_PROCESS_LIST) 
                    {
                        if (ip.PK_ID_HENKATEN_REF_MAP.TryGetValue(processId, out var henkatenRefs) && henkatenRefs != null && henkatenRefs.Any())
                        {
                           
                            foreach (var henkatenRef in henkatenRefs)
                            {
                                sParamValues = new List<string>();
                                sParamValues.Add(ip.PK_ID_PLANT.ToString());
                                sParamValues.Add(ip.PK_ID_LINE.ToString());
                                sParamValues.Add(processId.ToString());
                                sParamValues.Add(ip.shiftID.ToString());
                                sParamValues.Add("0");
                                sParamValues.Add(ip.divisionId.ToString());
                                sParamValues.Add(ip.User_Id.ToString());
                                sParamValues.Add(ip.SOURCE.ToString());
                                sParamValues.Add(henkatenRef.ToString());
                                
                                SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                                QuerLists.Add(SqlQuery);
                            }
                        }
                        else
                        {
                            sParamValues = new List<string>();
                            sParamValues.Add(ip.PK_ID_PLANT.ToString());
                            sParamValues.Add(ip.PK_ID_LINE.ToString());
                            sParamValues.Add(processId.ToString());
                            sParamValues.Add(ip.shiftID.ToString());
                            sParamValues.Add("0");
                            sParamValues.Add(ip.divisionId.ToString());
                            sParamValues.Add(ip.User_Id.ToString());
                            sParamValues.Add(ip.SOURCE.ToString());
                            sParamValues.Add("NULL");

                            SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                            QuerLists.Add(SqlQuery);
                        }
                    }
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
                }


                string QuerLists1 = @" SELECT PK_ID_PROCESS, HENKATEN_REG_NO, IS_HENKATEN_DECLARED, IS_CLOSED,PK_ID_DIVISION FROM TB_R_HENKATEN_DETAILS 
                                          WHERE PK_ID_SHIFT='" + ip.shiftID.ToString() + "'  AND CONVERT(DATE, Created_Date) = CONVERT(DATE, GETDATE()) ";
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
                    CurentHenkatenDetails details = new CurentHenkatenDetails();
                    foreach (DataRow dr in currentdtTable.Rows)
                    {
                        details.PK_ID_PROCESS = Convert.ToDecimal(dr["PK_ID_PROCESS"]);
                        details.HENKATEN_REG_NO = dr["HENKATEN_REG_NO"].ToString();
                        details.IS_HENKATHEN_DECLARED = (bool)dr["IS_HENKATEN_DECLARED"];
                        details.IS_CLOSED = (bool)dr["IS_CLOSED"];
                        details.PK_ID_DIVISION = Convert.ToDecimal(dr["PK_ID_DIVISION"]);
                        CurrentshiftHenkatenDetails.Add(details);
                    }
                }
                op.CurrentshiftHenkatenDetails = CurrentshiftHenkatenDetails;

                return rc;


            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = -2;
                return -2;
            }
        }
    }
}
