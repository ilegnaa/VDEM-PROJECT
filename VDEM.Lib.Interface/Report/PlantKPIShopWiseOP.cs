//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Configuration;
//using System.Runtime.Serialization;
//using System.Text;

//namespace VDEM.Lib.Interface.Report
//{
//    [DataContract]
//    public class PlantKPIShopWiseOP : OutputDto
//    {
//        [DataMember]
//        public List<vdemCount> vdemCountList { get; set; }

//        [DataMember]
//        public List<plantWiseCount> plantWiseCountList { get; set; }

//        [DataMember]
//        public List<shopWiseCount> shopWiseCountList { get; set; }

//        [DataMember]
//        public List<csInspLineWiseCount> csInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<csInspShopWiseCount> csInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<FunInspLineWiseCount> FunInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<FunInspShopWiseCount> FunInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<TrimInspLineWiseCount> TrimInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<TrimInspShopWiseCount> TrimInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<KakuInspLineWiseCount> KakuInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<KakuInspShopWiseCount> KakuInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<XpressBayInspLineWiseCount> XpressBayInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<XpressBayInspShopWiseCount> XpressBayInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<OfflineInspLineWiseCount> OfflineInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<OfflineInspShopWiseCount> OfflineInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<FinalInspLineWiseCount> FinalInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<FinalInspShopWiseCount> FinalInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<CNGInspLineWiseCount> CNGInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<CNGInspShopWiseCount> CNGInspShopWiseCountList { get; set; }

//        [DataMember]
//        public List<RCLInspLineWiseCount> RCLInspLineWiseCountList { get; set; }

//        [DataMember]
//        public List<RCLInspShopWiseCount> RCLInspShopWiseCountList { get; set; }

//        [DataMember]
//        public ArrayList sampleList { get; set; }


//        [DataMember]
//        public ArrayList sampleList1 { get; set; }

//        public PlantKPIShopWiseOP()
//        {
//            vdemCountList= new List<vdemCount>();
//            plantWiseCountList= new List<plantWiseCount>();
//            shopWiseCountList= new List<shopWiseCount>();
//            csInspLineWiseCountList = new List<csInspLineWiseCount>();
//            csInspShopWiseCountList = new List<csInspShopWiseCount>();
//            FunInspLineWiseCountList = new List<FunInspLineWiseCount>();
//            FunInspShopWiseCountList = new List<FunInspShopWiseCount>();
//            TrimInspLineWiseCountList = new List<TrimInspLineWiseCount>();
//            TrimInspShopWiseCountList = new List<TrimInspShopWiseCount>();
//            KakuInspLineWiseCountList = new List<KakuInspLineWiseCount>();
//            KakuInspShopWiseCountList = new List<KakuInspShopWiseCount>();
//            XpressBayInspLineWiseCountList = new List<XpressBayInspLineWiseCount>();
//            XpressBayInspShopWiseCountList = new List<XpressBayInspShopWiseCount>();
//            OfflineInspLineWiseCountList = new List<OfflineInspLineWiseCount>();
//            OfflineInspShopWiseCountList = new List<OfflineInspShopWiseCount>();
//            FinalInspLineWiseCountList = new List<FinalInspLineWiseCount>();
//            FinalInspShopWiseCountList = new List<FinalInspShopWiseCount>();
//            CNGInspLineWiseCountList = new List<CNGInspLineWiseCount>();
//            CNGInspShopWiseCountList = new List<CNGInspShopWiseCount>();
//            RCLInspLineWiseCountList = new List<RCLInspLineWiseCount>();
//            RCLInspShopWiseCountList = new List<RCLInspShopWiseCount>();
//            sampleList = new ArrayList();
//            sampleList1 = new ArrayList();
//        }
//    }

//    public class vdemCount
//    {
//        public string Assembly_L_O_N0 { get; set; }
//        public string Kaku_R0 { get; set; }
//        public string TotalUniqueVehiclesInsp { get; set; }
//        public string TotalFreshVehiclesInsp { get; set; }
//        public string TotalPlantStockVehiclesInsp { get; set; }

