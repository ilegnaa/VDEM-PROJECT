using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleSequence;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace VDEM.Lib.BusinessLogic.VehicleSequence
{
    public class GetVehicleSequenceListBL : BusinessLogicBC
    {
        public GetVehicleSequenceListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch VehicleSequence data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleSequence data</returns>
        public int GetVehicleSequence(ref GetVehicleSequenceIP ip, ref GetVehicleSequenceOP op)
        {
            DataTable tmpVehicleSequenceList = new DataTable();

            //Initialize the base SQL query
            string SqlQueryForVehicleSequence = @"
                                                SELECT VQ.PK_ID, VQ.PK_ID_PLANT, VQ.PK_ID_DIVISION, VQ.PK_ID_LINE, 
                                                RV.ASSEMBLY_SEQ_NO, RV.BODY_NO, RV.VIN, RS.SUB_ASSEMBLY_PART_NUMBER, VQ.IS_HANEDASHI 
                                                    FROM TB_R_VEHICLE_QUEUE VQ 
                                                    LEFT JOIN VW_R_SUBASSEMBLY RS ON RS.PK_ID = VQ.PK_ID_SUBASSY
                                                    LEFT JOIN VW_R_VEHICLE RV ON RV.PK_ID = COALESCE(VQ.PK_ID_VEHICLE, RS.PK_ID_VEHICLE) ";

            // Build the WHERE clause
            string whereCondition = " WHERE  VQ.PK_ID_PLANT = " + ip.plantpkid;

            if (ip.linepkid != "true")
            {
                whereCondition += " AND VQ.PK_ID_DIVISION = " + ip.divisionpkid + " AND VQ.PK_ID_LINE = " + ip.linepkid;
            }

            // Additional conditions based on VIN or sub-assembly number
            if (!string.IsNullOrEmpty(ip.vinNumber))
            {
                whereCondition += " AND RV.VIN = '" + ip.vinNumber + "' AND VQ.PK_ID_SUBASSY IS NULL ";
            }
            else if (!string.IsNullOrEmpty(ip.subassyNumber))
            {
                whereCondition += " AND RS.SUB_ASSEMBLY_PART_NUMBER = '" + ip.subassyNumber + "' ";
            }

            if (string.IsNullOrEmpty(ip.vinNumber) && string.IsNullOrEmpty(ip.subassyNumber))
            {
                whereCondition += " AND IS_ACTIVE=1 ";
            }


            // Finalize the WHERE clause with ordering
            whereCondition += " ORDER BY SCANNED_DATE ASC";

            // Combine the main query with the WHERE clause
            SqlQueryForVehicleSequence += whereCondition;

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForVehicleSequence, ref tmpVehicleSequenceList);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<vehicleSequenceData> vehicleSequenceList = new List<vehicleSequenceData>();

            if (tmpVehicleSequenceList.Rows != null && tmpVehicleSequenceList.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehicleSequenceList.Rows)
                {
                    vehicleSequenceData tmp = new vehicleSequenceData();

                    tmp.PK_ID = row["PK_ID"].ToString();
                    tmp.PK_ID_PLANT = row["PK_ID_PLANT"].ToString();
                    tmp.PK_ID_DIVISION = row["PK_ID_DIVISION"].ToString();
                    tmp.PK_ID_LINE = row["PK_ID_LINE"].ToString();
                    tmp.ASSEMBLY_SEQ_NO = row["ASSEMBLY_SEQ_NO"].ToString();
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.VIN = row["VIN"].ToString();
                    tmp.SUB_ASSEMBLY_NO = row["SUB_ASSEMBLY_PART_NUMBER"].ToString();
                    tmp.IS_HANEDASHI = bool.Parse(row["IS_HANEDASHI"].ToString());
                    vehicleSequenceList.Add(tmp);
                }
            }
            op.vehicleSequenceData = vehicleSequenceList;
            return rc;
        }

    }
}
