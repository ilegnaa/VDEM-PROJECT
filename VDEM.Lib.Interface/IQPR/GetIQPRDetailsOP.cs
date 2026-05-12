using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRDetailsOP : OutputDto
    {
        [DataMember]
        public List<IQPR_DETAIL> iqprDetail { get; set; }

        public GetIQPRDetailsOP()
        {
            iqprDetail = new List<IQPR_DETAIL>();
        }
    }

    public class IQPR_DETAIL
    {
        public decimal PK_ID { get; set; }
        public string Plant { get; set; }
        public string Model { get; set; }
        public string Date { get; set; }
        public string Shift { get; set; }
        public string Time { get; set; }
        public string Vin_No { get; set; }
        public string Body_No { get; set; }
        public string Assy_No { get; set; }
        public string Suffix { get; set; }
        public string Color { get; set; }
        public string IQPR_No { get; set; }
        public string Defect_Responsibility { get; set; }
        public string Defect_Rank { get; set; }
        public string Problem_Found_Date { get; set; }
        public string Defect_Identified_By { get; set; }
        public string Defect_Identified_Line { get; set; }
        public string Defect_Verified_By { get; set; }
        public string Defect_Category { get; set; }
        public string IQPR_Repeat_No { get; set; }
        public string Defect_Repeatability { get; set; }
        public string Reply_Due_Date { get; set; }
        public string Reply_Delay_Days { get; set; }
        public string Standard_Value { get; set; }
        public string Actual_Value { get; set; }
        public string Info_Given_To { get; set; }
        public string Defect_Title { get; set; }
        public string Abnormal_Condition { get; set; }
        public string Defect_Description { get; set; }
        public string Past_Frequency_Occurrence_Details { get; set; }
        public string IQPR_Generation_Submitted_Date_And_Time { get; set; }
        public string Outflow_Root_Cause { get; set; }
        public string Outflow_Countermeasure { get; set; }
        public string Outflow_PMRS_Linkage { get; set; }
        public string Outflow_Implementation_Date { get; set; }
        public string Outflow_Implementation_VIN_No { get; set; }
        public string Builtin_Root_Cause { get; set; }
        public string Builtin_Countermeasure { get; set; }
        public string Builtin_PMRS_Linkage { get; set; }
        public string Builtin_Implementation_Date { get; set; }
        public string Builtin_Implementation_VIN_No { get; set; }
        public string TKM_LINE_STOP { get; set; }
        public string Part_Defect_Reason { get; set; }
        public string QA_Network_Item_Reason { get; set; }
        public string Repair_Record_Reason { get; set; }
        public string Abnormal_Condition_Reason { get; set; }
        public string Standard_Work_Reason { get; set; }
        public string Skill_Reason { get; set; }
        public string Environment_Reason { get; set; }
        public string Manager_Feedback { get; set; }
        public string Shift_W { get; set; }
        public string Result_W { get; set; }
        public string Commnets_W { get; set; }
        public string Shift_Y { get; set; }
        public string Result_Y { get; set; }
        public string Commnets_Y { get; set; }
        public string Shift_O { get; set; }
        public string Result_O { get; set; }
        public string Commnets_O { get; set; }
        public string AUDIT_RESULT_W { get;set; }
        public string AUDIT_RESULT_Y { get; set; }
        public string AUDIT_RESULT_O { get; set; }

        //public string CounterMeasure_Sustainance_Audit { get; set; }
        public string IQPR_Status { get; set; }

        public IQPR_DETAIL()
        {
            PK_ID = 0;
            Plant = string.Empty;
            Model = string.Empty;
            Date = string.Empty;
            Shift = string.Empty;
            Time = string.Empty;
            Vin_No = string.Empty;
            Body_No = string.Empty;
            Assy_No = string.Empty;
            Suffix = string.Empty;
            Color = string.Empty;
            IQPR_No = string.Empty;
            Defect_Responsibility = string.Empty;
            Defect_Rank = string.Empty;
            Problem_Found_Date = string.Empty;
            Defect_Identified_By = string.Empty;
            Defect_Identified_Line = string.Empty;
            Defect_Verified_By = string.Empty;
            Defect_Category = string.Empty;
            IQPR_Repeat_No = string.Empty;
            Defect_Repeatability = string.Empty;
            Reply_Due_Date = string.Empty;
            Reply_Delay_Days = string.Empty;
            Standard_Value = string.Empty;
            Actual_Value = string.Empty;
            Info_Given_To = string.Empty;
            Defect_Title = string.Empty;
            Abnormal_Condition = string.Empty;
            Defect_Description = string.Empty;
            Past_Frequency_Occurrence_Details = string.Empty;
            IQPR_Generation_Submitted_Date_And_Time = string.Empty;
            Outflow_Root_Cause = string.Empty;
            Outflow_Countermeasure = string.Empty;
            Outflow_PMRS_Linkage = string.Empty;
            Outflow_Implementation_Date = string.Empty;
            Outflow_Implementation_VIN_No = string.Empty;
            Builtin_Root_Cause = string.Empty;
            Builtin_Countermeasure = string.Empty;
            Builtin_PMRS_Linkage = string.Empty;
            Builtin_Implementation_Date = string.Empty;
            Builtin_Implementation_VIN_No = string.Empty;
            TKM_LINE_STOP = string.Empty;
            Part_Defect_Reason = string.Empty;
            QA_Network_Item_Reason = string.Empty;
            Repair_Record_Reason = string.Empty;
            Abnormal_Condition_Reason = string.Empty;
            Standard_Work_Reason = string.Empty;
            Skill_Reason = string.Empty;
            Environment_Reason = string.Empty;
            Manager_Feedback = string.Empty;
            Shift_W = string.Empty;
            Result_W = string.Empty;
            Commnets_W = string.Empty;
            Shift_Y = string.Empty;
            Result_Y = string.Empty;
            Commnets_Y = string.Empty;
            //CounterMeasure_Sustainance_Audit = string.Empty;
            Shift_O= string.Empty;
            Result_O = string.Empty;
            Commnets_O = string.Empty;
            AUDIT_RESULT_W = string.Empty;
            AUDIT_RESULT_Y = string.Empty;
            AUDIT_RESULT_O= string.Empty;
            IQPR_Status = string.Empty;
        }
    }
}
