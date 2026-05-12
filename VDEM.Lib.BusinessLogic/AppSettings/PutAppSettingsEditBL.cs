using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using System;
using System.Data;
using VDEM.Lib.Interface.AppSettings;

namespace VDEM.Lib.BusinessLogic.AppSettings
{
    public class PutAppSettingsEditBL : BusinessLogicBC
    {
        public PutAppSettingsEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int PutTransactionCodeEdit(ref PutAppSettingsEditIP ip, ref PutAppSettingsEditOP op)
        {
            List<TB_M_APP_SETTINGS> tmpApp = new List<TB_M_APP_SETTINGS>();
            whereCondition = "WHERE PK_ID_DIVISION = " + ip.appSettingsMaster.PK_ID_DIVISION.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpApp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpApp.Count != 1)
            {
                ip.appSettingsMaster.TRANS_CODE = ip.appSettingsMaster.TRANS_CODE ?? "0"; 
                tmpApp.Add(ip.appSettingsMaster);

                rc = dbc.Save(ref errorMessage, ref tmpApp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.appSettingsMaster = tmpApp[0];
                return rc;
            }
            if (ip.appSettingsMaster.TRANS_CODE != null && ip.appSettingsMaster.TRANS_CODE != "")
            {
                tmpApp[0].TRANS_CODE = ip.appSettingsMaster.TRANS_CODE;
            }
            if (ip.appSettingsMaster.BCP_CODE != null && ip.appSettingsMaster.BCP_CODE != "")
            {
                tmpApp[0].BCP_CODE = ip.appSettingsMaster.BCP_CODE;
            }
            if (ip.appSettingsMaster.EMAIL != null && ip.appSettingsMaster.EMAIL != "")
            {
                tmpApp[0].EMAIL = ip.appSettingsMaster.EMAIL;
            }

            if (ip.appSettingsMaster.SCHEDULE_CODE != null && ip.appSettingsMaster.SCHEDULE_CODE != "")
            {
                tmpApp[0].SCHEDULE_CODE = ip.appSettingsMaster.SCHEDULE_CODE;
            }

            rc = dbc.Save(ref errorMessage, ref tmpApp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}
