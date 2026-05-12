using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SubAssemblyMaster;
using System.Collections.Generic;
using System;
using System.Data;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SubAssemblyMaster
{
    public class PutSubAssemblyEditBL : BusinessLogicBC
    {
        public PutSubAssemblyEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to edit a line master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSubAssemblyEdit(ref PutSubAssemblyEditIP ip, ref PutSubAssemblyEditOP op)
        {
            if (ip.SubAssemblyMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.SubAssemblyMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmpLine = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.SubAssemblyMaster.PK_ID.ToString();

            int rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpLine.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.SubAssemblyMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }


            if (ip.SubAssemblyMaster.SUB_ASSEMBLY_PART_NAME != tmpLine[0].SUB_ASSEMBLY_PART_NAME)
            {
                List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmp = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
                whereCondition = " WHERE " +
                 " PK_ID_PLANT = " + ip.SubAssemblyMaster.PK_ID_PLANT +
                 " AND SUB_ASSEMBLY_PART_NAME = '" + ip.SubAssemblyMaster.SUB_ASSEMBLY_PART_NAME + "'";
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
                    op.returnValue = -6;
                    op.returnMessage = "Duplicate Sub Assembly Part Name";
                    return -1;
                }
            }

            if (ip.SubAssemblyMaster.QRCODE_LENGTH != tmpLine[0].QRCODE_LENGTH)
            {
                List<TB_M_SUB_ASSEMBLY_PART_MASTER> tmp = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
                whereCondition = " Where IS_ACTIVE=1 AND PK_ID_LINE= " + ip.SubAssemblyMaster.PK_ID_LINE + " AND PK_ID_MODEL= " + ip.SubAssemblyMaster.PK_ID_MODEL + " and QRCODE_LENGTH = " + ip.SubAssemblyMaster.QRCODE_LENGTH + " AND PK_ID <> " + ip.SubAssemblyMaster.PK_ID;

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
                    op.returnValue = -7;
                    op.returnMessage = "Duplicate Sub Assembly Part QR Length";
                    return -1;
                }
            }
            if (string.IsNullOrEmpty(tmpLine[0].PHOTO_PATH))
            {
                tmpLine[0].PHOTO_PATH = "";
            }
            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                string oTempFilePath = string.Empty;
                oTempFilePath = ip.subAssemblyImagePath + tmpLine[0].PK_ID + "_SubAssembly" + ".jpg";
                if ((System.IO.File.Exists(oTempFilePath)))
                {
                    System.IO.File.Delete(tmpLine[0].PK_ID + "_SubAssembly" + ".jpg");
                }
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                tmpLine[0].PHOTO_PATH = oTempFilePath;
            }


            tmpLine[0].PK_ID_PLANT = ip.SubAssemblyMaster.PK_ID_PLANT;
            tmpLine[0].PK_ID_DIVISION = ip.SubAssemblyMaster.PK_ID_DIVISION;
            tmpLine[0].SUB_ASSEMBLY_PART_NAME = ip.SubAssemblyMaster.SUB_ASSEMBLY_PART_NAME;
            tmpLine[0].PK_ID_MODEL = ip.SubAssemblyMaster.PK_ID_MODEL;
            tmpLine[0].PK_ID_LINE_MASTER = ip.SubAssemblyMaster.PK_ID_LINE_MASTER;
            tmpLine[0].PK_ID_PROCESS_MASTER = ip.SubAssemblyMaster.PK_ID_PROCESS_MASTER;
            tmpLine[0].MARRIAGE_DISPLAY_ORDER = ip.SubAssemblyMaster.MARRIAGE_DISPLAY_ORDER;
            tmpLine[0].QR_CODE = ip.SubAssemblyMaster.QR_CODE;
            tmpLine[0].SUFFIX_FROM = ip.SubAssemblyMaster.SUFFIX_FROM;
            tmpLine[0].SUFFIX_TO = ip.SubAssemblyMaster.SUFFIX_TO;
            tmpLine[0].SUFFIX_LENGTH = ip.SubAssemblyMaster.SUFFIX_LENGTH;
            tmpLine[0].COLOR_FROM = ip.SubAssemblyMaster.COLOR_FROM;
            tmpLine[0].COLOR_TO = ip.SubAssemblyMaster.COLOR_TO;
            tmpLine[0].COLOR_LENGTH = ip.SubAssemblyMaster.COLOR_LENGTH;
            tmpLine[0].SUBASSPARTNO_FROM = ip.SubAssemblyMaster.SUBASSPARTNO_FROM;
            tmpLine[0].SUBASSPARTNO_TO = ip.SubAssemblyMaster.SUBASSPARTNO_TO;
            tmpLine[0].SUBASSPARTNO_LENGTH = ip.SubAssemblyMaster.SUBASSPARTNO_LENGTH;
            tmpLine[0].PK_ID_DEFECT_RESPONSIBILITY = ip.SubAssemblyMaster.PK_ID_DEFECT_RESPONSIBILITY;
            tmpLine[0].PK_ID_DEFECT_RANK = ip.SubAssemblyMaster.PK_ID_DEFECT_RANK;
            tmpLine[0].PK_ID_ABNORMAL_CONDITION = ip.SubAssemblyMaster.PK_ID_ABNORMAL_CONDITION;
            tmpLine[0].PK_ID_DEFECT_CATEGORY = ip.SubAssemblyMaster.PK_ID_DEFECT_CATEGORY;
            tmpLine[0].PK_ID_VEHICLE_ZONE = ip.SubAssemblyMaster.PK_ID_VEHICLE_ZONE;
            tmpLine[0].PK_ID_AREA_MAIN = ip.SubAssemblyMaster.PK_ID_AREA_MAIN;
            tmpLine[0].PK_ID_DEFECT_FEEDBACK_LINE = ip.SubAssemblyMaster.PK_ID_DEFECT_FEEDBACK_LINE;
            tmpLine[0].PK_ID_DEFECT_FEEDBACK_PROCESS_NAME = ip.SubAssemblyMaster.PK_ID_DEFECT_FEEDBACK_PROCESS_NAME;
            tmpLine[0].UPDATE_BY = ip.SubAssemblyMaster.UPDATE_BY;
            tmpLine[0].UPDATE_DATE = DateTime.Now;
            tmpLine[0].IS_ACTIVE = ip.SubAssemblyMaster.IS_ACTIVE;
            tmpLine[0].QRCODE_LENGTH = ip.SubAssemblyMaster.QRCODE_LENGTH;
            tmpLine[0].KATASHIKI_FROM = ip.SubAssemblyMaster.KATASHIKI_FROM;
            tmpLine[0].KATASHIKI_TO = ip.SubAssemblyMaster.KATASHIKI_TO;
            tmpLine[0].KATASHIKI_LENGTH = ip.SubAssemblyMaster.KATASHIKI_LENGTH;

            rc = dbc.Save(ref errorMessage, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.SubAssemblyMaster = tmpLine[0];

            List<TB_M_SUB_ASSEMBLY_SFX_MAP> tmpmap = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
            whereCondition = " Where PK_ID_SUB_ASSEMBLY = " + ip.SubAssemblyMaster.PK_ID;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpmap)
            {
                item.IS_ACTIVE = false;
                item.UPDATE_DATE = DateTime.Now;
            }

            rc = dbc.Save(ref errorMessage, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            var existingMapDict = tmpmap.ToDictionary(
                x => $"{x.PK_ID_SUB_ASSEMBLY}_{x.PK_ID_MANUAL}_{x.PK_ID_SUFFIX}",
                x => x
            );

            List<TB_M_SUB_ASSEMBLY_SFX_MAP> updatedExisting = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
            List<TB_M_SUB_ASSEMBLY_SFX_MAP> newSuffixes = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();

            foreach (var suffix in ip.ListOfSuffixesForMap)
            {
                string comboKey = $"{suffix.PK_ID_SUB_ASSEMBLY}_{suffix.PK_ID_MANUAL}_{suffix.PK_ID_SUFFIX}";

                if (existingMapDict.ContainsKey(comboKey))
                {
                    var existingRecord = existingMapDict[comboKey];
                    existingRecord.IS_ACTIVE = suffix.IS_ACTIVE != null ? suffix.IS_ACTIVE : true;
                    existingRecord.UPDATE_BY = suffix.UPDATE_BY;
                    existingRecord.UPDATE_DATE = DateTime.Now;

                    updatedExisting.Add(existingRecord);
                }
                else
                {
                    TB_M_SUB_ASSEMBLY_SFX_MAP newSuffixMap = new TB_M_SUB_ASSEMBLY_SFX_MAP
                    {
                        PK_ID_SUB_ASSEMBLY = suffix.PK_ID_SUB_ASSEMBLY,
                        PK_ID_MODEL = suffix.PK_ID_MODEL,
                        IS_ACTIVE = suffix.IS_ACTIVE != null ? suffix.IS_ACTIVE : true,
                        CREATED_BY = suffix.CREATED_BY,
                        CREATED_DATE = DateTime.Now,
                        UPDATE_BY = suffix.UPDATE_BY,
                        UPDATE_DATE = DateTime.Now,
                        PK_ID_SUFFIX = suffix.PK_ID_SUFFIX,
                        PK_ID_MANUAL = suffix.PK_ID_MANUAL
                    };

                    newSuffixes.Add(newSuffixMap);
                }
            }
            if (updatedExisting.Count > 0)
            {
                rc = dbc.Save(ref errorMessage, ref updatedExisting);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            if (newSuffixes.Count > 0)
            {
                rc = dbc.Save(ref errorMessage, ref newSuffixes);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            return rc;
        }
    }
}