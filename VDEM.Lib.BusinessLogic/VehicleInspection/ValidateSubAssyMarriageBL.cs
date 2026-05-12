using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.BusinessLogic.VehicleInspection
{
    public class ValidateSubAssyMarriageBL:BusinessLogicBC
    {
        private int rc;
        private DBConnection dbc;

        public ValidateSubAssyMarriageBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int ValidateSubAssyMarriage(ref ValidateSubAssyMarriageIP ip, ref ValidateSubAssyMarriageOP op)
        {
            try
            {
                bool sfxcheck = false;
                bool colcheck = false;
                bool katcheck = false;
                string suffixVal = "";
                string colorVal = "";
                string kataVal = "";
                if (!string.IsNullOrWhiteSpace(ip.VIN) && !string.IsNullOrWhiteSpace(ip.subAssyPartNum) && !string.IsNullOrWhiteSpace(ip.ScannedQRCode))
                {
                    TB_R_VEHICLE tmpVehicle = new TB_R_VEHICLE();
                    TB_R_SUBASSEMBLY tmpSubAssy = new TB_R_SUBASSEMBLY();
                    whereCondition = "  WHERE VIN = '" + ip.VIN + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                    if (tmpVehicle == null || string.IsNullOrWhiteSpace(tmpVehicle.VIN))
                    {
                        op.returnValue = -1;
                        op.returnMessage = "VIN does not exist in VDEM";
                        return rc;

                    }
                    else
                    {
                        if(tmpVehicle.KAKU_STATUS == true)
                        {
                            op.returnValue = -1;
                            op.returnMessage = "Vehicke KAKU completed.No docking possible";
                            return rc;
                        }
                        else
                        {
                            if (!ip.IsTwoCharacterSuffix)
                            {
                                tmpVehicle.SUFFIX_CD = tmpVehicle.SUFFIX_CD + tmpVehicle.MANUAL_CD;
                            }
                        }
                    }

                    whereCondition = "  WHERE SUB_ASSEMBLY_PART_NUMBER = '" + ip.subAssyPartNum + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssy);
                    if(tmpSubAssy == null || string.IsNullOrWhiteSpace(tmpSubAssy.SUB_ASSEMBLY_PART_NUMBER)|| tmpSubAssy.PK_ID_SUB_ASSY_PART_MASTER != ip.partMasterId)
                    {   
                        op.returnValue = -1;
                        op.returnMessage = "SubAssy Part does not exist in VDEM -"+ip.subAssyPartNum;
                        return rc;
                    }
                    else if (Convert.ToString(tmpSubAssy.PK_ID_VEHICLE) != null && tmpSubAssy.PK_ID_VEHICLE > 0)
                    {
                        op.returnValue = -1;
                        whereCondition = "  WHERE PK_ID = " + tmpSubAssy.PK_ID_VEHICLE;
                        TB_R_VEHICLE tB_R_VEHICLE = new TB_R_VEHICLE();
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tB_R_VEHICLE);
                        op.returnMessage = "SubAssy Part already Docked with another VIN " + tB_R_VEHICLE.VIN;
                        return rc;

                    }
                    else
                    {
                        if (!ip.IsTwoCharacterSuffix)
                        {
                            tmpSubAssy.SUFFIX_CD = tmpSubAssy.SUFFIX_CD + tmpSubAssy.MANUAL_CD;
                        }
                        if (ip.ScannedQRCode != ip.subAssyPartNum)
                        {
                            TB_M_SUB_ASSEMBLY_PART_MASTER partmaster = new TB_M_SUB_ASSEMBLY_PART_MASTER();
                            whereCondition = "Where PK_ID=" + ip.partMasterId;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref partmaster);
                            if (rc < 0)
                            {
                                op.returnValue = -1;
                                op.returnMessage = "Sub Assy Part is empty";
                                return rc;
                            }
                            (sfxcheck, suffixVal) = CheckMisMatch(ip.ScannedQRCode, (int)partmaster.SUFFIX_FROM, (int)partmaster.SUFFIX_TO, tmpSubAssy.SUFFIX_CD);
                            (colcheck, colorVal) = ip.IsColorRequired ? CheckMisMatch(ip.ScannedQRCode, (int)partmaster.COLOR_FROM, (int)partmaster.COLOR_TO, tmpSubAssy.COLOR_CD) : (false, string.Empty);
                            (katcheck, kataVal) = CheckMisMatch(ip.ScannedQRCode, (int)partmaster.KATASHIKI_FROM, (int)partmaster.KATASHIKI_TO, tmpSubAssy.KATASHIKI_CD);
                        }
                    }
                    if((!string.IsNullOrWhiteSpace(tmpVehicle.MODEL_CD) && !string.IsNullOrWhiteSpace(tmpSubAssy.KATASHIKI_CD) && tmpVehicle.MODEL_CD != tmpSubAssy.KATASHIKI_CD) || katcheck)
                    {
                        op.returnValue = -1;
                        op.ISKatashikiMismatch = true;
                        op.returnMessage = "Scanned Part Katashiki Mismatch with Standard Value:"+ tmpVehicle.MODEL_CD+ " , ACT:"+ (katcheck ? kataVal : tmpSubAssy.KATASHIKI_CD);
                        return rc;
                    }
                    bool suffixMismatch = !string.IsNullOrWhiteSpace(tmpVehicle.SUFFIX_CD) &&!string.IsNullOrWhiteSpace(tmpSubAssy.SUFFIX_CD) && tmpVehicle.SUFFIX_CD != tmpSubAssy.SUFFIX_CD;

                    bool colorMismatch = ip.IsColorRequired && !string.IsNullOrWhiteSpace(tmpVehicle.COLOR_CD) &&!string.IsNullOrWhiteSpace(tmpSubAssy.COLOR_CD) &&tmpVehicle.COLOR_CD != tmpSubAssy.COLOR_CD;
                    if ((suffixMismatch && colorMismatch) || (sfxcheck && colcheck))
                    {
                        // retrning both col & sfx mismatch outputvalues as true.
                        op.returnValue = -1;
                        op.IsSuffixMismatch = true;
                        op.IsColorMismatch = true;
                        op.returnMessage = "Scanned Part Suffix & Color Mismatch with Standard Value:" + (tmpVehicle.SUFFIX_CD) + "/" + tmpVehicle.COLOR_CD + " , ACT:" + (sfxcheck && colcheck ? suffixVal + "/" + colorVal : tmpSubAssy.SUFFIX_CD + "/" + tmpSubAssy.COLOR_CD);
                    }
                    else if (suffixMismatch || sfxcheck)
                    {
                        op.returnValue = -1;
                        op.IsSuffixMismatch = true;
                        op.returnMessage = "Scanned Part Suffix Mismatch with Standard Value:" + (tmpVehicle.SUFFIX_CD) + " , ACT:" + (sfxcheck ? suffixVal : tmpSubAssy.SUFFIX_CD);
                    }
                    else if(colorMismatch || colcheck)
                    {
                        op.returnValue = -1;
                        op.IsColorMismatch = true;
                        op.returnMessage = "Scanned Part Color Mismatch with Standard Value:" + tmpVehicle.COLOR_CD + " , ACT:" +(colcheck?colorVal: tmpSubAssy.COLOR_CD);
                    }
                    return rc;
                }
                else
                {
                    op.returnValue = -2;
                    if (string.IsNullOrWhiteSpace(ip.VIN))
                    {
                        op.returnValue = -1;
                        op.returnMessage = "VIN is empty";
                    }
                    else
                    {
                        op.returnValue = -1;
                        op.returnMessage = "Sub Assy Part is empty";
                    }
                    return rc;
                }
            }
            catch(Exception ex)
            {
                rc = -1;
                op.returnValue = -1;
                op.returnMessage = ex.Message;
                return rc;
            }
        }
        private static (bool Ismatch,string value) CheckMisMatch(string input, int start, int end, string val)
        {
            if (string.IsNullOrEmpty(input))
                return (false, string.Empty);

            int startIndex = start - 1; 
            int length = end - start + 1;

            if (startIndex < 0 || length <= 0 || startIndex + length > input.Length)
                return (false, string.Empty);
            string extractedval = input.Substring(startIndex, length);
            return (!(extractedval == val), extractedval);
        }

    }
}
