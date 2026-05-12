using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DriveTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DriveTypeMaster
{
    public class PutDriveTypeNewBL : BusinessLogicBC
    {
        public PutDriveTypeNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Drive Type master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDriveTypeNew(ref PutDriveTypeNewIP ip, ref PutDriveTypeNewOP op)
        {
            
            if (ip.DriveTypeMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.DriveTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_DRIVE_TYPE> tmp = new List<TB_M_DRIVE_TYPE>();
            //whereCondition = " Where DRIVE_CODE = '" + ip.DriveTypeMaster.DRIVE_CODE + "'";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //if (tmp.Count > 0)
            //{
            //    op.returnValue = -2;
            //    op.returnMessage = "Duplicate Code Entry";
            //    return -1;
            //}

            List<TB_M_DRIVE_TYPE> tmp_Name = new List<TB_M_DRIVE_TYPE>();
            whereCondition = " Where DRIVE_NAME = '" + ip.DriveTypeMaster.DRIVE_NAME + "' AND PK_ID_PLANT = " + ip.DriveTypeMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Drive Type Name";
                return -1;
            }

            TB_M_DRIVE_TYPE newCode = new TB_M_DRIVE_TYPE();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "DRV";
            int number = 0;
            if(newCode.DRIVE_CODE != null)
            {
                number = Convert.ToInt32(newCode.DRIVE_CODE.Replace("DRV", ""));
            }
            
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_DRIVE_TYPE> tmpDriveType = new List<TB_M_DRIVE_TYPE>();
            ip.DriveTypeMaster.UPDATE_DATE = DateTime.Now;
            ip.DriveTypeMaster.CREATED_DATE = DateTime.Now;
            ip.DriveTypeMaster.IS_ACTIVE = true;
            ip.DriveTypeMaster.DRIVE_CODE = code;
            tmpDriveType.Add(ip.DriveTypeMaster);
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
