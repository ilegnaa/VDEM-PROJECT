using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Interface.VehicleDefectList;

namespace VDEM.Lib.Interface.RealTimeReports
{
    [DataContract]
    public class GetRealTimeReportsDataOP : OutputDto
    {
        [DataMember]
        public List<RANK_WISE> RankData { get; set; }

        [DataMember]
        public List<PITCH_WISE> PitchData { get; set; }

        [DataMember]
        public List<SHOP_WISE> ShopData { get; set; }

        [DataMember]
        public List<RANK_SHOP_WISE> RankShop { get; set; }

        [DataMember]
        public List<RANK_SHOP_WISE_GROUPED> RankShopData { get; set; }

        [DataMember]
        public List<LINE_WISE_INFO> LineWiseData { get; set; }

        [DataMember]
        public List<RANK_AND_QTR_WISE> RankQtrData { get; set; }

        [DataMember]
        public VEHICLE_SUMMARY VehicleData { get; set; }

        [DataMember]
        public VEHICLE_SUMMARY_PLANT VehicleDataPlant { get; set; }

        [DataMember]
        public VEHICLE_SUMMARY_OFFLINE VehicleDataOffline { get; set; }

        [DataMember]
        public VEHICLE_OFFLINE_SUMMARY VehicleOfflineData { get; set; }

        [DataMember]
        public VEHICLE_DEFECT_SUMMARY VehicleDefectData { get; set; }

        [DataMember]
        public string LineName { get; set; }

        public GetRealTimeReportsDataOP()
        {
            RankData = new List<RANK_WISE>();
            PitchData = new List<PITCH_WISE>();
            ShopData = new List<SHOP_WISE>();
            RankShop = new List<RANK_SHOP_WISE>();
            RankShopData = new List<RANK_SHOP_WISE_GROUPED>();
            LineWiseData = new List<LINE_WISE_INFO>();
            VehicleData = new VEHICLE_SUMMARY();
            VehicleOfflineData = new VEHICLE_OFFLINE_SUMMARY();
            VehicleDefectData = new VEHICLE_DEFECT_SUMMARY();
            LineName = string.Empty;
            VehicleDataPlant = new VEHICLE_SUMMARY_PLANT();
            VehicleDataOffline = new VEHICLE_SUMMARY_OFFLINE();
            RankQtrData = new List<RANK_AND_QTR_WISE>();
        }
    }

    ///Line Wise
    public class RANK_WISE
    {
        public string PK_ID { get; set; }
        public string DEFECT_RANK_NAME { get; set; }
        public string DISPLAY_SEQUENCE { get; set; }
        public string DEFECTS_COUNT { get; set; }
        public string INSPECTION_DEFECTS { get; set; }
        public string DECLARATION_DEFECTS { get; set; }
        public string ONLINE_DEFECTS { get; set; }
        public string OFFLINE_DEFECTS { get; set; }

        public RANK_WISE()
        {
            PK_ID = string.Empty;
            DEFECT_RANK_NAME = string.Empty;
            DISPLAY_SEQUENCE = string.Empty;
            DEFECTS_COUNT = string.Empty;
            INSPECTION_DEFECTS = string.Empty;
            DECLARATION_DEFECTS = string.Empty;
            ONLINE_DEFECTS = string.Empty;
            OFFLINE_DEFECTS = string.Empty;
        }
    }
    public class PITCH_WISE
    {
        public string PITCH_NAME { get; set; }
        public string LINE_INSPECTION_DEFECTS_COUNT { get; set; }
        public string RE_LINE_INSPECTION_DEFECTS_COUNT { get; set; }
        public string RE_LINE_INSPECTION_VEH_COUNT { get; set; }
        public string PENDING_DEFECTS { get; set; }

