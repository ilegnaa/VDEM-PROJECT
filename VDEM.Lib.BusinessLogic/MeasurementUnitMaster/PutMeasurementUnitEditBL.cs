using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MeasurementUnitMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.MeasurementUnitMaster
{
    public class PutMeasurementUnitEditBL : BusinessLogicBC
    {
        public PutMeasurementUnitEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMeasurementUnitEdit(ref PutMeasurementUnitEditIP ip, ref PutMeasurementUnitEditOP op)
        {
            
            if (ip.measurementUnitMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.measurementUnitMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_UOM_MASTER> tmpUomMaster = new List<TB_M_UOM_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.measurementUnitMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUomMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpUomMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.measurementUnitMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpUomMaster[0].IS_ACTIVE != ip.measurementUnitMaster.IS_ACTIVE)
            {
                if (ip.measurementUnitMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpAbnormalConMap from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_UOM = " + ip.measurementUnitMaster.PK_ID + " and IS_ACTIVE = 1");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpAbnormalConMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", abnormal groups";
                            }
                            else
                            {
                                op.returnMessage = "This measurement unit is referenced to abnormal groups";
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

            if (ip.measurementUnitMaster.UOM_CD != tmpUomMaster[0].UOM_CD)
            {
                List<TB_M_UOM_MASTER> tmp = new List<TB_M_UOM_MASTER>();
                whereCondition = " Where UOM_CD = '" + ip.measurementUnitMaster.UOM_CD + "' AND PK_ID_PLANT = " + ip.measurementUnitMaster.PK_ID_PLANT;
                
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

            if (ip.measurementUnitMaster.UOM_NAME.ToUpper() != tmpUomMaster[0].UOM_NAME.ToUpper())
            {
                List<TB_M_UOM_MASTER> tmp = new List<TB_M_UOM_MASTER>();
                whereCondition = " Where UOM_NAME = '" + ip.measurementUnitMaster.UOM_NAME + "' AND PK_ID_PLANT = " + ip.measurementUnitMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate UOM Name";
                    return -1;
                }
            }

            tmpUomMaster[0].PK_ID_PLANT = ip.measurementUnitMaster.PK_ID_PLANT;
            tmpUomMaster[0].UOM_CD = ip.measurementUnitMaster.UOM_CD;
            tmpUomMaster[0].UOM_NAME = ip.measurementUnitMaster.UOM_NAME;
            tmpUomMaster[0].IS_ACTIVE = ip.measurementUnitMaster.IS_ACTIVE;
            tmpUomMaster[0].UPDATE_BY = ip.measurementUnitMaster.UPDATE_BY;
            tmpUomMaster[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpUomMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.measurementUnitMaster = tmpUomMaster[0];

            return rc;
        }
    }
}
