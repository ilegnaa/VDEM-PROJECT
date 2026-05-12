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
    
    public class GetProcessListBL : BusinessLogicBC
    {
        public GetProcessListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>

        public int GetProcessList(ref GetProcessListIP ip, ref GetProcessListOP op)
        {
            try
            {
                String SqlQueryTemplate = String.Empty;
                String SqlQuery = String.Empty;
                DataTable tmpdtTable = new DataTable();
                DataTable dt = new DataTable();
                List<String> sParamValues = null;
                List<String> QuerLists = new List<String>();
                HenkatenProcessDetails henkatenProcessDetails = new HenkatenProcessDetails();
                List<HenkatenProcessDetails> henkatenProcessList = new List<HenkatenProcessDetails>();
                SqlQueryTemplate = @"   DECLARE @InputLineID NUMERIC(18, 0) = NULL,
                                        @InputGroupID NUMERIC(18, 0) = NULL, 
                                        @InputProcessID NUMERIC(18, 0) = NULL,
                                        @InputFunctionalAccess VARCHAR(max) = NULL; 

                                        SET @InputLineID = {0};
                                        SET @InputGroupID = {1};
                                        SET @InputProcessID = {2};
                                        SET @InputFunctionalAccess = '{3}'; 


                                        DECLARE @FromDate DATETIME, @ToDate DATETIME;
                                        EXEC dbo.GET_CURRENT_SHIFT_TIMING @FromDate OUTPUT, @ToDate OUTPUT;


                                        WITH ProcessList AS (
                                            SELECT DISTINCT
                                                PM.PK_ID AS ProcessID,
                                                PM.PROCESS_NAME,
                                                PM.PROCESS_CATEGORY
                                            FROM TB_M_PROCESS_MASTER PM
                                            WHERE  PM.IS_ACTIVE = 1
                                            AND
                                                (
                                                    (@InputLineID IS NOT NULL AND PM.PK_ID_LINE = @InputLineID)
                                                    OR (@InputGroupID IS NOT NULL AND PM.PK_ID IN (
                                                        SELECT PGM.PK_ID_PROCESS 
                                                        FROM TB_M_PROCESS_GROUP_MAP PGM 
                                                        WHERE PGM.PK_ID_GROUP = @InputGroupID
                                                    ))
                                                    OR (@InputProcessID IS NOT NULL AND PM.PK_ID = @InputProcessID)
                                                )
                                                AND (
                                                    (@InputFunctionalAccess = 'Inline Repair+Henkaten' AND PM.PROCESS_CATEGORY = 'Manufacturing Process')
                                                    OR (@InputFunctionalAccess = 'Quality Gate+Pending Inspection+Inline Repair+Henkaten' AND PM.PROCESS_CATEGORY = 'Inspection Process')
                                                    OR (@InputFunctionalAccess = 'Quality Inspection+Pending Inspection+Henkaten' AND PM.PROCESS_CATEGORY = 'Inspection Process')
                                                    OR (@InputFunctionalAccess = 'Henkaten Management') 
                                                )
                                        ),

                                        HenkatenStatus AS (
                                            SELECT  
                                                PL.ProcessID,
                                                PL.PROCESS_NAME,
                                                HA.IS_HENKATEN_DECLARED,
                                                CASE 
                                                    WHEN HA.PK_ID IS NULL THEN 'Henkaten Not Declared'
                                                    WHEN HA.IS_HENKATEN_DECLARED = 1 THEN 'Henkaten Declared'
                                                    ELSE 'Declared No Change'
                                                END AS Henkaten_Status,
                                                HA.CREATED_DATE,
                                                ROW_NUMBER() OVER (PARTITION BY PL.ProcessID ORDER BY HA.CREATED_DATE DESC) AS RowNum
                                            FROM ProcessList PL
                                            LEFT JOIN TB_R_HENKATEN_DETAILS HA 
                                                ON PL.ProcessID = HA.PK_ID_PROCESS
                                                AND (HA.CREATED_DATE BETWEEN @FromDate AND @ToDate)
                                        )

                                        SELECT 
                                            HS.ProcessID,
                                            HS.PROCESS_NAME,
                                            HS.Henkaten_Status
                                        FROM HenkatenStatus HS
                                        WHERE HS.RowNum = 1;";
                        SqlQuery = @"DECLARE @InputLineID NUMERIC(18, 0) = NULL,
                                @InputGroupID NUMERIC(18, 0) = NULL, 
                                @InputProcessID NUMERIC(18, 0) = NULL; 

                        SET @InputLineID = {0};
                        SET @InputGroupID = {1};
                        SET @InputProcessID = {2};

                        WITH ProcessList AS (
                            SELECT DISTINCT
                                PM.PK_ID AS ProcessID,
                                PM.PROCESS_NAME
                            FROM TB_M_PROCESS_MASTER PM
                            WHERE 
                                PM.IS_ACTIVE = 1
                                AND (
                                    (@InputLineID IS NOT NULL AND PM.PK_ID_LINE = @InputLineID) -- For LineID
                                    OR (@InputGroupID IS NOT NULL AND PM.PK_ID IN (
                                        SELECT PGM.PK_ID_PROCESS 
                                        FROM TB_M_PROCESS_GROUP_MAP PGM 
                                        WHERE PGM.PK_ID_GROUP = @InputGroupID
                                    )) 
                                    OR (@InputProcessID IS NOT NULL AND PM.PK_ID = @InputProcessID)
                                )
                        )
                        SELECT 
                            PL.ProcessID,
                            PL.PROCESS_NAME,
                            HA.PK_ID AS PK_ID_PREV_HENKATEN,
                            HA.HENKATEN_REG_NO AS Open_Henkaten_Reg_No,
                            HA.HENKATEN_DESCRIPTION AS Open_Henkaten_Description
                        FROM ProcessList PL
                        INNER JOIN TB_R_HENKATEN_DETAILS HA 
                            ON PL.ProcessID = HA.PK_ID_PROCESS
                        WHERE 
                            HA.IS_CLOSED = 0 
                            AND HA.IS_HENKATEN_DECLARED = 1
                        ORDER BY HA.CREATED_DATE DESC;
                ";
                log.Info("Start : GetProcessList Input UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                sParamValues = new List<string>();
                sParamValues.Add(ip.lineID.ToString());
                sParamValues.Add(ip.groupID.ToString());
                sParamValues.Add(ip.processID.ToString());
                sParamValues.Add(ip.Functional_Access);
                tmpdtTable = new DataTable();
                SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                dt = new DataTable();
                SqlQuery = string.Format(SqlQuery, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dt);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                {

                    foreach (DataRow row in tmpdtTable.Rows)
                    {
                        decimal processID = 0;

                        decimal.TryParse(row["ProcessID"].ToString(), out processID);

                        henkatenProcessDetails = new HenkatenProcessDetails();
                        henkatenProcessDetails.PK_ID_PROCESS = processID;
                        henkatenProcessDetails.Process_Name = row["PROCESS_NAME"].ToString();
                        henkatenProcessDetails.Henkaten_Status = row["Henkaten_Status"].ToString();
                        henkatenProcessList.Add(henkatenProcessDetails);



                    }
                    op.henkatenProcessDetails = henkatenProcessList;
                    op.isAPIResponseValid = true;
                }
                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                {
                    op.openHenkaten = new List<OpenHenkaten>();
                    foreach (DataRow row in dt.Rows)
                    {
                        OpenHenkaten openHenkaten = new OpenHenkaten();
                        decimal processID = 0;
                        decimal prevHenkatenID = 0;
                        decimal.TryParse(row["ProcessID"].ToString(), out processID);
                        decimal.TryParse(row["PK_ID_PREV_HENKATEN"].ToString(), out prevHenkatenID);

                        openHenkaten.PK_ID_PROCESS = processID;
                        openHenkaten.Process_Name = row["PROCESS_NAME"].ToString();
                        openHenkaten.Henkaten_Reg_No = row["Open_Henkaten_Reg_No"].ToString();
                        openHenkaten.Henkaten_Description = row["Open_Henkaten_Description"].ToString();
                        openHenkaten.PK_ID_PREV_HENKATEN = prevHenkatenID;
                        op.openHenkaten.Add(openHenkaten);



                    }
                  
                }


                return 1;

            }
            catch(Exception ex)
            {
                op.returnMessage = ex.Message;
                op.isAPIResponseValid = false;
                op.returnValue = -2;
                return -2;
            }
            

        }
    }
}