//        public vdemCount()
//        {
//            Assembly_L_O_N0= string.Empty;
//            Kaku_R0= string.Empty;
//            TotalUniqueVehiclesInsp= string.Empty;
//            TotalFreshVehiclesInsp= string.Empty;
//            TotalPlantStockVehiclesInsp= string.Empty;
//        }
//    }

//    public class plantWiseCount
//    {
//        public string DOK { get; set; }
//        public string DPV { get; set; }
//        public string OnlineDPV { get; set; }
//        public string OfflineDPV { get; set; }
//        public string InspectionDPV { get; set; }
//        public string DeclarationDPV { get; set; }

//        public plantWiseCount()
//        {
//            DOK= string.Empty;
//            DPV= string.Empty;
//            OnlineDPV= string.Empty;
//            OfflineDPV= string.Empty;   
//            InspectionDPV= string.Empty;
//            DeclarationDPV= string.Empty;
//        }
//    }

//    public class shopWiseCount
//    {
//        public string PressDPV { get; set; }
//        public string WeldDPV { get; set; }
//        public string PaintDPV { get; set; }
//        public string ResinPaintDPV { get; set; }
//        public string PartQualityDPV { get; set; }
//        public string AssemblyDPV { get; set; }
//        public string QualityInspectionDPV { get; set; }
//        public string RepairDPV { get; set; }
//        public string PESDPV { get; set; }
//        public string ILCDDPV { get; set; }
//        public string QualityEngeneeringDPV { get; set; }

//        public shopWiseCount()
//        {
//            PressDPV= string.Empty;
//            WeldDPV= string.Empty;  
//            PaintDPV = string.Empty;
//            ResinPaintDPV = string.Empty;
//            PartQualityDPV = string.Empty;
//            AssemblyDPV = string.Empty;
//            QualityInspectionDPV= string.Empty;
//            RepairDPV= string.Empty;
//            PESDPV = string.Empty;
//            ILCDDPV = string.Empty;
//            QualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class csInspLineWiseCount
//    {
//        public string CsInspDOK { get; set; }
//        public string CsInspDPV { get; set; }
//        public string CsInspOnlineDPV { get; set; }
//        public string CsInspOfflineDPV { get; set; }
//        public string CsInspInspectionDPV { get; set; }
//        public string CsInspDeclarationDPV { get; set; }

//        public csInspLineWiseCount()
//        {
//            CsInspDOK= string.Empty;
//            CsInspDPV= string.Empty;
//            CsInspOnlineDPV= string.Empty;
//            CsInspOfflineDPV= string.Empty;
//            CsInspInspectionDPV = string.Empty;
//            CsInspDeclarationDPV = string.Empty;
//        }
        
//    }

//    public class csInspShopWiseCount
//    {

//        public string CsInspPressDPV { get; set; }
//        public string CsInspWeldDPV { get; set; }
//        public string CsInspPaintDPV { get; set; }
//        public string CsInspResinPaintDPV { get; set; }
//        public string CsInspPartQualityDPV { get; set; }
//        public string CsInspAssemblyDPV { get; set; }
//        public string CsInspQualityInspectionDPV { get; set; }
//        public string CsInspRepairDPV { get; set; }
//        public string CsInspPESDPV { get; set; }
//        public string CsInspILCDDPV { get; set; }
//        public string CsInspQualityEngeneeringDPV { get; set; }

//        public csInspShopWiseCount()
//        {
//            CsInspPressDPV = string.Empty;
//            CsInspWeldDPV = string.Empty;
//            CsInspPaintDPV = string.Empty;
//            CsInspResinPaintDPV = string.Empty;
//            CsInspPartQualityDPV = string.Empty;
//            CsInspAssemblyDPV = string.Empty;
//            CsInspQualityInspectionDPV = string.Empty;
//            CsInspRepairDPV = string.Empty;
//            CsInspPESDPV = string.Empty;
//            CsInspILCDDPV = string.Empty;
//            CsInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class FunInspLineWiseCount
//    {
//        public string FunInspDOK { get; set; }
//        public string FunInspDPV { get; set; }
//        public string FunInspOnlineDPV { get; set; }
//        public string FunInspOfflineDPV { get; set; }
//        public string FunInspInspectionDPV { get; set; }
//        public string FunInspDeclarationDPV { get; set; }

