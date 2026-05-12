using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UserMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.UserMaster
{
    public class PutUserListBL : BusinessLogicBC
    {
        public PutUserListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a list of users
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutUserList(ref PutUserListIP ip, ref PutUserListOP op)
        {

            List<TB_M_USER_MASTER> tmpUserList = new List<TB_M_USER_MASTER>();
            for (int i = 0; i < ip.userMaster.Count; i++)
            {
                ip.userMaster[i].UPDATE_DATE = DateTime.Now;
                ip.userMaster[i].CREATED_DATE = DateTime.Now;
                ip.userMaster[i].IS_ACTIVE = true;
            }
            tmpUserList = ip.userMaster;

            rc = dbc.Save(ref errorMessage, ref tmpUserList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.userMaster = tmpUserList;

            //List<TB_M_INSP_CHECKITEM> tmpInspCheck = new List<TB_M_INSP_CHECKITEM>();

            //oTempFilePath = ip.applicationPath + ip.checkItemImagePath + op.inspCheckItemMaster.PK_ID + ".jpg";
            //byte[] imgarr = Convert.FromBase64String(ip.photoFile);
            //System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

            //tmpInspCheck.Add(op.inspCheckItemMaster);
            //tmpInspCheck[0].PHOTO_PATH = ip.checkItemImagePath +  op.inspCheckItemMaster.PK_ID + ".jpg";
            //rc = dbc.Save(ref errorMessage, ref tmpInspCheck);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //op.inspCheckItemMaster = tmpInspCheck[0];

            return rc;
        }
    }
}
