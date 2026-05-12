using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EngineTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.EngineTypeMaster
{
    public class PutEngineTypeEditBL : BusinessLogicBC
    {
        public PutEngineTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEngineTypeEdit(ref PutEngineTypeEditIP ip, ref PutEngineTypeEditOP op)
        {
            
            if (ip.engineTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.engineTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_ENGINE_TYPE> tmpEngineType = new List<TB_M_ENGINE_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.engineTypeMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngineType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpEngineType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.engineTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpEngineType[0].IS_ACTIVE != ip.engineTypeMaster.IS_ACTIVE)
            {
                if (ip.engineTypeMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_ENGINE_TYPE = " + ip.engineTypeMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This engine type is referenced to suffix";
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

            if (ip.engineTypeMaster.ENGINE_CODE != tmpEngineType[0].ENGINE_CODE)
            {
                List<TB_M_ENGINE_TYPE> tmp = new List<TB_M_ENGINE_TYPE>();
                whereCondition = " Where ENGINE_CODE = '" + ip.engineTypeMaster.ENGINE_CODE + "' AND PK_ID_PLANT = " + ip.engineTypeMaster.PK_ID_PLANT;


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

            if (ip.engineTypeMaster.ENGINE_NAME.ToUpper() != tmpEngineType[0].ENGINE_NAME.ToUpper())
            {
                List<TB_M_ENGINE_TYPE> tmp = new List<TB_M_ENGINE_TYPE>();
                whereCondition = " Where ENGINE_NAME = '" + ip.engineTypeMaster.ENGINE_NAME + "' AND PK_ID_PLANT = " + ip.engineTypeMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Engine Name";
                    return -1;
                }
            }

            tmpEngineType[0].PK_ID_PLANT = ip.engineTypeMaster.PK_ID_PLANT;
            tmpEngineType[0].ENGINE_CODE = ip.engineTypeMaster.ENGINE_CODE;
            tmpEngineType[0].ENGINE_NAME = ip.engineTypeMaster.ENGINE_NAME;
            tmpEngineType[0].IS_ACTIVE = ip.engineTypeMaster.IS_ACTIVE;
            tmpEngineType[0].UPDATE_BY = ip.engineTypeMaster.UPDATE_BY;
            tmpEngineType[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpEngineType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.engineTypeMaster = tmpEngineType[0];

            return rc;
        }
    }
}
