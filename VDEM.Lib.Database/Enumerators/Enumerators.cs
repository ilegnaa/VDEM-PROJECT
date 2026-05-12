using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Lib.Database.Enumerators
{
    public class Enumerators
    {
        public static class VehicleInspection
        {
            public enum DeclarationType : int
            {
                AreaInspection = 1,
                SpecInspection = 2,
                AddedDefect = 3,
                DeclaredDefect = 4,
                PendingAreaInspection = 5,
                PendingSpecInspection = 6,
                QholdDeclaration = 7,
                PendingCriteriaInspection = 8,
                SubAssyMarriageDefect = 9,
                SubAssyMarriagePending = 11
            }
            public enum DefectSource : int
            {
                Mobile = 1,
                WebDeclared = 2,
                ExcelUpload = 3
            }
            public enum DefectStatus : int
            {
                NotClosed = 0,
                Closed = 1
            }
        }
        public static class VehicleScan
        {
            public enum ActionInitiated : int
            {
                None = 0,
                Inspection = 1,
                AddDefect = 2
            }
        }
        public static class HenkatenManagement
        {
            public enum Source : int
            {
                Mobile = 1,
                WebDeclared = 2,
                ExcelUpload = 3
            }
        }
    }
}