//        public FunInspLineWiseCount()
//        {
//            FunInspDOK = string.Empty;
//            FunInspDPV = string.Empty;
//            FunInspOnlineDPV = string.Empty;
//            FunInspOfflineDPV = string.Empty;
//            FunInspInspectionDPV = string.Empty;
//            FunInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class FunInspShopWiseCount
//    {

//        public string FunInspPressDPV { get; set; }
//        public string FunInspWeldDPV { get; set; }
//        public string FunInspPaintDPV { get; set; }
//        public string FunInspResinPaintDPV { get; set; }
//        public string FunInspPartQualityDPV { get; set; }
//        public string FunInspAssemblyDPV { get; set; }
//        public string FunInspQualityInspectionDPV { get; set; }
//        public string FunInspRepairDPV { get; set; }
//        public string FunInspPESDPV { get; set; }
//        public string FunInspILCDDPV { get; set; }
//        public string FunInspQualityEngeneeringDPV { get; set; }

//        public FunInspShopWiseCount()
//        {
//            FunInspPressDPV = string.Empty;
//            FunInspWeldDPV = string.Empty;
//            FunInspPaintDPV = string.Empty;
//            FunInspResinPaintDPV = string.Empty;
//            FunInspPartQualityDPV = string.Empty;
//            FunInspAssemblyDPV = string.Empty;
//            FunInspQualityInspectionDPV = string.Empty;
//            FunInspRepairDPV = string.Empty;
//            FunInspPESDPV = string.Empty;
//            FunInspILCDDPV = string.Empty;
//            FunInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class TrimInspLineWiseCount
//    {
//        public string TrimInspDOK { get; set; }
//        public string TrimInspDPV { get; set; }
//        public string TrimInspOnlineDPV { get; set; }
//        public string TrimInspOfflineDPV { get; set; }
//        public string TrimInspInspectionDPV { get; set; }
//        public string TrimInspDeclarationDPV { get; set; }

//        public TrimInspLineWiseCount()
//        {
//            TrimInspDOK = string.Empty;
//            TrimInspDPV = string.Empty;
//            TrimInspOnlineDPV = string.Empty;
//            TrimInspOfflineDPV = string.Empty;
//            TrimInspInspectionDPV = string.Empty;
//            TrimInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class TrimInspShopWiseCount
//    {

//        public string TrimInspPressDPV { get; set; }
//        public string TrimInspWeldDPV { get; set; }
//        public string TrimInspPaintDPV { get; set; }
//        public string TrimInspResinPaintDPV { get; set; }
//        public string TrimInspPartQualityDPV { get; set; }
//        public string TrimInspAssemblyDPV { get; set; }
//        public string TrimInspQualityInspectionDPV { get; set; }
//        public string TrimInspRepairDPV { get; set; }
//        public string TrimInspPESDPV { get; set; }
//        public string TrimInspILCDDPV { get; set; }
//        public string TrimInspQualityEngeneeringDPV { get; set; }

//        public TrimInspShopWiseCount()
//        {
//            TrimInspPressDPV = string.Empty;
//            TrimInspWeldDPV = string.Empty;
//            TrimInspPaintDPV = string.Empty;
//            TrimInspResinPaintDPV = string.Empty;
//            TrimInspPartQualityDPV = string.Empty;
//            TrimInspAssemblyDPV = string.Empty;
//            TrimInspQualityInspectionDPV = string.Empty;
//            TrimInspRepairDPV = string.Empty;
//            TrimInspPESDPV = string.Empty;
//            TrimInspILCDDPV = string.Empty;
//            TrimInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class KakuInspLineWiseCount
//    {
//        public string KakuInspDOK { get; set; }
//        public string KakuInspDPV { get; set; }
//        public string KakuInspOnlineDPV { get; set; }
//        public string KakuInspOfflineDPV { get; set; }
//        public string KakuInspInspectionDPV { get; set; }
//        public string KakuInspDeclarationDPV { get; set; }

