using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkathenConditionMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.HenkathenConditionMaster
{
    public class PutHenkathenConditionEditBL : BusinessLogicBC
    {
        public PutHenkathenConditionEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Henkathen Condition master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutHenkathenConditionEdit(ref PutHenkathenConditionEditIP ip, ref PutHenkathenConditionEditOP op)
        {

            if (ip.henkathenCondition.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.henkathenCondition.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_HENKATHEN_CONDITION> tmpHenkathenCondition = new List<TB_M_HENKATHEN_CONDITION>();
            whereCondition = "WHERE PK_ID = " + ip.henkathenCondition.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkathenCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpHenkathenCondition.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.henkathenCondition.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (ip.henkathenCondition.HENKATHEN_CONDITION_NAME.ToUpper() != tmpHenkathenCondition[0].HENKATHEN_CONDITION_NAME.ToUpper())
            {
                List<TB_M_HENKATHEN_CONDITION> tmp = new List<TB_M_HENKATHEN_CONDITION>();
                whereCondition = " Where HENKATHEN_CONDITION_NAME = '" + ip.henkathenCondition.HENKATHEN_CONDITION_NAME + "' AND PK_ID_PLANT = " + ip.henkathenCondition.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Henkathen Condition Name";
                    return -1;
                }
            }

            if (tmpHenkathenCondition[0].IS_ACTIVE != ip.henkathenCondition.IS_ACTIVE)
            {
                if (ip.henkathenCondition.IS_ACTIVE == false)
                {
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();

                    QuerLists.Add("select Count(*) as tmpHenkatenCondition from TB_M_DEFINED_HENKATHEN where PK_ID_HENKATHEN_CONDITION = " + ip.henkathenCondition.PK_ID + " and IS_ACTIVE = 1");
          
                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    int countValue = Convert.ToInt32(tmpData.Tables[0].Rows[0]["tmpHenkatenCondition"]);

                    if (countValue > 0)
                    {
                        op.returnMessage = "This henakten condition is referenced to defined henkaten";
                        op.returnValue = -9;
                        return -1;
                    }
                }
            }

            tmpHenkathenCondition[0].PK_ID_PLANT = ip.henkathenCondition.PK_ID_PLANT;
            tmpHenkathenCondition[0].PK_ID_HENKATHEN_CATEGORY = ip.henkathenCondition.PK_ID_HENKATHEN_CATEGORY;
            tmpHenkathenCondition[0].HENKATHEN_CONDITION_NAME = ip.henkathenCondition.HENKATHEN_CONDITION_NAME;
            tmpHenkathenCondition[0].IS_ACTIVE = ip.henkathenCondition.IS_ACTIVE;
            tmpHenkathenCondition[0].UPDATE_BY = ip.henkathenCondition.UPDATE_BY;
            tmpHenkathenCondition[0].UPDATE_DATE = DateTime.Now;
            log.Info("SavingObject :  " + Serialize(tmpHenkathenCondition));
            rc = dbc.Save(ref errorMessage, ref tmpHenkathenCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.henkathenCondition = tmpHenkathenCondition[0];

            return rc;
        }
    }
}
