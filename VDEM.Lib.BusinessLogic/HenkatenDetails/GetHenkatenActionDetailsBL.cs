using Azure;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Database.Enumerators;
using VDEM.Lib.Interface.HenkatenDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenDetails
{
    public class GetHenkatenActionDetailsBL : BusinessLogicBC
    {
        public GetHenkatenActionDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Retrieves Henkaten details based on the input parameter.
        /// </summary>
        /// <param name="ip">Input parameters for fetching Henkaten details.</param>
        /// <param name="op">Output object containing fetched data.</param>
        /// <returns>Execution status: 1 for success, negative values for errors.</returns>
        public int GetHenkatenActionDetails(ref GetHenkatenActionDetailsIP ip, ref GetHenkatenActionDetailsOP op)
        {
            string errorMessage = string.Empty;
            DataTable resultTable = new DataTable();
            string sqlQuery;
            // Log input parameters
            log.Info($"Start: GetHenkatenDetails Input PK_ID_HENKATEN: {ip.PK_ID_HENKATEN}");

            // Updated SQL query with parameterized inputs and join to fetch End VIN
           
                 sqlQuery = @"
                                SELECT 
                                    h.HENKATHEN_NAME,
                                    p.PROCESS_NAME,
                                    ha.ACTION_DESCRIPTION,
                                    ha.Created_By,
	                                um.USER_FIRST_NAME + ' ' + um.USER_LAST_NAME as USER_NAME,
                                    ha.Created_Date,
                                    sm.SHIFT_NAME,
                                    ha.IS_CLOSED
                                FROM 
                                    dbo.TB_R_HENKATEN_ACTION ha
                                JOIN 
                                    dbo.TB_R_HENKATEN_DETAILS h ON ha.PK_ID_HENKATEN = h.PK_ID
                                JOIN 
                                    dbo.TB_M_PROCESS_MASTER p ON ha.PK_ID_PROCESS = p.PK_ID
                                JOIN 
                                    dbo.TB_M_SHIFT_MASTER sm ON ha.PK_ID_SHIFT = sm.PK_ID
                                JOIN TB_M_USER_MASTER um ON um.USER_ID=ha.CREATED_BY
                                where ha.PK_ID_HENKATEN = @PK_ID_HENKATEN order by ha.PK_ID DESC;  
                                ";
           

            // Prepare parameters for the query
            sqlQuery = sqlQuery.Replace("@PK_ID_HENKATEN", ip.PK_ID_HENKATEN.ToString());

            // Execute the SQL query
            int rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref resultTable);

            // Check for errors
            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

            // Populate the output object with data from resultTable
            if (resultTable.Rows.Count > 0)
            {
                foreach (DataRow row in resultTable.Rows)
                {
                    op.HenkatenDetails.Add(new HenkatenDetail
                    {
                        ProcessName = row["PROCESS_NAME"].ToString(),
                        HenkatenName = row["HENKATHEN_NAME"].ToString(),
                        ActionDescription = row["ACTION_DESCRIPTION"].ToString(),
                        CreatedBy = row["CREATED_BY"].ToString(),
                        USER_NAME = row["USER_NAME"].ToString(),
                        CreatedDate = Convert.ToString(row["CREATED_DATE"]),
                        ShiftName = row["SHIFT_NAME"].ToString(),
                        IS_CLOSED = Convert.ToBoolean(row["IS_CLOSED"]) == true ? "YES" : ""
                    });
                }
                foreach (var detail in op.HenkatenDetails)
                {
                    string dateString = detail.CreatedDate; // Assuming CreatedDate is already a string from the database
                    string format = "dd-MM-yyyy HH:mm:ss"; // Format from the database
                    DateTime createdDate;

                    if (DateTime.TryParseExact(dateString, format, null, System.Globalization.DateTimeStyles.None, out createdDate))
                    {
                        // Format it as needed
                        detail.CreatedDate = createdDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                    }
                    else
                    {
                        // Handle parsing error
                        Console.WriteLine($"Invalid date format for CreatedDate: {dateString}");
                    }
                }
            }
            else
            {
                // Handle parsing error
                Console.WriteLine("Invalid date format.");
            }


            return rc;
        }
    }
}