//        public KakuInspLineWiseCount()
//        {
//            KakuInspDOK = string.Empty;
//            KakuInspDPV = string.Empty;
//            KakuInspOnlineDPV = string.Empty;
//            KakuInspOfflineDPV = string.Empty;
//            KakuInspInspectionDPV = string.Empty;
//            KakuInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class KakuInspShopWiseCount
//    {

//        public string KakuInspPressDPV { get; set; }
//        public string KakuInspWeldDPV { get; set; }
//        public string KakuInspPaintDPV { get; set; }
//        public string KakuInspResinPaintDPV { get; set; }
//        public string KakuInspPartQualityDPV { get; set; }
//        public string KakuInspAssemblyDPV { get; set; }
//        public string KakuInspQualityInspectionDPV { get; set; }
//        public string KakuInspRepairDPV { get; set; }
//        public string KakuInspPESDPV { get; set; }
//        public string KakuInspILCDDPV { get; set; }
//        public string KakuInspQualityEngeneeringDPV { get; set; }

//        public KakuInspShopWiseCount()
//        {
//            KakuInspPressDPV = string.Empty;
//            KakuInspWeldDPV = string.Empty;
//            KakuInspPaintDPV = string.Empty;
//            KakuInspResinPaintDPV = string.Empty;
//            KakuInspPartQualityDPV = string.Empty;
//            KakuInspAssemblyDPV = string.Empty;
//            KakuInspQualityInspectionDPV = string.Empty;
//            KakuInspRepairDPV = string.Empty;
//            KakuInspPESDPV = string.Empty;
//            KakuInspILCDDPV = string.Empty;
//            KakuInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class XpressBayInspLineWiseCount
//    {
//        public string XpressBayInspDOK { get; set; }
//        public string XpressBayInspDPV { get; set; }
//        public string XpressBayInspOnlineDPV { get; set; }
//        public string XpressBayInspOfflineDPV { get; set; }
//        public string XpressBayInspInspectionDPV { get; set; }
//        public string XpressBayInspDeclarationDPV { get; set; }

//        public XpressBayInspLineWiseCount()
//        {
//            XpressBayInspDOK = string.Empty;
//            XpressBayInspDPV = string.Empty;
//            XpressBayInspOnlineDPV = string.Empty;
//            XpressBayInspOfflineDPV = string.Empty;
//            XpressBayInspInspectionDPV = string.Empty;
//            XpressBayInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class XpressBayInspShopWiseCount
//    {

//        public string XpressBayInspPressDPV { get; set; }
//        public string XpressBayInspWeldDPV { get; set; }
//        public string XpressBayInspPaintDPV { get; set; }
//        public string XpressBayInspResinPaintDPV { get; set; }
//        public string XpressBayInspPartQualityDPV { get; set; }
//        public string XpressBayInspAssemblyDPV { get; set; }
//        public string XpressBayInspQualityInspectionDPV { get; set; }
//        public string XpressBayInspRepairDPV { get; set; }
//        public string XpressBayInspPESDPV { get; set; }
//        public string XpressBayInspILCDDPV { get; set; }
//        public string XpressBayInspQualityEngeneeringDPV { get; set; }

//        public XpressBayInspShopWiseCount()
//        {
//            XpressBayInspPressDPV = string.Empty;
//            XpressBayInspWeldDPV = string.Empty;
//            XpressBayInspPaintDPV = string.Empty;
//            XpressBayInspResinPaintDPV = string.Empty;
//            XpressBayInspPartQualityDPV = string.Empty;
//            XpressBayInspAssemblyDPV = string.Empty;
//            XpressBayInspQualityInspectionDPV = string.Empty;
//            XpressBayInspRepairDPV = string.Empty;
//            XpressBayInspPESDPV = string.Empty;
//            XpressBayInspILCDDPV = string.Empty;
//            XpressBayInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class OfflineInspLineWiseCount
//    {
//        public string OfflineInspDOK { get; set; }
//        public string OfflineInspDPV { get; set; }
//        public string OfflineInspOnlineDPV { get; set; }
//        public string OfflineInspOfflineDPV { get; set; }
//        public string OfflineInspInspectionDPV { get; set; }
//        public string OfflineInspDeclarationDPV { get; set; }

