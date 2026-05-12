using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SubAssemblyMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    public class PutSubAssemblyNewBL : BusinessLogicBC
    {
        public PutSubAssemblyNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new line.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>

        public int PutSubAssemblyNew(ref PutSubAssemblyNewIP ip, ref PutSubAssemblyNewOP op)
        {

            string oTempFilePath = string.Empty;

            if (ip.SubAssemblyMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.SubAssemblyMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }


            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmp_Name = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = " Where PK_ID_PLANT= " + ip.SubAssemblyMaster.PK_ID_PLANT + " and SUB_ASSEMBLY_PART_NAME = '" + ip.SubAssemblyMaster.SUB_ASSEMBLY_PART_NAME + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -6;
                op.returnMessage = "Duplicate Sub Assembly Part Name";
                return -1;
            }

            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpQRlength = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = " Where IS_ACTIVE=1 AND PK_ID_LINE= " + ip.SubAssemblyMaster.PK_ID_LINE + " and QRCODE_LENGTH = " + ip.SubAssemblyMaster.QRCODE_LENGTH;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpQRlength);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpQRlength.Count > 0)
            {
                op.returnValue = -7;
                op.returnMessage = "Duplicate Sub Assembly Part QR length";
                return -1;
            }
            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpLine = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            ip.SubAssemblyMaster.CREATED_DATE = DateTime.Now;
            ip.SubAssemblyMaster.UPDATE_DATE = DateTime.Now;
            ip.SubAssemblyMaster.PHOTO_PATH = "";
            tmpLine.Add(ip.SubAssemblyMaster);
            rc = dbc.Save(ref errorMessage, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.SubAssemblyMaster = tmpLine[0];

            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpArea1 = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();

                oTempFilePath = ip.subAssemblyImagePath + op.SubAssemblyMaster.PK_ID + "_SubAssembly" + ".jpg";
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

                tmpArea1.Add(op.SubAssemblyMaster);
                tmpArea1[0].PHOTO_PATH = ip.subAssemblyImagePath + op.SubAssemblyMaster.PK_ID + "_SubAssembly" + ".jpg";
                rc = dbc.Save(ref errorMessage, ref tmpArea1);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.SubAssemblyMaster = tmpArea1[0];
            }

            List<TB_M_SUB_ASSEMBLY_SFX_MAP> ListOfSuffixes = ip.ListOfSuffixesForMap;
            foreach (var SuffixMap in ListOfSuffixes)
            {
                TB_M_SUB_ASSEMBLY_SFX_MAP tmpSubSuffixMap = new TB_M_SUB_ASSEMBLY_SFX_MAP();
                tmpSubSuffixMap.PK_ID_SUB_ASSEMBLY = op.SubAssemblyMaster.PK_ID;
                tmpSubSuffixMap.PK_ID_MODEL = SuffixMap.PK_ID_MODEL;
                tmpSubSuffixMap.IS_ACTIVE = SuffixMap.IS_ACTIVE;
                tmpSubSuffixMap.CREATED_BY = SuffixMap.CREATED_BY;
                tmpSubSuffixMap.CREATED_DATE = DateTime.Now;
                tmpSubSuffixMap.UPDATE_BY = SuffixMap.UPDATE_BY;
                tmpSubSuffixMap.UPDATE_DATE = DateTime.Now;
                tmpSubSuffixMap.PK_ID_SUFFIX = SuffixMap.PK_ID_SUFFIX;
                tmpSubSuffixMap.PK_ID_MANUAL = SuffixMap.PK_ID_MANUAL;
                int rc = dbc.Save(ref errorMessage, ref tmpSubSuffixMap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.SubAssemblySuffixMap = tmpSubSuffixMap;
            }
            return rc;
        }
    }
}