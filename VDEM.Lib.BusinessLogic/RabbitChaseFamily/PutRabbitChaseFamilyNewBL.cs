using System;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Data;

using VDEM.Lib.Interface.RabbitChaseFamilyMaster;

namespace VDEM.Lib.BusinessLogic.RabbitChaseFamily
{
    public class PutRabbitChaseFamilyNewBL : BusinessLogicBC
    {
        private object lockObject = new object();

        public PutRabbitChaseFamilyNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch RabbitChase Family data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing RabbitChase Family data</returns>
        public int PutRabbitChaseFamilyNew(ref PutRabbitChaseFamilyNewIP ip, ref PutRabbitChaseFamilyNewOP op)
        {
            lock (lockObject)
            {
                foreach (var item in ip.rabbitChaseFamily)
                {
                    item.CREATED_DATE = DateTime.Now;
                    item.IS_ACTIVE = true;
                }

                List<String> queries = new List<String>();

                using (SqlConnection connection = new SqlConnection(ip.databaseCon))
                {
                    connection.Open();

                    SqlTransaction transaction = connection.BeginTransaction();
                    SqlCommand insertCommand = new SqlCommand();

                    try
                    {
                        List<decimal> freshIds = new List<decimal>();
                        foreach (var item in ip.rabbitChaseFamily)
                        {
                            SqlCommand selectCommand = new SqlCommand("SELECT TOP 1 FAMILY_NAME FROM TB_M_RABBITCHASE_FAMILY ORDER BY " +
                                                        "FAMILY_NAME DESC", connection, transaction);
                            string currentCounterValueString = (string)(selectCommand.ExecuteScalar() ?? "RCF000");

                            int currentCounterValue;
                            Match match = Regex.Match(currentCounterValueString, @"\d+");
                            if (match.Success)
                            {
                                currentCounterValue = int.Parse(match.Value);
                            }
                            else
                            {
                                currentCounterValue = 0;
                            }

                            int newCounterValue = currentCounterValue + 1;
                            string newCounterValueString = "RCF" + newCounterValue.ToString("D3");

                            foreach (var rabbit in ip.rabbitChaseFamily)
                            {
                                SqlCommand existsCommand = new SqlCommand("SELECT 1 FROM TB_M_RABBITCHASE_FAMILY WHERE PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1", connection, transaction);
                                existsCommand.Parameters.AddWithValue("@PK_ID_PROCESS", rabbit.PK_ID_PROCESS);
                                bool recordExists = existsCommand.ExecuteScalar() != null;

                                if (!recordExists)
                                {
                                    insertCommand = new SqlCommand("INSERT INTO TB_M_RABBITCHASE_FAMILY " +
                                                          "(PK_ID_PLANT, PK_ID_DIVISION,PK_ID_DEPARTMENT,PK_ID_LINE,PK_ID_PROCESS,FAMILY_NAME," +
                                                          "PROCESS_ORDER,SL_NO,IS_ACTIVE,CREATED_BY,CREATED_DATE) " +
                                                          "OUTPUT Inserted.PK_ID VALUES (@PK_ID_PLANT, @PK_ID_DIVISION,@PK_ID_DEPARTMENT,@PK_ID_LINE,@PK_ID_PROCESS,@FAMILY_NAME," +
                                                          "@PROCESS_ORDER,@SL_NO,@IS_ACTIVE,@CREATED_BY,@CREATED_DATE)", connection, transaction);

                                    insertCommand.Parameters.AddWithValue("@PK_ID_PLANT", rabbit.PK_ID_PLANT);
                                    insertCommand.Parameters.AddWithValue("@PK_ID_DIVISION", rabbit.PK_ID_DIVISION);
                                    insertCommand.Parameters.AddWithValue("@PK_ID_DEPARTMENT", rabbit.PK_ID_DEPARTMENT);
                                    insertCommand.Parameters.AddWithValue("@PK_ID_LINE", rabbit.PK_ID_LINE);
                                    insertCommand.Parameters.AddWithValue("@PK_ID_PROCESS", rabbit.PK_ID_PROCESS);
                                    insertCommand.Parameters.AddWithValue("@FAMILY_NAME", newCounterValueString);
                                    insertCommand.Parameters.AddWithValue("@PROCESS_ORDER", rabbit.PROCESS_ORDER);
                                    insertCommand.Parameters.AddWithValue("@SL_NO", newCounterValue + "." + rabbit.PROCESS_ORDER);

                                    insertCommand.Parameters.AddWithValue("@IS_ACTIVE", rabbit.IS_ACTIVE);
                                    insertCommand.Parameters.AddWithValue("@CREATED_BY", rabbit.CREATED_BY);
                                    insertCommand.Parameters.AddWithValue("@CREATED_DATE", rabbit.CREATED_DATE);
                                    decimal insertedId = (decimal)insertCommand.ExecuteScalar();
                                    freshIds.Add(insertedId);
                                }
                            }

                            currentCounterValue = newCounterValue;
                        }

                        if (freshIds.Count > 0)
                        {
                            string inputValues = string.Join(",", freshIds.Select(x => x));
                            insertCommand.CommandText = "SELECT * FROM TB_M_RABBITCHASE_FAMILY WHERE PK_ID IN (" + inputValues + ")";
                            using (SqlDataReader reader = insertCommand.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    whereCondition = "INSERT INTO TB_M_RABBITCHASE_FAMILY(PK_ID,PK_ID_PLANT, PK_ID_DIVISION,PK_ID_DEPARTMENT,PK_ID_LINE,PK_ID_PROCESS,FAMILY_NAME,PROCESS_ORDER,SL_NO,IS_ACTIVE) VALUES("
                                                     + (decimal)reader["PK_ID"] + ","
                                                     + (decimal)reader["PK_ID_PLANT"] + ","
                                                     + (decimal)reader["PK_ID_DIVISION"] + ","
                                                     + (decimal)reader["PK_ID_DEPARTMENT"] + ","
                                                     + (decimal)reader["PK_ID_LINE"] + ","
                                                     + (decimal)reader["PK_ID_PROCESS"] + ","
                                                     + "''" + reader["FAMILY_NAME"].ToString() + "'',"
                                                     + (decimal)reader["PROCESS_ORDER"] + ","
                                                     + "''" + reader["SL_NO"].ToString() + "'',";
                                    whereCondition += (bool)reader["IS_ACTIVE"] == true ? "1" : "0";
                                    whereCondition += ")";
                                    string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC(QUERY_STRING,TABLE_NAME,ID,IMAGE_CONTENT,FILE_PATH,PLANT_CD,GROUP_ID,PK_ID_DIVISION) VALUES('" + whereCondition + "','TB_M_RABBITCHASE_FAMILY'," + (decimal)reader["PK_ID"] + ",'','','" + ip.plantName + "','','" + (decimal)reader["PK_ID_DIVISION"] + "')";
                                    queries.Add(Condition);
                                }
                            }

                            foreach (string query in queries)
                            {
                                insertCommand = new SqlCommand(query, connection, transaction);
                                int rowsAffected = insertCommand.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        log.Error("Error: " + ex.Message);
                        op.returnMessage = ex.Message;
                        op.returnValue = -2;
                        return -2;
                    }
                }
            }

            return rc;
        }
    }

}