//        public OfflineInspLineWiseCount()
//        {
//            OfflineInspDOK = string.Empty;
//            OfflineInspDPV = string.Empty;
//            OfflineInspOnlineDPV = string.Empty;
//            OfflineInspOfflineDPV = string.Empty;
//            OfflineInspInspectionDPV = string.Empty;
//            OfflineInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class OfflineInspShopWiseCount
//    {

//        public string OfflineInspPressDPV { get; set; }
//        public string OfflineInspWeldDPV { get; set; }
//        public string OfflineInspPaintDPV { get; set; }
//        public string OfflineInspResinPaintDPV { get; set; }
//        public string OfflineInspPartQualityDPV { get; set; }
//        public string OfflineInspAssemblyDPV { get; set; }
//        public string OfflineInspQualityInspectionDPV { get; set; }
//        public string OfflineInspRepairDPV { get; set; }
//        public string OfflineInspPESDPV { get; set; }
//        public string OfflineInspILCDDPV { get; set; }
//        public string OfflineInspQualityEngeneeringDPV { get; set; }

//        public OfflineInspShopWiseCount()
//        {
//            OfflineInspPressDPV = string.Empty;
//            OfflineInspWeldDPV = string.Empty;
//            OfflineInspPaintDPV = string.Empty;
//            OfflineInspResinPaintDPV = string.Empty;
//            OfflineInspPartQualityDPV = string.Empty;
//            OfflineInspAssemblyDPV = string.Empty;
//            OfflineInspQualityInspectionDPV = string.Empty;
//            OfflineInspRepairDPV = string.Empty;
//            OfflineInspPESDPV = string.Empty;
//            OfflineInspILCDDPV = string.Empty;
//            OfflineInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class FinalInspLineWiseCount
//    {
//        public string FinalInspDOK { get; set; }
//        public string FinalInspDPV { get; set; }
//        public string FinalInspOnlineDPV { get; set; }
//        public string FinalInspOfflineDPV { get; set; }
//        public string FinalInspInspectionDPV { get; set; }
//        public string FinalInspDeclarationDPV { get; set; }

//        public FinalInspLineWiseCount()
//        {
//            FinalInspDOK = string.Empty;
//            FinalInspDPV = string.Empty;
//            FinalInspOnlineDPV = string.Empty;
//            FinalInspOfflineDPV = string.Empty;
//            FinalInspInspectionDPV = string.Empty;
//            FinalInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class FinalInspShopWiseCount
//    {

//        public string FinalInspPressDPV { get; set; }
//        public string FinalInspWeldDPV { get; set; }
//        public string FinalInspPaintDPV { get; set; }
//        public string FinalInspResinPaintDPV { get; set; }
//        public string FinalInspPartQualityDPV { get; set; }
//        public string FinalInspAssemblyDPV { get; set; }
//        public string FinalInspQualityInspectionDPV { get; set; }
//        public string FinalInspRepairDPV { get; set; }
//        public string FinalInspPESDPV { get; set; }
//        public string FinalInspILCDDPV { get; set; }
//        public string FinalInspQualityEngeneeringDPV { get; set; }

//        public FinalInspShopWiseCount()
//        {
//            FinalInspPressDPV = string.Empty;
//            FinalInspWeldDPV = string.Empty;
//            FinalInspPaintDPV = string.Empty;
//            FinalInspResinPaintDPV = string.Empty;
//            FinalInspPartQualityDPV = string.Empty;
//            FinalInspAssemblyDPV = string.Empty;
//            FinalInspQualityInspectionDPV = string.Empty;
//            FinalInspRepairDPV = string.Empty;
//            FinalInspPESDPV = string.Empty;
//            FinalInspILCDDPV = string.Empty;
//            FinalInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class CNGInspLineWiseCount
//    {
//        public string CNGInspDOK { get; set; }
//        public string CNGInspDPV { get; set; }
//        public string CNGInspOnlineDPV { get; set; }
//        public string CNGInspOfflineDPV { get; set; }
//        public string CNGInspInspectionDPV { get; set; }
//        public string CNGInspDeclarationDPV { get; set; }