        public PITCH_WISE()
        {
            PITCH_NAME = string.Empty;
            LINE_INSPECTION_DEFECTS_COUNT = string.Empty;
            RE_LINE_INSPECTION_DEFECTS_COUNT = string.Empty;
            RE_LINE_INSPECTION_VEH_COUNT = string.Empty;
            PENDING_DEFECTS = string.Empty;
        }
    }
    public class SHOP_WISE
    {
        public string PK_ID { get; set; }
        public string DEFECT_RESP_SHOP_NAME { get; set; }
        public string DISPLAY_SEQUENCE { get; set; }
        public string DEFECTS_COUNT { get; set; }
        public string INSPECTION_DEFECTS { get; set; }
        public string DECLARATION_DEFECTS { get; set; }
        public string ONLINE_DEFECTS { get; set; }
        public string OFFLINE_DEFECTS { get; set; }
        public string OFFLINE_VEHICLES_COUNT { get; set; }
        public string DOK_PERCENT { get; set; }
        public List<string> DEFECT_RANK_NAME { get; set; }
        public List<string> VALUE { get; set; }
        public SHOP_WISE()
        {
            PK_ID = string.Empty;
            DEFECT_RESP_SHOP_NAME = string.Empty;
            DISPLAY_SEQUENCE = string.Empty;
            DEFECTS_COUNT = string.Empty;
            INSPECTION_DEFECTS = string.Empty;
            DECLARATION_DEFECTS = string.Empty;
            ONLINE_DEFECTS = string.Empty;
            OFFLINE_DEFECTS = string.Empty;
            OFFLINE_VEHICLES_COUNT = string.Empty;
            DOK_PERCENT = string.Empty;
            VALUE = new List<string>();
            DEFECT_RANK_NAME = new List<string>();
        }
    }
    public class RANK_SHOP_WISE
    {
        public string DISPLAY_SEQUENCE { get; set; }
        public string DEFECT_RESP_SHOP_NAME { get; set; }
        public string DEFECT_RANK_NAME { get; set; }
        public string CONFIRMED_COUNT { get; set; }
        public string RANK_ORDER { get; set; }
        public string VALUE { get; set; }
        public RANK_SHOP_WISE()
        {
            DISPLAY_SEQUENCE = string.Empty;
            DEFECT_RESP_SHOP_NAME = string.Empty;
            DEFECT_RANK_NAME = string.Empty;
            CONFIRMED_COUNT = string.Empty;
            RANK_ORDER = string.Empty;
            VALUE = string.Empty;
        }
    }
    public class RANK_SHOP_WISE_GROUPED
    {
        public string DEFECT_RESP_SHOP_NAME { get; set; }
        public List<string> DEFECT_RANK_NAME { get; set; }
        public List<string> VALUE { get; set; }
        public RANK_SHOP_WISE_GROUPED()
        {
            DEFECT_RESP_SHOP_NAME = string.Empty;
            DEFECT_RANK_NAME = new List<string>();
            VALUE = new List<string>();
        }
    }
    public class VEHICLE_SUMMARY
    {
        public string TOTAL_VEHICLES { get; set; }
        public string TOTAL_INSPECTION { get; set; }
        public string RE_INSPECTION_PERCENT { get; set; }
        public string FRESH_VEH { get; set; }
        public string FRESH_VEH_INSPECTION { get; set; }
        public string FRESH_VEH_RE_INSPECTION_PERCENT { get; set; }
        public string WIP_VEHICLES { get; set; }
        public string WIP_VEH_INSPECTION { get; set; }
        public string WIP_RE_INSPECTION_PERCENT { get; set; }
        public string TOTAL_EXPORT_VEHICLES { get; set; }
        public string EXPORT_LN_FIRST_VEH { get; set; }
        public string DOK_VEHICLES { get; set; }
        public string DOK_PERCENT { get; set; }

