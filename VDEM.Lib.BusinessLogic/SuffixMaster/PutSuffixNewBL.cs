using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SuffixMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    public class PutSuffixNewBL : BusinessLogicBC
    {
        public PutSuffixNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSuffixNew(ref PutSuffixNewIP ip, ref PutSuffixNewOP op)
        {
            
            if (ip.suffixMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.suffixMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SUFFIX_MASTER> tmp = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where VEHICLE_SUFFIX_CODE = '" + ip.suffixMaster.VEHICLE_SUFFIX_CODE + "' AND PK_ID_MODEL= '" + ip.suffixMaster.PK_ID_MODEL + "'";//  AND PK_ID_KATASHIKI= '" + ip.suffixMaster.PK_ID_KATASHIKI + "'
            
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

            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            ip.suffixMaster.UPDATE_DATE = DateTime.Now;
            ip.suffixMaster.CREATED_DATE = DateTime.Now;
            ip.suffixMaster.IS_ACTIVE = true;
            ip.suffixMaster.VEHICLE_SUFFIX_QR_CODE = "";
            tmpSuffix.Add(ip.suffixMaster);

            rc = dbc.Save(ref errorMessage, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.suffixMaster = tmpSuffix[0];


            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
             
            TB_M_MODEL_COLOR modelColor1 = new TB_M_MODEL_COLOR
            {
                PK_ID_PLANT = op.suffixMaster.PK_ID_PLANT,
                PK_ID_MODEL = op.suffixMaster.PK_ID_MODEL,
                PK_ID_KATASHIKI = op.suffixMaster.PK_ID_KATASHIKI,

                PK_ID_SUFFIX = op.suffixMaster.PK_ID,
                VEHICLE_COLOR_CODE = "NO COLOR",
                IS_ACTIVE = op.suffixMaster.IS_ACTIVE,

                CREATED_BY = "TKM00545",
                CREATED_DATE = DateTime.Now,
                UPDATE_BY = "TKM00545",
                UPDATE_DATE = DateTime.Now

            };
             
            tmpModelColor.Add(modelColor1);

            rc = dbc.Save(ref errorMessage, ref tmpModelColor);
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
