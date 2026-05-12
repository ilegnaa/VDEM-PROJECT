using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefinedHenkathenMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DefinedHenkathenMaster
{
    public class PutDefinedHenkathenNewBL : BusinessLogicBC
    {
        public PutDefinedHenkathenNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Defined Henkathen master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefinedHenkathenNew(ref PutDefinedHenkathenNewIP ip, ref PutDefinedHenkathenNewOP op)
        {
            string oTempFilePath = string.Empty;
            
            if (ip.definedHenkathenMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.definedHenkathenMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DEFINED_HENKATHEN> tmp = new List<TB_M_DEFINED_HENKATHEN>();
            whereCondition = " Where DEFINED_HENKATHEN_NAME = '" + ip.definedHenkathenMaster.DEFINED_HENKATHEN_NAME + "' and PK_ID_DIVISION = " + ip.definedHenkathenMaster.PK_ID_DIVISION ;
            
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
                op.returnMessage = "Duplicate Defined Henkathen Entry";
                return -1;
            }

            List<TB_M_DEFINED_HENKATHEN> tmpDefinedHenkathen = new List<TB_M_DEFINED_HENKATHEN>();
            ip.definedHenkathenMaster.PHOTO_PATH = "";
            //ip.definedHenkathenMaster.UPDATE_DATE = DateTime.Now;
            ip.definedHenkathenMaster.CREATED_DATE = DateTime.Now;
            ip.definedHenkathenMaster.IS_ACTIVE = true;

            tmpDefinedHenkathen.Add(ip.definedHenkathenMaster);
            log.Info("SavingObject :  " + Serialize(tmpDefinedHenkathen));
            rc = dbc.Save(ref errorMessage, ref tmpDefinedHenkathen);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.definedHenkathenMaster = tmpDefinedHenkathen[0];

            if (!string.IsNullOrEmpty(ip.photoFile)) 
            {
                List<TB_M_DEFINED_HENKATHEN> tmpDefinedHenkathen1 = new List<TB_M_DEFINED_HENKATHEN>();

                oTempFilePath = ip.definedHenkathenImagePath + op.definedHenkathenMaster.PK_ID + ".jpg";
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

                tmpDefinedHenkathen1.Add(op.definedHenkathenMaster);
                tmpDefinedHenkathen1[0].PHOTO_PATH = ip.definedHenkathenImagePath + op.definedHenkathenMaster.PK_ID + ".jpg";
                rc = dbc.Save(ref errorMessage, ref tmpDefinedHenkathen1);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.definedHenkathenMaster = tmpDefinedHenkathen1[0];
            }

            return rc;
        }
    }
}
