using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DestinationMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DestinationMaster
{
    public class PutDestinationEditBL : BusinessLogicBC
    {
        public PutDestinationEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Destination master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDestinationEdit(ref PutDestinationEditIP ip, ref PutDestinationEditOP op)
        {
            
            if (ip.DestinationMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.DestinationMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DESTINATION> tmpDestination = new List<TB_M_DESTINATION>();
            whereCondition = "WHERE PK_ID = " + ip.DestinationMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDestination);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDestination.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.DestinationMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpDestination[0].IS_ACTIVE != ip.DestinationMaster.IS_ACTIVE)
            {
                if (ip.DestinationMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_DESTINATION = " + ip.DestinationMaster.PK_ID + " and IS_ACTIVE = 1");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSuffix"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", suffix";
                            }
                            else
                            {
                                op.returnMessage = "This destination is referenced to suffix";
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

            if (ip.DestinationMaster.DESTINATION_CODE != tmpDestination[0].DESTINATION_CODE)
            {
                List<TB_M_DESTINATION> tmp = new List<TB_M_DESTINATION>();
                whereCondition = " Where DESTINATION_CODE = '" + ip.DestinationMaster.DESTINATION_CODE + "' AND PK_ID_PLANT = " + ip.DestinationMaster.PK_ID_PLANT;
                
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

            if (ip.DestinationMaster.DESTINATION_NAME.ToUpper() != tmpDestination[0].DESTINATION_NAME.ToUpper())
            {
                List<TB_M_DESTINATION> tmp = new List<TB_M_DESTINATION>();
                whereCondition = " Where DESTINATION_NAME = '" + ip.DestinationMaster.DESTINATION_NAME + "' AND PK_ID_PLANT = " + ip.DestinationMaster.PK_ID_PLANT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -3;
                    op.returnMessage = "Duplicate Destination Name";
                    return -1;
                }
            }
            tmpDestination[0].PK_ID_PLANT = ip.DestinationMaster.PK_ID_PLANT;

            tmpDestination[0].DESTINATION_CODE = ip.DestinationMaster.DESTINATION_CODE;
            tmpDestination[0].DESTINATION_NAME = ip.DestinationMaster.DESTINATION_NAME;
            tmpDestination[0].DESTINATION_NAME = ip.DestinationMaster.DESTINATION_NAME;
            tmpDestination[0].IS_ACTIVE = ip.DestinationMaster.IS_ACTIVE;
            tmpDestination[0].UPDATE_BY = ip.DestinationMaster.UPDATE_BY;
            tmpDestination[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpDestination);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.DestinationMaster = tmpDestination[0];

            return rc;
        }
    }
}
