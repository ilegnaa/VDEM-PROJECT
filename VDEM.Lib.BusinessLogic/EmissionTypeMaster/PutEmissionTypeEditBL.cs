using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EmissionTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.EmissionTypeMaster
{
    public class PutEmissionTypeEditBL : BusinessLogicBC
    {
        public PutEmissionTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEmissionTypeEdit(ref PutEmissionTypeEditIP ip, ref PutEmissionTypeEditOP op)
        {
            
            if (ip.EmissionTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.EmissionTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_EMISSION_TYPE> tmpEmissionType = new List<TB_M_EMISSION_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.EmissionTypeMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpEmissionType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.EmissionTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpEmissionType[0].IS_ACTIVE != ip.EmissionTypeMaster.IS_ACTIVE)
            {
                if (ip.EmissionTypeMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_EMISSION_TYPE = " + ip.EmissionTypeMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This emission is referenced to suffix";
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

            if (ip.EmissionTypeMaster.EMISSION_CODE != tmpEmissionType[0].EMISSION_CODE)
            {
                List<TB_M_EMISSION_TYPE> tmp = new List<TB_M_EMISSION_TYPE>();
                whereCondition = " Where EMISSION_CODE = '" + ip.EmissionTypeMaster.EMISSION_CODE + "' AND PK_ID_PLANT = " + ip.EmissionTypeMaster.PK_ID_PLANT;
                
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

            if (ip.EmissionTypeMaster.EMISSION_NAME.ToUpper() != tmpEmissionType[0].EMISSION_NAME.ToUpper())
            {
                List<TB_M_EMISSION_TYPE> tmp = new List<TB_M_EMISSION_TYPE>();
                whereCondition = " Where EMISSION_NAME = '" + ip.EmissionTypeMaster.EMISSION_NAME + "' AND PK_ID_PLANT = " + ip.EmissionTypeMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Emission Name";
                    return -1;
                }
            }
            tmpEmissionType[0].PK_ID_PLANT = ip.EmissionTypeMaster.PK_ID_PLANT;

            tmpEmissionType[0].EMISSION_CODE = ip.EmissionTypeMaster.EMISSION_CODE;
            tmpEmissionType[0].EMISSION_NAME = ip.EmissionTypeMaster.EMISSION_NAME;
            tmpEmissionType[0].EMISSION_NAME = ip.EmissionTypeMaster.EMISSION_NAME;
            tmpEmissionType[0].IS_ACTIVE = ip.EmissionTypeMaster.IS_ACTIVE;
            tmpEmissionType[0].UPDATE_BY = ip.EmissionTypeMaster.UPDATE_BY;
            tmpEmissionType[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpEmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.EmissionTypeMaster = tmpEmissionType[0];

            return rc;
        }
    }
}
