using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using System;
using VDEM.Lib.BusinessLogic.Report;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetTransactionWebMasterBL : BusinessLogicBC
    {
        public GetTransactionWebMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetTransactionWebMaster(ref GetTransactionWebMasterIP ip, ref GetTransactionWebMasterOP op)
        {
            
            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            decimal Plantid = 0;
            if (!ip.fromInlinneRepair)
            {
                decimal lineId = Convert.ToDecimal(ip.lineId);
                Plantid = tmpLine.Where(x => x.PK_ID == lineId).FirstOrDefault().PK_ID_PLANT;
            }
            else {
                Plantid = ip.PlantId;
            }
            op.lineMaster = tmpLine;
            if (ip.fromInlinneRepair)
            {
                if (ip.PK_ID_VEH_DEFECT != 0)
                {
                    List<TB_R_VEH_DEFECT_H> tmpdefect = new List<TB_R_VEH_DEFECT_H>();
                    whereCondition = "Where PK_ID=" + ip.PK_ID_VEH_DEFECT;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefect);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpdefect[0].DECLARATION_TYPE == 1 || tmpdefect[0].DECLARATION_TYPE == 2)
                    {
                        tmpdefect[0].DEFECT_DESCRIPTION = tmpdefect[0].INSPECTION_CHECK_ITEM + " - " + tmpdefect[0].ABNORMILITY_CONDITION;
                    }

                    if (!string.IsNullOrWhiteSpace(tmpdefect[0].DEFECT_PHOTO_PATH))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpdefect[0].DEFECT_PHOTO_PATH);

                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpdefect[0].DEFECT_PHOTO_PATH);
                            tmpdefect[0].DEFECT_PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                        }
                    }
                    op.tmpdefect = tmpdefect;
                    if (tmpdefect[0].DECLARATION_TYPE == 2)
                    {
                        List<TB_M_SPEC_CHECKLIST_MAPPING> tmpspecmap = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                        whereCondition = "Where PK_ID>0 AND PK_ID=" + tmpdefect[0].PK_ID_SPEC_CHECK_ITEM_MAP;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpspecmap);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        List<TB_M_SPEC_CONDITION> speccond = new List<TB_M_SPEC_CONDITION>();
                        if (tmpspecmap.Count != 0)
                        {
                            whereCondition = "Where PK_ID=" + tmpspecmap[0].PK_ID_STANDARD_SPEC;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref speccond);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            op.STANDARD_CONDITION = speccond[0].SPEC_CONDITION;
                            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                            whereCondition = "where SPEC_CHECK_ITEM_NAME='" + tmpdefect[0].INSPECTION_CHECK_ITEM + "' and PK_ID_DIVISION=" + tmpdefect[0].PK_ID_DIVISION;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            op.specItemMaster = tmpSpecItem;

                            StandardCondition tmpstd = new StandardCondition();
                            tmpstd.specConId = tmpspecmap[0].PK_ID;
                            tmpstd.specConName = speccond.Single(x => x.PK_ID == tmpspecmap[0].PK_ID_STANDARD_SPEC).SPEC_CONDITION;
                            tmpstd.specConPhoto = speccond.Single(x => x.PK_ID == tmpspecmap[0].PK_ID_STANDARD_SPEC).PHOTO_PATH;
                            System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpstd.specConPhoto);
                            if (syncFile.Exists)
                            {
                                byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpstd.specConPhoto);
                                tmpstd.specConPhoto = Convert.ToBase64String(filebyteArr);
                            }
                            op.standardCondition.Add(tmpstd);
                        }
                    }
                    if (ip.IsSubAssy)
                    {
                        TB_R_SUBASSEMBLY subassy = new TB_R_SUBASSEMBLY();
                        whereCondition = "where PK_ID=" + tmpdefect[0].PK_ID_SUBASSEMBLY;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref subassy);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        op.subassymaster = subassy;
                    }
                    if (tmpdefect[0].PK_ID_VEHICLE != 0)
                    {
                        TB_R_VEHICLE vehicle = new TB_R_VEHICLE();
                        whereCondition = "where PK_ID=" + tmpdefect[0].PK_ID_VEHICLE;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref vehicle);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        op.vehicledetail = vehicle;
                    }
                    if (tmpdefect[0].DECLARATION_TYPE == 9)
                    {
                        List<TB_M_SUB_ASSEMBLY_PART_MASTER> subAssemblyPart = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
                        whereCondition = "Where PK_ID ="+ tmpdefect[0].PK_ID_SUB_ASSY_PART;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref subAssemblyPart);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        op.subassydetail = subAssemblyPart;

                    }
                }
            }            
            List<TB_M_DIVISION_MASTER> tmpdiv = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "Where PK_ID>0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdiv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpdiv;
            List<TB_M_LINE_PITCH_MASTER> linepitchmaster = new List<TB_M_LINE_PITCH_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1 AND PK_ID_PLANT="+ Plantid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref linepitchmaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.LinepitchData = linepitchmaster;
            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PROCESS_CODE asc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;
            if (ip.vehiclePkId != 0)
            {
                List<VW_R_VEHICLE> vehicleKat = new List<VW_R_VEHICLE>();
                whereCondition = "where PK_ID=" + ip.vehiclePkId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref vehicleKat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var Kat = vehicleKat[0].MODEL_CD;
                if (Kat.Contains("-"))
                {
                    Kat= Kat.Replace("-", "");
                }

                List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                whereCondition = "where KATASHIKI_CD='" + Kat + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpkat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                decimal KatPKID = tmpkat.Count>0 ? tmpkat[0].PK_ID : 0;

                TB_M_SUFFIX_MASTER tmpSuffix = new TB_M_SUFFIX_MASTER();
                if (Kat != "")
                {
                    whereCondition = " Where VEHICLE_SUFFIX_CODE = '" + ip.suffixcode + "' AND PK_ID_KATASHIKI = " + KatPKID;
                }
                else
                {
                    whereCondition = " Where VEHICLE_SUFFIX_CODE = '" + ip.suffixcode + "' ORDER BY PK_ID ASC";
                }
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.suffixId = tmpSuffix.PK_ID;

                TB_M_MANUAL_SFX_MAP tmpManual = new TB_M_MANUAL_SFX_MAP();
                whereCondition = " Where VEHICLE_MANUAL_CODE = '" + ip.manualcode + "' and PK_ID_SUFFIX = " + tmpSuffix.PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManual);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.manualId = tmpManual.PK_ID;

                TB_M_MODEL_COLOR tmpColor = new TB_M_MODEL_COLOR();
                whereCondition = " Where PK_ID_SUFFIX = '"+ tmpSuffix.PK_ID + "' and VEHICLE_COLOR_CODE = '" + ip.colorcode + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColor);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.colorId = tmpColor.PK_ID;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmpResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.respMaster = tmpResp;

            List<TB_M_DEFECT_RANK_MASTER> tmpRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.rankMaster = tmpRank;

            List<TB_M_DEFECT_CATAGORY_MASTER> tmpCategory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 AND PK_ID_PLANT="+ Plantid + " order by DEFECT_CATAGORY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.categoryMaster = tmpCategory;

            List<TB_M_AREA_MAIN> tmpArea = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 AND PK_ID_PLANT="+ Plantid + " order by AREA_MAIN_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMaster = tmpArea;

            return rc;
        }
    }
}
