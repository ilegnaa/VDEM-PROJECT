using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecElementMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecElementMaster
{
    public class PutSpecElementEditBL : BusinessLogicBC
    {
        public PutSpecElementEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a spec element master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecElementEdit(ref PutSpecElementEditIP ip, ref PutSpecElementEditOP op)
        {
            
            if (ip.specElementMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.specElementMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpecElement = new List<TB_M_SPEC_ELEMENT_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.specElementMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecElement);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecElement.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.specElementMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpSpecElement[0].IS_ACTIVE != ip.specElementMaster.IS_ACTIVE)
            {
                if (ip.specElementMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSpec from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_SPEC_ELEMENT = " + ip.specElementMaster.PK_ID + " and IS_ACTIVE = 1");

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSpec"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec item";
                            }
                            else
                            {
                                op.returnMessage = "This spec element is referenced to spec item";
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

            if (ip.specElementMaster.SPEC_ELEMENT_CODE != tmpSpecElement[0].SPEC_ELEMENT_CODE)
            {
                List<TB_M_SPEC_ELEMENT_MASTER> tmp = new List<TB_M_SPEC_ELEMENT_MASTER>();
                whereCondition = " Where SPEC_ELEMENT_CODE = '" + ip.specElementMaster.SPEC_ELEMENT_CODE + "' and PK_ID_DIVISION = " + ip.specElementMaster.PK_ID_DIVISION;
                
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

            if (ip.specElementMaster.SPEC_ELEMENT_NAME.ToUpper() != tmpSpecElement[0].SPEC_ELEMENT_NAME.ToUpper())
            {
                List<TB_M_SPEC_ELEMENT_MASTER> tmp = new List<TB_M_SPEC_ELEMENT_MASTER>();
                whereCondition = " Where SPEC_ELEMENT_NAME = '" + ip.specElementMaster.SPEC_ELEMENT_NAME + "' and PK_ID_DIVISION = " + ip.specElementMaster.PK_ID_DIVISION;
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
                    op.returnMessage = "Duplicate Spec Element Name";
                    return -1;
                }
            }
            tmpSpecElement[0].PK_ID_PLANT = ip.specElementMaster.PK_ID_PLANT;
            tmpSpecElement[0].PK_ID_DIVISION = ip.specElementMaster.PK_ID_DIVISION;
            tmpSpecElement[0].SPEC_ELEMENT_CODE = ip.specElementMaster.SPEC_ELEMENT_CODE;
            tmpSpecElement[0].SPEC_ELEMENT_NAME = ip.specElementMaster.SPEC_ELEMENT_NAME;
            tmpSpecElement[0].IS_ACTIVE = ip.specElementMaster.IS_ACTIVE;
            tmpSpecElement[0].UPDATE_BY = ip.specElementMaster.UPDATE_BY;
            tmpSpecElement[0].UPDATE_DATE = DateTime.Now;
            log.Info("SavingObject :  " + Serialize(tmpSpecElement));
            rc = dbc.Save(ref errorMessage, ref tmpSpecElement);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specElementMaster = tmpSpecElement[0];

            return rc;
        }
    }
}
