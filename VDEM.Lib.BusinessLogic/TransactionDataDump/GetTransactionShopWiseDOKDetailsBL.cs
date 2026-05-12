using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionDataDump;

namespace VDEM.Lib.BusinessLogic.TransactionDataDump
{
    public class GetTransactionShopWiseDOKDetailsBL : BusinessLogicBC
    {

        private  int _ppoInspectionValue;
        private  int _finalInspectionValue;
        private  int _repairOfflineId;
        private  int _kakuInspectionValue;
        private  int _csInspectionValue;
        private string _startTime;
        private string _endTime;
        public GetTransactionShopWiseDOKDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
          
        }
        public void Initialize(GetTransactionShopWiseDOKDetailsIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }

        /// <summary>
        /// Business logic to fetch transaction data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing transaction data</returns>
        public int GetTransactionShopWiseDOKDetails(ref GetTransactionShopWiseDOKDetailsIP ip, ref GetTransactionShopWiseDOKDetailsOP op)
        {
            Initialize(ip);
            VehicleCounts otemp = new VehicleCounts();
            otemp.Date = DateTime.Now;
            otemp.freshVehicleInspected = 10;
            otemp.N0Nos = 15;
            otemp.R0Nos = 20;
            otemp.vehicleInspected = 25;

            VehicleCounts otemp1 = new VehicleCounts();
            otemp1.Date = DateTime.Now;
            otemp1.freshVehicleInspected = 10;
            otemp1.N0Nos = 15;
            otemp1.R0Nos = 20;
            otemp1.vehicleInspected = 25;

            op.VehicleCounts.Add(otemp);
            op.VehicleCounts.Add(otemp1);

            return 0;
        }
    }
}
