using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.GradeTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.GradeTypeMaster
{
    public class PutGradeTypeEditBL : BusinessLogicBC
    {
        public PutGradeTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutGradeTypeEdit(ref PutGradeTypeEditIP ip, ref PutGradeTypeEditOP op)
        {
            
            if (ip.GradeTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.GradeTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_GRADE_TYPE> tmpGradeType = new List<TB_M_GRADE_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.GradeTypeMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGradeType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpGradeType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.GradeTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpGradeType[0].IS_ACTIVE != ip.GradeTypeMaster.IS_ACTIVE)
            {
                if (ip.GradeTypeMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_GRADE_TYPE = " + ip.GradeTypeMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This grade type is referenced to suffix";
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

            if (ip.GradeTypeMaster.GRADE_CODE != tmpGradeType[0].GRADE_CODE)
            {
                List<TB_M_GRADE_TYPE> tmp = new List<TB_M_GRADE_TYPE>();
                whereCondition = " Where GRADE_CODE = '" + ip.GradeTypeMaster.GRADE_CODE + "' AND PK_ID_PLANT = " + ip.GradeTypeMaster.PK_ID_PLANT;
                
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

            if (ip.GradeTypeMaster.GRADE_NAME.ToUpper() != tmpGradeType[0].GRADE_NAME.ToUpper())
            {
                List<TB_M_GRADE_TYPE> tmp = new List<TB_M_GRADE_TYPE>();
                whereCondition = " Where GRADE_NAME = '" + ip.GradeTypeMaster.GRADE_NAME + "' AND PK_ID_PLANT = " + ip.GradeTypeMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Grade Name";
                    return -1;
                }
            }
            tmpGradeType[0].PK_ID_PLANT = ip.GradeTypeMaster.PK_ID_PLANT;

            tmpGradeType[0].GRADE_CODE = ip.GradeTypeMaster.GRADE_CODE;
            tmpGradeType[0].GRADE_NAME = ip.GradeTypeMaster.GRADE_NAME;
            tmpGradeType[0].GRADE_NAME = ip.GradeTypeMaster.GRADE_NAME;
            tmpGradeType[0].IS_ACTIVE = ip.GradeTypeMaster.IS_ACTIVE;
            tmpGradeType[0].UPDATE_BY = ip.GradeTypeMaster.UPDATE_BY;
            tmpGradeType[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpGradeType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.GradeTypeMaster = tmpGradeType[0];

            return rc;
        }
    }
}
