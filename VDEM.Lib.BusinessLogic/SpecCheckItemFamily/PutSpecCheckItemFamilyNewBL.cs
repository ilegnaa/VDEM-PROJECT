using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.SpecCheckItemFamily;
using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Linq;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemFamily
{
    public class PutSpecCheckItemFamilyNewBL : BusinessLogicBC
    {
        private object lockObject = new object();

        public PutSpecCheckItemFamilyNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCheckItem Family data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItem Family data</returns>
        public int PutSpecCheckItemFamilyNew(ref PutSpecCheckItemFamilyNewIP ip, ref PutSpecCheckItemFamilyNewOP op)
        {
            lock (lockObject)
            {
                foreach (var item in ip.specItemFamily)
                {
                    item.CREATED_DATE = DateTime.Now;
                    item.UPDATE_DATE = DateTime.Now;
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
                        foreach (var item in ip.suffix)
                        {
                            SqlCommand selectCommand = new SqlCommand("SELECT TOP 1 FAMILY_NAME FROM TB_M_SPECITEM_FAMILY ORDER BY " +
                                                        "FAMILY_NAME DESC", connection, transaction);
                            string currentCounterValueString = (string)(selectCommand.ExecuteScalar() ?? "FAM000");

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
                            string newCounterValueString = "FAM" + newCounterValue.ToString("D3");

                            foreach (var spec in ip.specItemFamily)
                            {
                                SqlCommand existsCommand = new SqlCommand("SELECT 1 FROM TB_M_SPECITEM_FAMILY WHERE PK_ID_SPECITEM = @PK_ID_SPECITEM AND SUFFIX_NAME = @SUFFIX_NAME AND IS_ACTIVE = 1", connection, transaction);
                                existsCommand.Parameters.AddWithValue("@PK_ID_SPECITEM", spec.PK_ID_SPECITEM);
                                existsCommand.Parameters.AddWithValue("@SUFFIX_NAME", item);
                                bool recordExists = existsCommand.ExecuteScalar() != null;

                                if (!recordExists)
                                {
                                    insertCommand = new SqlCommand("INSERT INTO TB_M_SPECITEM_FAMILY " +
                                                          "(PK_ID_PLANT, PK_ID_MODEL,PK_ID_SPECITEM,FAMILY_NAME,SUFFIX_NAME,BASE_VALUE," +
                                                          "IS_ACTIVE,CREATED_BY,CREATED_DATE,UPDATE_BY,UPDATE_DATE) " +
                                                          "OUTPUT Inserted.PK_ID VALUES (@PK_ID_PLANT, @PK_ID_MODEL,@PK_ID_SPECITEM,@FAMILY_NAME,@SUFFIX_NAME,@BASE_VALUE," +
                                                          "@IS_ACTIVE,@CREATED_BY,@CREATED_DATE,@UPDATE_BY,@UPDATE_DATE)", connection, transaction);

                                    insertCommand.Parameters.AddWithValue("@PK_ID_PLANT", spec.PK_ID_PLANT);
                                    insertCommand.Parameters.AddWithValue("@PK_ID_MODEL", spec.PK_ID_MODEL);
                                    insertCommand.Parameters.AddWithValue("@PK_ID_SPECITEM", spec.PK_ID_SPECITEM);
                                    insertCommand.Parameters.AddWithValue("@FAMILY_NAME", newCounterValueString);
                                    insertCommand.Parameters.AddWithValue("@SUFFIX_NAME", item);
                                    insertCommand.Parameters.AddWithValue("@BASE_VALUE", spec.BASE_VALUE);
                                    insertCommand.Parameters.AddWithValue("@IS_ACTIVE", spec.IS_ACTIVE);
                                    insertCommand.Parameters.AddWithValue("@CREATED_BY", spec.CREATED_BY);
                                    insertCommand.Parameters.AddWithValue("@CREATED_DATE", spec.CREATED_DATE);
                                    insertCommand.Parameters.AddWithValue("@UPDATE_BY", spec.UPDATE_BY);
                                    insertCommand.Parameters.AddWithValue("@UPDATE_DATE", spec.UPDATE_DATE);
                                    decimal insertedId = (decimal)insertCommand.ExecuteScalar();
                                    freshIds.Add(insertedId);
                                }
                            }

                            currentCounterValue = newCounterValue;
                        }

                        if (freshIds.Count > 0)
                        {
                            string inputValues = string.Join(",", freshIds.Select(x => x));
                            insertCommand.CommandText = "SELECT * FROM TB_M_SPECITEM_FAMILY WHERE PK_ID IN (" + inputValues + ")";
                            using (SqlDataReader reader = insertCommand.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    whereCondition = "INSERT INTO TB_M_SPECITEM_FAMILY(PK_ID,PK_ID_PLANT,PK_ID_MODEL,PK_ID_SPECITEM,FAMILY_NAME,SUFFIX_NAME,BASE_VALUE,IS_ACTIVE) VALUES("
                                                     + (decimal)reader["PK_ID"] + ","
                                                     + (decimal)reader["PK_ID_PLANT"] + ","
                                                     + (decimal)reader["PK_ID_MODEL"] + ","
                                                     + (decimal)reader["PK_ID_SPECITEM"] + ","
                                                     + "''" + reader["FAMILY_NAME"].ToString() + "'',"
                                                     + "''" + reader["SUFFIX_NAME"].ToString() + "'',";
                                    whereCondition += (bool)reader["BASE_VALUE"] == true ? "1" + "," : "0" + ",";
                                    whereCondition += (bool)reader["IS_ACTIVE"] == true ? "1" : "0";
                                    whereCondition += ")";
                                    string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + whereCondition + "','TB_M_SPECITEM_FAMILY'," + (decimal)reader["PK_ID"] + ",'','','" + ip.plantName + "',''," + ip.divisionPkId + ",NULL,NULL)";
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
