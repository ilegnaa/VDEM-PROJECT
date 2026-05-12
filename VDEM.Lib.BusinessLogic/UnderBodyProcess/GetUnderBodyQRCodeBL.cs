using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UnderBodyProcess;
using System.Collections.Generic;
using System.Linq;
using System;

namespace VDEM.Lib.BusinessLogic.UnderBodyProcess
{
    public class GetUnderBodyQRCodeBL : BusinessLogicBC
    {
        private int _P1_VEH_QRCodeStart;
        private int _P2_VEH_QRCodeStart;
        private int _P1_P2_VEH_QRCodeEnd;
        private int _P1_P2_VEH_BodyQRCodeEnd;
        private int _P1VehicleInfoCodeLength;
        private int _P1VehInfoKatashikiLength;
        public GetUnderBodyQRCodeBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public void Intialize(GetUnderBodyQRCodeIP ip)
        {
            _P1_VEH_QRCodeStart = ip.P1_VEH_QRCodeStart;
            _P2_VEH_QRCodeStart = ip.P2_VEH_QRCodeStart;
            _P1_P2_VEH_QRCodeEnd = ip.P1_P2_VEH_QRCodeEnd;
            _P1_P2_VEH_BodyQRCodeEnd = ip.P1_P2_VEH_BodyQRCodeEnd;
            _P1VehicleInfoCodeLength=ip.P1VehicleInfoCodeLength;
            _P1VehInfoKatashikiLength = ip.P1VehInfoKatashikiLength;
        }

        /// <summary>
        /// Business logic to fetch GetUnderBody QRCode
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing GetUnderBody QRCode</returns>
        public int GetUnderBodyQRCode(ref GetUnderBodyQRCodeIP ip, ref GetUnderBodyQRCodeOP op)
        {
            Intialize(ip);
            TB_M_UNDERBODY_PROCESS_VEHICLES tmpProcess = new TB_M_UNDERBODY_PROCESS_VEHICLES();
            whereCondition = "Where PROCESS_CODE = '" + ip.prsCd + "' and LINE_CODE = '" + ip.lineCd + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.vehicleData = tmpProcess;

            if (ip.rangeCd == 0)
            {
                op.selectedRange = "Range 0";
            }
            else if (ip.rangeCd == -1)
            {
                op.selectedRange = "Range -1";
            }
            else if (ip.rangeCd == -2)
            {
                op.selectedRange = "Range -2";
            }

            if (op.selectedRange == "Range 0" && op.vehicleData.NEXT_VEHICLE_INFO_CODE != null)
            {
                if (op.vehicleData.NEXT_VEHICLE_INFO_CODE.Length == _P1VehicleInfoCodeLength|| op.vehicleData.NEXT_VEHICLE_INFO_CODE.Length == _P1VehInfoKatashikiLength)
                {
                    op.VinNo = op.vehicleData.NEXT_VEHICLE_INFO_CODE.Substring(_P1_VEH_QRCodeStart, _P1_P2_VEH_QRCodeEnd);
                    op.BodyNo = op.vehicleData.NEXT_VEHICLE_INFO_CODE.Substring(0, _P1_P2_VEH_BodyQRCodeEnd);
                }
                else
                {
                    op.VinNo = op.vehicleData.NEXT_VEHICLE_INFO_CODE.Substring(_P2_VEH_QRCodeStart, _P1_P2_VEH_QRCodeEnd);
                    op.BodyNo = op.vehicleData.NEXT_VEHICLE_INFO_CODE.Substring(0, _P1_P2_VEH_BodyQRCodeEnd);
                }
               
            }
            else if (op.selectedRange == "Range -1" && op.vehicleData.VEHICLE_INFO_CODE!= null)
            {
                if (op.vehicleData.VEHICLE_INFO_CODE.Length == _P1VehicleInfoCodeLength || op.vehicleData.VEHICLE_INFO_CODE.Length == _P1VehInfoKatashikiLength)
                {
                    op.VinNo = op.vehicleData.VEHICLE_INFO_CODE.Substring(_P1_VEH_QRCodeStart, _P1_P2_VEH_QRCodeEnd);
                    op.BodyNo = op.vehicleData.VEHICLE_INFO_CODE.Substring(0, _P1_P2_VEH_BodyQRCodeEnd);
                }
                else
                {
                    op.VinNo = op.vehicleData.VEHICLE_INFO_CODE.Substring(_P2_VEH_QRCodeStart, _P1_P2_VEH_QRCodeEnd);
                    op.BodyNo = op.vehicleData.VEHICLE_INFO_CODE.Substring(0, _P1_P2_VEH_BodyQRCodeEnd);
                }
            }
            else if (op.selectedRange == "Range -2" && op.vehicleData.NEXT_1_VEHICLE_INFO_CODE!= null)
            {
                if (op.vehicleData.NEXT_1_VEHICLE_INFO_CODE.Length == _P1VehicleInfoCodeLength || op.vehicleData.NEXT_1_VEHICLE_INFO_CODE.Length == _P1VehInfoKatashikiLength)
                {
                    op.VinNo = op.vehicleData.NEXT_1_VEHICLE_INFO_CODE.Substring(_P1_VEH_QRCodeStart, _P1_P2_VEH_QRCodeEnd);
                    op.BodyNo = op.vehicleData.NEXT_1_VEHICLE_INFO_CODE.Substring(0, _P1_P2_VEH_BodyQRCodeEnd);
                }
                else
                {
                    op.VinNo = op.vehicleData.NEXT_1_VEHICLE_INFO_CODE.Substring(_P2_VEH_QRCodeStart, _P1_P2_VEH_QRCodeEnd);
                    op.BodyNo = op.vehicleData.NEXT_1_VEHICLE_INFO_CODE.Substring(0, _P1_P2_VEH_BodyQRCodeEnd);
                }
            }


            TB_R_VEHICLE tempVehile = new TB_R_VEHICLE();
            whereCondition = "Where VIN = '" + op.VinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tempVehile);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.AssyNo = tempVehile.ASSEMBLY_SEQ_NO.ToString();

            return rc;
        }
    }
}
