using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.FuelTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.FuelTypeMaster
{
    public class PutFuelTypeEditBL : BusinessLogicBC
    {
        public PutFuelTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutFuelTypeEdit(ref PutFuelTypeEditIP ip, ref PutFuelTypeEditOP op)
        {
            
            if (ip.FuelTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.FuelTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_FUEL_TYPE> tmpFuelType = new List<TB_M_FUEL_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.FuelTypeMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFuelType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpFuelType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.FuelTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpFuelType[0].IS_ACTIVE != ip.FuelTypeMaster.IS_ACTIVE)
            {
                if (ip.FuelTypeMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_FUEL_TYPE = " + ip.FuelTypeMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This fuel type is referenced to suffix";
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

            if (ip.FuelTypeMaster.FUEL_CODE != tmpFuelType[0].FUEL_CODE)
            {
                List<TB_M_FUEL_TYPE> tmp = new List<TB_M_FUEL_TYPE>();
                whereCondition = " Where FUEL_CODE = '" + ip.FuelTypeMaster.FUEL_CODE + "' AND PK_ID_PLANT = " + ip.FuelTypeMaster.PK_ID_PLANT;
                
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

            if (ip.FuelTypeMaster.FUEL_NAME.ToUpper() != tmpFuelType[0].FUEL_NAME.ToUpper())
            {
                List<TB_M_FUEL_TYPE> tmp = new List<TB_M_FUEL_TYPE>();
                whereCondition = " Where FUEL_NAME = '" + ip.FuelTypeMaster.FUEL_NAME + "' AND PK_ID_PLANT = " + ip.FuelTypeMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Fuel Name";
                    return -1;
                }
            }

            tmpFuelType[0].PK_ID_PLANT = ip.FuelTypeMaster.PK_ID_PLANT;

            tmpFuelType[0].FUEL_CODE = ip.FuelTypeMaster.FUEL_CODE;
            tmpFuelType[0].FUEL_NAME = ip.FuelTypeMaster.FUEL_NAME;
            tmpFuelType[0].FUEL_NAME = ip.FuelTypeMaster.FUEL_NAME;
            tmpFuelType[0].IS_ACTIVE = ip.FuelTypeMaster.IS_ACTIVE;
            tmpFuelType[0].UPDATE_BY = ip.FuelTypeMaster.UPDATE_BY;
            tmpFuelType[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpFuelType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.FuelTypeMaster = tmpFuelType[0];

            return rc;
        }
    }
}