        public VEHICLE_SUMMARY()
        {
            TOTAL_VEHICLES = string.Empty;
            TOTAL_INSPECTION = string.Empty;
            RE_INSPECTION_PERCENT = string.Empty;
            FRESH_VEH = string.Empty;
            FRESH_VEH_INSPECTION = string.Empty;
            FRESH_VEH_RE_INSPECTION_PERCENT = string.Empty;
            WIP_VEHICLES = string.Empty;
            WIP_VEH_INSPECTION = string.Empty;
            WIP_RE_INSPECTION_PERCENT = string.Empty;
            TOTAL_EXPORT_VEHICLES = string.Empty;
            EXPORT_LN_FIRST_VEH = string.Empty;
            DOK_VEHICLES = string.Empty;
            DOK_PERCENT = string.Empty;
        }
    }
    public class VEHICLE_OFFLINE_SUMMARY
    {
        public string TOTAL_VEHICLES { get; set; }
        public string VEH_REPAIR_OFFLINE_COUNT { get; set; }
        public string VEH_ADVANCE_OK { get; set; }
        public string ZERO_DEFECT { get; set; }
        public string WITH_PENDING { get; set; }
        public string DIRECT_PASS { get; set; }
        public string DIRECT_PASS_PERCENTAGE { get; set; }
        public VEHICLE_OFFLINE_SUMMARY()
        {
            TOTAL_VEHICLES = string.Empty;
            VEH_REPAIR_OFFLINE_COUNT = string.Empty;
            VEH_ADVANCE_OK = string.Empty;
            ZERO_DEFECT = string.Empty;
            WITH_PENDING = string.Empty;
            DIRECT_PASS = string.Empty;
            DIRECT_PASS_PERCENTAGE = string.Empty;
        }
    }
    public class VEHICLE_DEFECT_SUMMARY
    {
        public string TOTAL_DEFECTS { get; set; }
        public string TOTAL_DECLARATIONS { get; set; }
        public string DEFECTS_ONLINE_CONFIRMED { get; set; }
        public string DEFECTS_OFFLINE_CONFIRMED { get; set; }
        public string TOTAL_FRESH_VEH_DEFECTS { get; set; }
        public string TOTAL_FRESH_VEH_DECLARATIONS { get; set; }
        public string DEFECTS_FRESH_VEH_ONLINE_CONFIRMED { get; set; }
        public string DEFECTS_FRESH_VEH_OFFLINE_CONFIRMED { get; set; }
        public string TOTAL_WIP_VEH_DEFECTS { get; set; }
        public string TOTAL_WIP_VEH_DECLARATIONS { get; set; }
        public string DEFECTS_WIP_VEH_ONLINE_CONFIRMED { get; set; }
        public string DEFECTS_WIP_VEH_OFFLINE_CONFIRMED { get; set; }
        public VEHICLE_DEFECT_SUMMARY()
        {
            TOTAL_DEFECTS = string.Empty;
            TOTAL_DECLARATIONS = string.Empty;
            DEFECTS_ONLINE_CONFIRMED = string.Empty;
            DEFECTS_OFFLINE_CONFIRMED = string.Empty;
            TOTAL_FRESH_VEH_DEFECTS = string.Empty;
            TOTAL_FRESH_VEH_DECLARATIONS = string.Empty;
            DEFECTS_FRESH_VEH_ONLINE_CONFIRMED = string.Empty;
            DEFECTS_FRESH_VEH_OFFLINE_CONFIRMED = string.Empty;
            TOTAL_WIP_VEH_DEFECTS = string.Empty;
            TOTAL_WIP_VEH_DECLARATIONS = string.Empty;
            DEFECTS_WIP_VEH_ONLINE_CONFIRMED = string.Empty;
            DEFECTS_WIP_VEH_OFFLINE_CONFIRMED = string.Empty;
        }
    }

