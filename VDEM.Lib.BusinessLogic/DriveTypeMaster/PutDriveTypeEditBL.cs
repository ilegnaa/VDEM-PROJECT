using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DriveTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DriveTypeMaster
{
    public class PutDriveTypeEditBL : BusinessLogicBC
    {
        public PutDriveTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDriveTypeEdit(ref PutDriveTypeEditIP ip, ref PutDriveTypeEditOP op)
        {
            
            if (ip.DriveTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.DriveTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DRIVE_TYPE> tmpDriveType = new List<TB_M_DRIVE_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.DriveTypeMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDriveType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDriveType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.DriveTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpDriveType[0].IS_ACTIVE != ip.DriveTypeMaster.IS_ACTIVE)
            {
                if (ip.DriveTypeMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_DRIVE_TYPE = " + ip.DriveTypeMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This drive type is referenced to suffix";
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

            if (ip.DriveTypeMaster.DRIVE_CODE != tmpDriveType[0].DRIVE_CODE)
            {
                List<TB_M_DRIVE_TYPE> tmp = new List<TB_M_DRIVE_TYPE>();
                whereCondition = " Where DRIVE_CODE = '" + ip.DriveTypeMaster.DRIVE_CODE + "' AND PK_ID_PLANT = " + ip.DriveTypeMaster.PK_ID_PLANT;
                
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

            if (ip.DriveTypeMaster.DRIVE_NAME.ToUpper() != tmpDriveType[0].DRIVE_NAME.ToUpper())
            {
                List<TB_M_DRIVE_TYPE> tmp = new List<TB_M_DRIVE_TYPE>();
                whereCondition = " Where DRIVE_NAME = '" + ip.DriveTypeMaster.DRIVE_NAME + "' AND PK_ID_PLANT = " + ip.DriveTypeMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Drive Type Name";
                    return -1;
                }
            }
            tmpDriveType[0].PK_ID_PLANT = ip.DriveTypeMaster.PK_ID_PLANT;
            tmpDriveType[0].DRIVE_CODE = ip.DriveTypeMaster.DRIVE_CODE;
            tmpDriveType[0].DRIVE_NAME = ip.DriveTypeMaster.DRIVE_NAME;
            tmpDriveType[0].DRIVE_NAME = ip.DriveTypeMaster.DRIVE_NAME;
            tmpDriveType[0].IS_ACTIVE = ip.DriveTypeMaster.IS_ACTIVE;
            tmpDriveType[0].UPDATE_BY = ip.DriveTypeMaster.UPDATE_BY;
            tmpDriveType[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpDriveType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.DriveTypeMaster = tmpDriveType[0];

            return rc;
        }
    }
}
