using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TrialVehMaster;
using System.Collections.Generic;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.TrialVehMaster
{
    public class PutTrialVehListBL : BusinessLogicBC
    {
        public PutTrialVehListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to save list of trial vehicle data.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTrialVehList(ref PutTrialVehListIP ip,  ref PutTrialVehListOP op)
        {
            List<TB_R_TRIAL_VEH_MASTER> trialVehListMasterIp = new List<TB_R_TRIAL_VEH_MASTER>();
            trialVehListMasterIp = ip.TrialVehList;
            List<TB_R_TRIAL_VEH_MASTER> tmptrialVehListMaster = new List<TB_R_TRIAL_VEH_MASTER>();
            whereCondition = " Where PK_ID > 0 ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmptrialVehListMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_R_TRIAL_VEH_MASTER> trialVehList = new List<TB_R_TRIAL_VEH_MASTER>();
            for(int i=0; i<trialVehListMasterIp.Count; i++)
            {
                bool isPresent = false;
                isPresent = tmptrialVehListMaster.Any(x => x.VIN == trialVehListMasterIp[i].VIN);
                if(isPresent == true)
                {
                    continue;
                }
                else
                {
                    trialVehListMasterIp[i].UPDATED_DATE = DateTime.Now;
                    trialVehListMasterIp[i].CREATED_DATE = DateTime.Now;

                    trialVehList.Add(trialVehListMasterIp[i]);
                }
            //}
            //List<TB_R_TRIAL_VEH_MASTER> trialVehList1 = new List<TB_R_TRIAL_VEH_MASTER>();
            //for (int i = 0; i < trialVehListMasterIp.Count; i++)
            //{
            //    bool isPresent = trialVehList1.Any(x => x.VIN == trialVehListMasterIp[i].VIN);
            //    if (isPresent)
            //    {
            //        throw new Exception("Duplicate VIN entry found: " + trialVehListMasterIp[i].VIN);
            //    }
            //    else
            //    {
            //        trialVehListMasterIp[i].UPDATED_DATE = DateTime.Now;
            //        trialVehListMasterIp[i].CREATED_DATE = DateTime.Now;
            //        trialVehList1.Add(trialVehListMasterIp[i]);
            //    }
            }

            rc = dbc.Save(ref errorMessage, ref trialVehList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            //trialVehList = trialVehListMasterIp;
            return rc;
        }
    }
}