    ///Plant Wise
    public class LINE_WISE_INFO
    {
        public string DISPLAY_SEQUENCE { get; set; }
        public string PK_ID { get; set; }
        public string LINE_NAME { get; set; }
        public string VEH_INSPECTION_COUNTS { get; set; }
        public string ZERO_DEFECTS_VEHICLES { get; set; }
        public string REPAIR_OFFLINE { get; set; }
        public string DEFECTS_COUNTS { get; set; }
        public string VEH_INSP_DEFECTS_COUNTS { get; set; }
        public string VEH_INSP_DECL_COUNTS { get; set; }
        public string ONLINE_DEFECTS { get; set; }
        public string DIRECT_PASS_PERCENT { get; set; }
        public string OFFLINE_DEFECTS { get; set; }
        public string VEH_RE_INSPECTION_PERCENT { get; set; }
        public string DOK_PERCENT { get; set; }
        public string OFFLINE_VEHICLES_COUNT { get; set; }

        public LINE_WISE_INFO()
        {
            DISPLAY_SEQUENCE = string.Empty;
            PK_ID = string.Empty;
            LINE_NAME = string.Empty;
            VEH_INSPECTION_COUNTS = string.Empty;
            ZERO_DEFECTS_VEHICLES = string.Empty;
            REPAIR_OFFLINE = string.Empty;
            DEFECTS_COUNTS = string.Empty;
            VEH_INSP_DEFECTS_COUNTS = string.Empty;
            VEH_INSP_DECL_COUNTS = string.Empty;
            ONLINE_DEFECTS = string.Empty;
            DIRECT_PASS_PERCENT = string.Empty;
            OFFLINE_DEFECTS = string.Empty;
            VEH_RE_INSPECTION_PERCENT = string.Empty;
            DOK_PERCENT = string.Empty;
            OFFLINE_VEHICLES_COUNT = string.Empty;
        }
    }
    public class VEHICLE_SUMMARY_PLANT
    {
        public string TOTAL_VEHICLES { get; set; }
        public string TOTAL_FRESH_VEHICLES { get; set; }
        public string TOTAL_PLANT_STOCK_VEHICLES { get; set; }
        public string TOTAL_FINAL_VEHICLES { get; set; }
        public string FRESH_VEHICLES { get; set; }
        public string WIP_VEHICLES { get; set; }
        public string WIP_FRESH_VEHICLES { get; set; }
        public string WIP_PLANT_STOCK_VEHICLES { get; set; }
        public string REPAIE_OFFLINE_VEHICLES { get; set; }
        public string REPAIE_OFFLINE_FRESH_VEHICLES { get; set; }
        public string REPAIE_OFFLINE_PLANT_STOCK_VEHICLES { get; set; }
        public string KAKU_VEHICLES { get; set; }
        public string KAKU_FRESH_VEHICLES { get; set; }
        public string KAKU_PLANT_STOCK_VEHICLES { get; set; }
        public string DOK_VEHICLES { get; set; }
        public string DOK_PERCENT { get; set; }
        public string FINAL_LN_FIRST_VEH { get; set; }

        public VEHICLE_SUMMARY_PLANT()
        {
            TOTAL_VEHICLES = string.Empty;
            TOTAL_FRESH_VEHICLES = string.Empty;
            TOTAL_PLANT_STOCK_VEHICLES = string.Empty;
            TOTAL_FINAL_VEHICLES = string.Empty;
            FRESH_VEHICLES = string.Empty;
            WIP_VEHICLES = string.Empty;
            WIP_FRESH_VEHICLES = string.Empty;
            WIP_PLANT_STOCK_VEHICLES = string.Empty;
            REPAIE_OFFLINE_VEHICLES = string.Empty;
            REPAIE_OFFLINE_FRESH_VEHICLES = string.Empty;
            REPAIE_OFFLINE_PLANT_STOCK_VEHICLES = string.Empty;
            KAKU_VEHICLES = string.Empty;
            KAKU_FRESH_VEHICLES = string.Empty;
            KAKU_PLANT_STOCK_VEHICLES = string.Empty;
            DOK_VEHICLES = string.Empty;
            DOK_PERCENT = string.Empty;
            FINAL_LN_FIRST_VEH = string.Empty;
        }
    }