//        public CNGInspLineWiseCount()
//        {
//            CNGInspDOK = string.Empty;
//            CNGInspDPV = string.Empty;
//            CNGInspOnlineDPV = string.Empty;
//            CNGInspOfflineDPV = string.Empty;
//            CNGInspInspectionDPV = string.Empty;
//            CNGInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class CNGInspShopWiseCount
//    {

//        public string CNGInspPressDPV { get; set; }
//        public string CNGInspWeldDPV { get; set; }
//        public string CNGInspPaintDPV { get; set; }
//        public string CNGInspResinPaintDPV { get; set; }
//        public string CNGInspPartQualityDPV { get; set; }
//        public string CNGInspAssemblyDPV { get; set; }
//        public string CNGInspQualityInspectionDPV { get; set; }
//        public string CNGInspRepairDPV { get; set; }
//        public string CNGInspPESDPV { get; set; }
//        public string CNGInspILCDDPV { get; set; }
//        public string CNGInspQualityEngeneeringDPV { get; set; }

//        public CNGInspShopWiseCount()
//        {
//            CNGInspPressDPV = string.Empty;
//            CNGInspWeldDPV = string.Empty;
//            CNGInspPaintDPV = string.Empty;
//            CNGInspResinPaintDPV = string.Empty;
//            CNGInspPartQualityDPV = string.Empty;
//            CNGInspAssemblyDPV = string.Empty;
//            CNGInspQualityInspectionDPV = string.Empty;
//            CNGInspRepairDPV = string.Empty;
//            CNGInspPESDPV = string.Empty;
//            CNGInspILCDDPV = string.Empty;
//            CNGInspQualityEngeneeringDPV = string.Empty;
//        }
//    }

//    public class RCLInspLineWiseCount
//    {
//        public string RCLInspDOK { get; set; }
//        public string RCLInspDPV { get; set; }
//        public string RCLInspOnlineDPV { get; set; }
//        public string RCLInspOfflineDPV { get; set; }
//        public string RCLInspInspectionDPV { get; set; }
//        public string RCLInspDeclarationDPV { get; set; }

//        public RCLInspLineWiseCount()
//        {
//            RCLInspDOK = string.Empty;
//            RCLInspDPV = string.Empty;
//            RCLInspOnlineDPV = string.Empty;
//            RCLInspOfflineDPV = string.Empty;
//            RCLInspInspectionDPV = string.Empty;
//            RCLInspDeclarationDPV = string.Empty;
//        }

//    }

//    public class RCLInspShopWiseCount
//    {

//        public string RCLInspPressDPV { get; set; }
//        public string RCLInspWeldDPV { get; set; }
//        public string RCLInspPaintDPV { get; set; }
//        public string RCLInspResinPaintDPV { get; set; }
//        public string RCLInspPartQualityDPV { get; set; }
//        public string RCLInspAssemblyDPV { get; set; }
//        public string RCLInspQualityInspectionDPV { get; set; }
//        public string RCLInspRepairDPV { get; set; }
//        public string RCLInspPESDPV { get; set; }
//        public string RCLInspILCDDPV { get; set; }
//        public string RCLInspQualityEngeneeringDPV { get; set; }

//        public RCLInspShopWiseCount()
//        {
//            RCLInspPressDPV = string.Empty;
//            RCLInspWeldDPV = string.Empty;
//            RCLInspPaintDPV = string.Empty;
//            RCLInspResinPaintDPV = string.Empty;
//            RCLInspPartQualityDPV = string.Empty;
//            RCLInspAssemblyDPV = string.Empty;
//            RCLInspQualityInspectionDPV = string.Empty;
//            RCLInspRepairDPV = string.Empty;
//            RCLInspPESDPV = string.Empty;
//            RCLInspILCDDPV = string.Empty;
//            RCLInspQualityEngeneeringDPV = string.Empty;
//        }
//    }
//}
