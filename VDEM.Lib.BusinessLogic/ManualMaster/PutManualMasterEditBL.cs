using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ManualMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ManualMaster
{
    public class PutManualMasterEditBL : BusinessLogicBC
    {
        public PutManualMasterEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Manual Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutManualMasterEdit(ref PutManualMasterEditIP ip, ref PutManualMasterEditOP op)
        {
            if (ip.ManualMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.ManualMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_MANUAL_MASTER> tmpManualMaster = new List<TB_M_MANUAL_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.ManualMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManualMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpManualMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.ManualMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpManualMaster[0].IS_ACTIVE != ip.ManualMaster.IS_ACTIVE)
            {
                if (ip.ManualMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();

                    QuerLists.Add("select Count(*) as tmpMan from TB_M_MANUAL_SFX_MAP where VEHICLE_MANUAL_CODE = '" + ip.ManualMaster.MANUAL_CODE + "' and IS_ACTIVE = 1");

                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    if (tmpData.Tables.Count > 0)
                    {
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpMan"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Manual";
                            }
                            else
                            {
                                op.returnMessage = "This Manual is referenced in Suffix-Manual Mapping Master";
                            }
                        }

                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }

            if (ip.ManualMaster.MANUAL_CODE != tmpManualMaster[0].MANUAL_CODE)
            {
                List<TB_M_MANUAL_MASTER> tmp = new List<TB_M_MANUAL_MASTER>();
                whereCondition = " Where MANUAL_CODE = '" + ip.ManualMaster.MANUAL_CODE + "' AND PK_ID_PLANT = " + ip.ManualMaster.PK_ID_PLANT;
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = "Duplicate Code Entry";
                    return -1;
                }
            }
            tmpManualMaster[0].PK_ID_PLANT = ip.ManualMaster.PK_ID_PLANT;
            tmpManualMaster[0].MANUAL_CODE = ip.ManualMaster.MANUAL_CODE;
            tmpManualMaster[0].MANUAL_NAME = ip.ManualMaster.MANUAL_NAME;
            tmpManualMaster[0].IS_ACTIVE = ip.ManualMaster.IS_ACTIVE;
            tmpManualMaster[0].UPDATE_BY = ip.ManualMaster.UPDATE_BY;
            tmpManualMaster[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpManualMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.ManualMaster = tmpManualMaster[0];

            return rc;
        }
    }
}
