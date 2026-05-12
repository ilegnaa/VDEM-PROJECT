using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefinedHenkathenMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DefinedHenkathenMaster
{
    public class PutDefinedHenkathenEditBL : BusinessLogicBC
    {
        public PutDefinedHenkathenEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefinedHenkathenEdit(ref PutDefinedHenkathenEditIP ip, ref PutDefinedHenkathenEditOP op)
        {
            
            if (ip.definedHenkathenMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.definedHenkathenMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DEFINED_HENKATHEN> tmpDefinedHenkathen = new List<TB_M_DEFINED_HENKATHEN>();
            whereCondition = "WHERE PK_ID = " + ip.definedHenkathenMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefinedHenkathen);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefinedHenkathen[0].IS_ACTIVE != ip.definedHenkathenMaster.IS_ACTIVE)
            {
                if (ip.definedHenkathenMaster.IS_ACTIVE == false)
                {
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpHenkatenDetails from TB_R_HENKATEN_DETAILS where PK_ID_DEFINED_HENKATHEN = " + ip.definedHenkathenMaster.PK_ID);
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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpHenkatenDetails"]) > 0)
                        {
                            op.returnMessage = "This defined henakten is referenced to henkaten declaration";
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }

            if (ip.definedHenkathenMaster.DEFINED_HENKATHEN_NAME != tmpDefinedHenkathen[0].DEFINED_HENKATHEN_NAME)
            {
                List<TB_M_DEFINED_HENKATHEN> tmp = new List<TB_M_DEFINED_HENKATHEN>();
                whereCondition = " Where DEFINED_HENKATHEN_NAME = '" + ip.definedHenkathenMaster.DEFINED_HENKATHEN_NAME + "' and PK_ID_DIVISION = " + ip.definedHenkathenMaster.PK_ID_DIVISION;
                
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


            if (string.IsNullOrEmpty(tmpDefinedHenkathen[0].PHOTO_PATH))
            {
                tmpDefinedHenkathen[0].PHOTO_PATH = "";
            }
            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                string oTempFilePath = string.Empty;
                oTempFilePath = ip.definedHenkathenImagePath + tmpDefinedHenkathen[0].PK_ID + ".jpg";
                if ((System.IO.File.Exists(oTempFilePath)))
                {
                    System.IO.File.Delete(tmpDefinedHenkathen[0].PK_ID + ".jpg");
                }
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
            }
            tmpDefinedHenkathen[0].PK_ID_PLANT = ip.definedHenkathenMaster.PK_ID_PLANT;
            tmpDefinedHenkathen[0].PK_ID_DIVISION = ip.definedHenkathenMaster.PK_ID_DIVISION;
            tmpDefinedHenkathen[0].DEFINED_HENKATHEN_NAME = ip.definedHenkathenMaster.DEFINED_HENKATHEN_NAME;
            tmpDefinedHenkathen[0].PK_ID_HENKATHEN_CONDITION = ip.definedHenkathenMaster.PK_ID_HENKATHEN_CONDITION;
            tmpDefinedHenkathen[0].HENKATHEN_DESCRIPTION = ip.definedHenkathenMaster.HENKATHEN_DESCRIPTION;
            tmpDefinedHenkathen[0].IS_ACTIVE = ip.definedHenkathenMaster.IS_ACTIVE;
            tmpDefinedHenkathen[0].UPDATE_BY = ip.definedHenkathenMaster.UPDATE_BY;
            tmpDefinedHenkathen[0].UPDATE_DATE = DateTime.Now;
            tmpDefinedHenkathen[0].IS_MOBILE_STATUS = ip.definedHenkathenMaster.IS_MOBILE_STATUS;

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

            return rc;
        }
    }
}
