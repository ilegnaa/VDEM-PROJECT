using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HandleTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.HandleTypeMaster
{
    public class PutHandleTypeEditBL : BusinessLogicBC
    {
        public PutHandleTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutHandleTypeEdit(ref PutHandleTypeEditIP ip, ref PutHandleTypeEditOP op)
        {
            
            if (ip.HandleTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.HandleTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_HANDLE_TYPE> tmpHandleType = new List<TB_M_HANDLE_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.HandleTypeMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHandleType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpHandleType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.HandleTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpHandleType[0].IS_ACTIVE != ip.HandleTypeMaster.IS_ACTIVE)
            {
                if (ip.HandleTypeMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_HANDLE_TYPE = " + ip.HandleTypeMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This handle type is referenced to suffix";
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
            if (ip.HandleTypeMaster.HANDLE_CODE != tmpHandleType[0].HANDLE_CODE)
            {
                List<TB_M_HANDLE_TYPE> tmp = new List<TB_M_HANDLE_TYPE>();
                whereCondition = " Where HANDLE_CODE = '" + ip.HandleTypeMaster.HANDLE_CODE + "'";
                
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

            if (ip.HandleTypeMaster.HANDLE_NAME.ToUpper() != tmpHandleType[0].HANDLE_NAME.ToUpper())
            {
                List<TB_M_HANDLE_TYPE> tmp = new List<TB_M_HANDLE_TYPE>();
                whereCondition = " Where HANDLE_NAME = '" + ip.HandleTypeMaster.HANDLE_NAME + "'";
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
                    op.returnMessage = "Duplicate Handle Name";
                    return -1;
                }
            }
            tmpHandleType[0].PK_ID_PLANT = ip.HandleTypeMaster.PK_ID_PLANT;

            tmpHandleType[0].HANDLE_CODE = ip.HandleTypeMaster.HANDLE_CODE;
            tmpHandleType[0].HANDLE_NAME = ip.HandleTypeMaster.HANDLE_NAME;
            tmpHandleType[0].HANDLE_NAME = ip.HandleTypeMaster.HANDLE_NAME;
            tmpHandleType[0].IS_ACTIVE = ip.HandleTypeMaster.IS_ACTIVE;
            tmpHandleType[0].UPDATE_BY = ip.HandleTypeMaster.UPDATE_BY;
            tmpHandleType[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpHandleType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.HandleTypeMaster = tmpHandleType[0];

            return rc;
        }
    }
}
