using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.Report
{
    [DataContract]
    public class GetPlantKpiMetricsOP : OutputDto
    {
        [DataMember]
        public string reportType { get; set; }

        [DataMember]
        public List<vdemCount> vdemCountList { get; set; }

        [DataMember]
        public List<plantWiseCount> plantWiseCountList { get; set; }

        [DataMember]
        public List<shopWiseCount> shopWiseCountList { get; set; }

        [DataMember]
        public List<csInspLineWiseCount> csInspLineWiseCountList { get; set; }

        [DataMember]
        public List<csInspShopWiseCount> csInspShopWiseCountList { get; set; }

        [DataMember]
        public List<FunInspLineWiseCount> FunInspLineWiseCountList { get; set; }

        [DataMember]
        public List<FunInspShopWiseCount> FunInspShopWiseCountList { get; set; }

        [DataMember]
        public List<TrimInspLineWiseCount> TrimInspLineWiseCountList { get; set; }

        [DataMember]
        public List<TrimInspShopWiseCount> TrimInspShopWiseCountList { get; set; }

        [DataMember]
        public List<KakuInspLineWiseCount> KakuInspLineWiseCountList { get; set; }

        [DataMember]
        public List<KakuInspShopWiseCount> KakuInspShopWiseCountList { get; set; }

        [DataMember]
        public List<XpressBayInspLineWiseCount> XpressBayInspLineWiseCountList { get; set; }

        [DataMember]
        public List<XpressBayInspShopWiseCount> XpressBayInspShopWiseCountList { get; set; }

        [DataMember]
        public List<OfflineInspLineWiseCount> OfflineInspLineWiseCountList { get; set; }

        [DataMember]
        public List<OfflineInspShopWiseCount> OfflineInspShopWiseCountList { get; set; }

        [DataMember]
        public List<FinalInspLineWiseCount> FinalInspLineWiseCountList { get; set; }

        [DataMember]
        public List<FinalInspShopWiseCount> FinalInspShopWiseCountList { get; set; }

        [DataMember]
        public List<CNGInspLineWiseCount> CNGInspLineWiseCountList { get; set; }

        [DataMember]
        public List<CNGInspShopWiseCount> CNGInspShopWiseCountList { get; set; }

        [DataMember]
        public List<RCLInspLineWiseCount> RCLInspLineWiseCountList { get; set; }

        [DataMember]
        public List<RCLInspShopWiseCount> RCLInspShopWiseCountList { get; set; }

        [DataMember]
        public ArrayList sampleList { get; set; }

        [DataMember]
        public ArrayList sampleList1 { get; set; }

        [DataMember]
        public ArrayList sampleShopList { get; set; }

        [DataMember]
        public ArrayList sampleRankList { get; set; }

        [DataMember]
        public ArrayList dateList { get; set; }


        public GetPlantKpiMetricsOP()
        {
            reportType = string.Empty;
            vdemCountList= new List<vdemCount>();
            plantWiseCountList= new List<plantWiseCount>();
            shopWiseCountList= new List<shopWiseCount>();
            csInspLineWiseCountList = new List<csInspLineWiseCount>();
            csInspShopWiseCountList = new List<csInspShopWiseCount>();
            FunInspLineWiseCountList = new List<FunInspLineWiseCount>();
            FunInspShopWiseCountList = new List<FunInspShopWiseCount>();
            TrimInspLineWiseCountList = new List<TrimInspLineWiseCount>();
            TrimInspShopWiseCountList = new List<TrimInspShopWiseCount>();
            KakuInspLineWiseCountList = new List<KakuInspLineWiseCount>();
            KakuInspShopWiseCountList = new List<KakuInspShopWiseCount>();
            XpressBayInspLineWiseCountList = new List<XpressBayInspLineWiseCount>();
            XpressBayInspShopWiseCountList = new List<XpressBayInspShopWiseCount>();
            OfflineInspLineWiseCountList = new List<OfflineInspLineWiseCount>();
            OfflineInspShopWiseCountList = new List<OfflineInspShopWiseCount>();
            FinalInspLineWiseCountList = new List<FinalInspLineWiseCount>();
            FinalInspShopWiseCountList = new List<FinalInspShopWiseCount>();
            CNGInspLineWiseCountList = new List<CNGInspLineWiseCount>();
            CNGInspShopWiseCountList = new List<CNGInspShopWiseCount>();
            RCLInspLineWiseCountList = new List<RCLInspLineWiseCount>();
            RCLInspShopWiseCountList = new List<RCLInspShopWiseCount>();
            sampleList = new ArrayList();
            sampleList1 = new ArrayList();
            sampleShopList = new ArrayList();
            sampleRankList = new ArrayList();
            dateList = new ArrayList();
        }
    }
}