    ///Offline Wise
    public class VEHICLE_SUMMARY_OFFLINE
    {
        public string TOTAL_VEHICLES { get; set; }
        public string OPEN_DEFECTS { get; set; }
        public string OFFLINE_DEFECTS { get; set; }
        public string DEFECTS_CONFIRMED { get; set; }
        public string TOTAL_VEHICLES_QTR1 { get; set; }
        public string OPEN_DEFECTS_QTR1 { get; set; }
        public string OFFLINE_DEFECTS_QTR1 { get; set; }
        public string DEFECTS_CONFIRMED_QTR1 { get; set; }
        public string TOTAL_VEHICLES_QTR2 { get; set; }
        public string OPEN_DEFECTS_QTR2 { get; set; }
        public string OFFLINE_DEFECTS_QTR2 { get; set; }
        public string DEFECTS_CONFIRMED_QTR2 { get; set; }
        public string TOTAL_VEHICLES_QTR3 { get; set; }
        public string OPEN_DEFECTS_QTR3 { get; set; }
        public string OFFLINE_DEFECTS_QTR3 { get; set; }
        public string DEFECTS_CONFIRMED_QTR3 { get; set; }
        public string TOTAL_VEHICLES_QTR4 { get; set; }
        public string OPEN_DEFECTS_QTR4 { get; set; }
        public string OFFLINE_DEFECTS_QTR4 { get; set; }
        public string DEFECTS_CONFIRMED_QTR4 { get; set; }
        public VEHICLE_SUMMARY_OFFLINE()
        {
            TOTAL_VEHICLES = string.Empty;
            OPEN_DEFECTS = string.Empty;
            OFFLINE_DEFECTS = string.Empty;
            DEFECTS_CONFIRMED = string.Empty;
            TOTAL_VEHICLES_QTR1 = string.Empty;
            OPEN_DEFECTS_QTR1 = string.Empty;
            OFFLINE_DEFECTS_QTR1 = string.Empty;
            DEFECTS_CONFIRMED_QTR1 = string.Empty;
            TOTAL_VEHICLES_QTR2 = string.Empty;
            OPEN_DEFECTS_QTR2 = string.Empty;
            OFFLINE_DEFECTS_QTR2 = string.Empty;
            DEFECTS_CONFIRMED_QTR2 = string.Empty;
            TOTAL_VEHICLES_QTR3 = string.Empty;
            OPEN_DEFECTS_QTR3 = string.Empty;
            OFFLINE_DEFECTS_QTR3 = string.Empty;
            DEFECTS_CONFIRMED_QTR3 = string.Empty;
            TOTAL_VEHICLES_QTR4 = string.Empty;
            OPEN_DEFECTS_QTR4 = string.Empty;
            OFFLINE_DEFECTS_QTR4 = string.Empty;
            DEFECTS_CONFIRMED_QTR4 = string.Empty;
        }
    }
    public class RANK_AND_QTR_WISE
    {
        public string DEFECT_RANK_NAME { get; set; }
        public string DISPLAY_SEQUENCE { get; set; }
        public string TOTAL_COUNTS { get; set; }
        public string TOTAL_COUNTS_QTR1 { get; set; }
        public string TOTAL_COUNTS_QTR2 { get; set; }
        public string TOTAL_COUNTS_QTR3 { get; set; }
        public string TOTAL_COUNTS_QTR4 { get; set; }
        public RANK_AND_QTR_WISE()
        {
            DEFECT_RANK_NAME = string.Empty;
            DISPLAY_SEQUENCE = string.Empty;
            TOTAL_COUNTS = string.Empty;
            TOTAL_COUNTS_QTR1 = string.Empty;
            TOTAL_COUNTS_QTR2 = string.Empty;
            TOTAL_COUNTS_QTR3 = string.Empty;
            TOTAL_COUNTS_QTR4 = string.Empty;
        }
    }
}
