using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecConditionMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SpecConditionMaster
{
    public class PutSpecConditionNewBL : BusinessLogicBC
    {
        public PutSpecConditionNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new SpecCondition master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecConditionNew(ref PutSpecConditionNewIP ip, ref PutSpecConditionNewOP op)
        {

            string oTempFilePath = string.Empty;

            if (ip.specConditionMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.specConditionMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SPEC_CONDITION> tmp = new List<TB_M_SPEC_CONDITION>();
            whereCondition = " Where PK_ID_SPEC_CHECKITEM = " + ip.specConditionMaster.PK_ID_SPEC_CHECKITEM + " and SPEC_CONDITION = '" + ip.specConditionMaster.SPEC_CONDITION + "'";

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
                op.returnValue = -5;
                op.returnMessage = "Duplicate Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
            ip.specConditionMaster.PHOTO_PATH = "";
            ip.specConditionMaster.UPDATE_DATE = DateTime.Now;
            ip.specConditionMaster.CREATED_DATE = DateTime.Now;
            ip.specConditionMaster.IS_ACTIVE = true;
            tmpSpecCondition.Add(ip.specConditionMaster);

            rc = dbc.Save(ref errorMessage, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specConditionMaster = tmpSpecCondition[0];

            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                List<TB_M_SPEC_CONDITION> tmpSpecCondition1 = new List<TB_M_SPEC_CONDITION>();

                System.IO.FileInfo specFile = new System.IO.FileInfo( ip.SpecConImagePath + op.specConditionMaster.PK_ID + "_SpecCon" + ".jpg");
                // Check if file is there  
                if (!specFile.Exists)
                {
                    oTempFilePath = ip.SpecConImagePath + op.specConditionMaster.PK_ID + "_SpecCon" + ".jpg";
                    byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                    System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                }

                tmpSpecCondition1.Add(op.specConditionMaster);
                tmpSpecCondition1[0].PHOTO_PATH = ip.SpecConImagePath + op.specConditionMaster.PK_ID + "_SpecCon" + ".jpg";
                rc = dbc.Save(ref errorMessage, ref tmpSpecCondition1);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.specConditionMaster = tmpSpecCondition1[0];
            }

            //Adding a default spec Condition 'Out Of Spec'
            TB_M_SPEC_CHECKLIST_MASTER tbmSpecItemDetails = new TB_M_SPEC_CHECKLIST_MASTER();
            whereCondition = " Where PK_ID = " + ip.specConditionMaster.PK_ID_SPEC_CHECKITEM;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tbmSpecItemDetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tbmSpecItemDetails.GALC_FLAG == false && tbmSpecItemDetails.PART_SCAN_FLAG == false)
            {
                List<TB_M_SPEC_CONDITION> tmpDefaultCondition = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID_SPEC_CHECKITEM = " + ip.specConditionMaster.PK_ID_SPEC_CHECKITEM + " and SPEC_CONDITION = 'Out Of Spec'";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);

                if (tmp.Count == 0)
                {
                    tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();

                    TB_M_SPEC_CONDITION defaultConditionIP = new TB_M_SPEC_CONDITION();
                    defaultConditionIP.PK_ID_SPEC_CHECKITEM = ip.specConditionMaster.PK_ID_SPEC_CHECKITEM;
                    defaultConditionIP.PK_ID_PLANT = ip.specConditionMaster.PK_ID_PLANT;
                    //defaultConditionIP.PK_ID_DIVISION = ip.specConditionMaster.PK_ID_DIVISION;
                    defaultConditionIP.SPEC_CONDITION = "Out Of Spec";
                    defaultConditionIP.PHOTO_PATH = "";
                    defaultConditionIP.UPDATE_DATE = DateTime.Now;
                    defaultConditionIP.CREATED_DATE = DateTime.Now;
                    defaultConditionIP.CREATED_BY = ip.specConditionMaster.CREATED_BY;
                    defaultConditionIP.UPDATE_BY = ip.specConditionMaster.UPDATE_BY;
                    defaultConditionIP.IS_ACTIVE = true;
                    defaultConditionIP.STD_CONDITION_RANGE = ip.specConditionMaster.STD_CONDITION_RANGE;
                    defaultConditionIP.STD_COND_RANGE_1 = ip.specConditionMaster.STD_COND_RANGE_1;
                    defaultConditionIP.STD_COND_RANGE_2 = ip.specConditionMaster.STD_COND_RANGE_2;
                    defaultConditionIP.DISPLAY_SEQUENCE = 0;
                    tmpSpecCondition.Add(defaultConditionIP);

                    rc = dbc.Save(ref errorMessage, ref tmpSpecCondition);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<TB_M_SPEC_CONDITION> defaultSpecCondition = new List<TB_M_SPEC_CONDITION>();

                    oTempFilePath = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon" + ".jpg";
                    //byte[] defimgarr = System.IO.File.ReadAllBytes(ip.defaultSpecConImgLocation);
                    //System.IO.File.WriteAllBytes(oTempFilePath, defimgarr);

                    System.IO.FileInfo specFile = new System.IO.FileInfo(oTempFilePath);
                    // Check if file is there  
                    if (!specFile.Exists)
                    {
                        System.IO.File.Copy(ip.defaultSpecConImgLocation, oTempFilePath);
                    }

                    defaultSpecCondition.Add(tmpSpecCondition[0]);
                    defaultSpecCondition[0].PHOTO_PATH = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon" + ".jpg";
                    rc = dbc.Save(ref errorMessage, ref defaultSpecCondition);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }
            return rc;
        }
    }
}
