using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMainMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.AreaMainMaster
{
    public class PutAreaMainEditBL : BusinessLogicBC
    {
        public PutAreaMainEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAreaMainEdit(ref PutAreaMainEditIP ip, ref PutAreaMainEditOP op)
        {
            
            if (ip.areaMainMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.areaMainMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_AREA_MAIN> tmpAreaMain = new List<TB_M_AREA_MAIN>();
            whereCondition = "WHERE PK_ID = " + ip.areaMainMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpAreaMain.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.areaMainMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpAreaMain[0].IS_ACTIVE != ip.areaMainMaster.IS_ACTIVE)
            {
                if (ip.areaMainMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_AREA_MAIN = " + ip.areaMainMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_AREA_MAIN = " + ip.areaMainMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpAreaElement from TB_M_AREA_MASTER where PK_ID_AREA_MAIN = " + ip.areaMainMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_AREA = " + ip.areaMainMaster.PK_ID + "and DECLARATION_TYPE in(3,4)");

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
                                op.returnMessage = "This area main is referenced to Check Item";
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
                                op.returnMessage = "This area main is referenced to Spec Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpAreaElement"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Area element";
                            }
                            else
                            {
                                op.returnMessage = "This area main is referenced to area element";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpVehDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This area main is referenced to transaction";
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

            if (ip.areaMainMaster.AREA_MAIN_CODE != tmpAreaMain[0].AREA_MAIN_CODE)
            {
                List<TB_M_AREA_MAIN> tmp = new List<TB_M_AREA_MAIN>();
                whereCondition = " Where AREA_MAIN_CODE = '" + ip.areaMainMaster.AREA_MAIN_CODE + "' AND PK_ID_PLANT = " + ip.areaMainMaster.PK_ID_PLANT;
                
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

            if (ip.areaMainMaster.AREA_MAIN_NAME.ToUpper() != tmpAreaMain[0].AREA_MAIN_NAME.ToUpper())
            {
                List<TB_M_AREA_MAIN> tmp = new List<TB_M_AREA_MAIN>();
                whereCondition = " Where AREA_MAIN_NAME = '" + ip.areaMainMaster.AREA_MAIN_NAME + "'";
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
                    op.returnMessage = "Duplicate Area Name";
                    return -1;
                }
            }
            tmpAreaMain[0].PK_ID_PLANT = ip.areaMainMaster.PK_ID_PLANT;
            //tmpAreaMain[0].PK_ID_DIVISION = ip.areaMainMaster.PK_ID_DIVISION;
            tmpAreaMain[0].AREA_MAIN_CODE = ip.areaMainMaster.AREA_MAIN_CODE;
            tmpAreaMain[0].AREA_MAIN_NAME = ip.areaMainMaster.AREA_MAIN_NAME;
            tmpAreaMain[0].IS_ACTIVE = ip.areaMainMaster.IS_ACTIVE;
            tmpAreaMain[0].UPDATE_BY = ip.areaMainMaster.UPDATE_BY;
            tmpAreaMain[0].UPDATE_DATE = DateTime.Now;
            log.Info("SavingObject :  " + Serialize(tmpAreaMain));
            rc = dbc.Save(ref errorMessage, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaMainMaster = tmpAreaMain[0];

            return rc;
        }
    }
}
