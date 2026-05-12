using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecConditionMaster;
using System.Collections.Generic;
using System.Linq;
using System;

namespace VDEM.Lib.BusinessLogic.SpecConditionMaster
{
    public class GetSpecConditionListBL : BusinessLogicBC
    {
        public GetSpecConditionListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCondition master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCondition master data</returns>
        public int GetSpecConditionList(ref GetSpecConditionListIP ip, ref GetSpecConditionListOP op)
        {
            
            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
            whereCondition = " Where PK_ID_SPEC_CHECKITEM = " + ip.specPkId + " order by CASE WHEN SPEC_CONDITION = 'Out Of Spec' THEN 1 ELSE 0 END, DISPLAY_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            bool result = tmpSpecCondition.Any(x => x.DISPLAY_SEQUENCE != 0);

            if (!result)
            {
                var isNoneoftheabove = tmpSpecCondition.Any(x => x.SPEC_CONDITION == "Out Of Spec");
                if (isNoneoftheabove) 
                {
                    var item = tmpSpecCondition.Where(x => x.SPEC_CONDITION == "Out Of Spec").ToList();
                    tmpSpecCondition.RemoveAll (x => x.SPEC_CONDITION == "Out Of Spec");
                    tmpSpecCondition.Add(item[0]);
                }
            }

            op.specConditionMaster = tmpSpecCondition;
            op.SpecCondIm = new List<SpecCondImageInfo>();
            foreach (var tmpSpecCon in tmpSpecCondition)
            {
                if (!string.IsNullOrWhiteSpace(tmpSpecCon.PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpSpecCon.PHOTO_PATH);

                    

                    if (System.IO.File.Exists(tmpSpecCon.PHOTO_PATH))

                    {
                        byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpSpecCon.PHOTO_PATH);
                        var specConImageObj = new SpecCondImageInfo 
                        {
                            SpecId = (int)tmpSpecCon.PK_ID,
                            specConImage = Convert.ToBase64String(filebyteArr)
                        };

                        op.SpecCondIm.Add(specConImageObj); 
                    }

                }
            }
            List<TB_M_DEFECT_CATAGORY_MASTER> tmpDefectCategory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DEFECT_CATAGORY_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectCategoryMaster = tmpDefectCategory;

            List<TB_M_ABNORMAL_CONDITION> tmpAbnormal = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where PK_ID > 0 order by ABNORMAL_CONDITION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormal);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalConditionMaster = tmpAbnormal;

            return rc;
        }
    }
}
