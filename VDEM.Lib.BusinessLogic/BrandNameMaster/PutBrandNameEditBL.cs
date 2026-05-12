using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.BrandNameMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.BrandNameMaster
{
    public class PutBrandNameEditBL : BusinessLogicBC
    {
        public PutBrandNameEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutBrandNameEdit(ref PutBrandNameEditIP ip, ref PutBrandNameEditOP op)
        {
            
            if (ip.brandNameMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.brandNameMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_BRAND_NAME> tmpBrandName = new List<TB_M_BRAND_NAME>();
            whereCondition = "WHERE PK_ID = " + ip.brandNameMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpBrandName);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpBrandName.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.brandNameMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpBrandName[0].IS_ACTIVE != ip.brandNameMaster.IS_ACTIVE)
            {
                if (ip.brandNameMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_BRAND_NAME = " + ip.brandNameMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This brand type is referenced to suffix";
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

            if (ip.brandNameMaster.BRAND_CODE != tmpBrandName[0].BRAND_CODE)
            {
                List<TB_M_BRAND_NAME> tmp = new List<TB_M_BRAND_NAME>();
                whereCondition = " Where BRAND_CODE = '" + ip.brandNameMaster.BRAND_CODE + "' AND PK_ID_PLANT = " + ip.brandNameMaster.PK_ID_PLANT;
                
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

            if (ip.brandNameMaster.BRAND_NAME.ToUpper() != tmpBrandName[0].BRAND_NAME.ToUpper())
            {
                List<TB_M_BRAND_NAME> tmp = new List<TB_M_BRAND_NAME>();
                whereCondition = " Where BRAND_NAME = '" + ip.brandNameMaster.BRAND_NAME + "' AND PK_ID_PLANT = " + ip.brandNameMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Brand Name";
                    return -1;
                }
            }
            tmpBrandName[0].PK_ID_PLANT = ip.brandNameMaster.PK_ID_PLANT;

            tmpBrandName[0].BRAND_CODE = ip.brandNameMaster.BRAND_CODE; 
            tmpBrandName[0].BRAND_NAME = ip.brandNameMaster.BRAND_NAME;
            tmpBrandName[0].IS_ACTIVE = ip.brandNameMaster.IS_ACTIVE;
            tmpBrandName[0].UPDATE_BY = ip.brandNameMaster.UPDATE_BY;
            tmpBrandName[0].UPDATE_DATE = DateTime.Now;
            tmpBrandName[0].PK_ID_MODEL_NAME = ip.brandNameMaster.PK_ID_MODEL_NAME;
            log.Info("SavingObject :  " + Serialize(tmpBrandName));
            rc = dbc.Save(ref errorMessage, ref tmpBrandName);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.brandNameMaster = tmpBrandName[0];

            return rc;
        }
    }
}
