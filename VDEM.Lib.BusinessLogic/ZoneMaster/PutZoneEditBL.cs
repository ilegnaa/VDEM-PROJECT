using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ZoneMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ZoneMaster
{
    public class PutZoneEditBL : BusinessLogicBC
    {
        public PutZoneEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a zone master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutZoneEdit(ref PutZoneEditIP ip, ref PutZoneEditOP op)
        {
            
            if (ip.zoneMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.zoneMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_ZONE_MASTER> tmpZone = new List<TB_M_ZONE_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.zoneMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpZone.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.zoneMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpZone[0].IS_ACTIVE != ip.zoneMaster.IS_ACTIVE)
            {
                if (ip.zoneMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_VEHICLE_ZONE = " + ip.zoneMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_VEHICLE_ZONE = " + ip.zoneMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_VEHICLE_ZONE = " + ip.zoneMaster.PK_ID);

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This zone is referenced to Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Item";
                            }
                            else
                            {
                                op.returnMessage = "This zone is referenced to Spec Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpVehDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transacation";
                            }
                            else
                            {
                                op.returnMessage = "This zone is referenced to transacation";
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

            if (ip.zoneMaster.ZONE_CODE != tmpZone[0].ZONE_CODE)
            {
                List<TB_M_ZONE_MASTER> tmp = new List<TB_M_ZONE_MASTER>();
                whereCondition = " Where ZONE_CODE = '" + ip.zoneMaster.ZONE_CODE + "' AND PK_ID_PLANT = " + ip.zoneMaster.PK_ID_PLANT;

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
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }


            if (ip.zoneMaster.ZONE_NAME.ToUpper() != tmpZone[0].ZONE_NAME.ToUpper())
            {
                List<TB_M_ZONE_MASTER> tmp = new List<TB_M_ZONE_MASTER>();
                whereCondition = " Where ZONE_NAME = '" + ip.zoneMaster.ZONE_NAME + "' AND PK_ID_PLANT = " + ip.zoneMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Zone Name";
                    return -1;
                }
            }
            tmpZone[0].PK_ID_PLANT = ip.zoneMaster.PK_ID_PLANT;
            tmpZone[0].ZONE_CODE = ip.zoneMaster.ZONE_CODE;
            tmpZone[0].ZONE_NAME = ip.zoneMaster.ZONE_NAME;
            tmpZone[0].IS_ACTIVE = ip.zoneMaster.IS_ACTIVE;
            tmpZone[0].UPDATE_BY = ip.zoneMaster.UPDATE_BY;
            tmpZone[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.zoneMaster = tmpZone[0];

            return rc;
        }

        public int PutTransactionCodeEdit(ref PutZoneEditIP ip, ref PutZoneEditOP op)
        {
            List<TB_M_APP_SETTINGS> tmpApp = new List<TB_M_APP_SETTINGS>();
            whereCondition = "WHERE PK_ID = " + ip.appMaster.PK_ID.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpApp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpApp.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.appMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }
            if (ip.appMaster.TRANS_CODE != null || ip.appMaster.TRANS_CODE != "")
            {
                tmpApp[0].TRANS_CODE = ip.appMaster.TRANS_CODE;
            }
            if (ip.appMaster.BCP_CODE != null || ip.appMaster.BCP_CODE != "")
            {
                tmpApp[0].BCP_CODE = ip.appMaster.BCP_CODE;
            }
            if (ip.appMaster.EMAIL != null || ip.appMaster.EMAIL != "")
            {
                tmpApp[0].EMAIL = ip.appMaster.EMAIL;
            }

            // tmpApp[0].BCP_CODE =ip.appMaster.BCP_CODE;
            rc = dbc.Save(ref errorMessage, ref tmpApp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}
