using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.Database
{
    public class TB_M_SUB_ASSEMBLY_PART_MASTER
    {
        public TB_M_SUB_ASSEMBLY_PART_MASTER()
        {
        }

        /// Column Comment...
        private decimal _PK_ID;
        public virtual decimal PK_ID
        {
            get
            {
                return this._PK_ID;
            }
            set
            {
                this._PK_ID = value;
            }
        }


        /// Column Comment...
        private decimal _PK_ID_PLANT;
        public virtual decimal PK_ID_PLANT
        {
            get
            {
                return this._PK_ID_PLANT;
            }
            set
            {
                this._PK_ID_PLANT = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DIVISION;
        public virtual decimal PK_ID_DIVISION
        {
            get
            {
                return this._PK_ID_DIVISION;
            }
            set
            {
                this._PK_ID_DIVISION = value;
            }
        }


        /// Column Comment...
        private string _SUB_ASSEMBLY_PART_NAME;
        public virtual string SUB_ASSEMBLY_PART_NAME
        {
            get
            {
                return this._SUB_ASSEMBLY_PART_NAME;
            }
            set
            {
                this._SUB_ASSEMBLY_PART_NAME = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_LINE_MASTER;
        public virtual decimal PK_ID_LINE_MASTER
        {
            get
            {
                return this._PK_ID_LINE_MASTER;
            }
            set
            {
                this._PK_ID_LINE_MASTER = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_PROCESS_MASTER;
        public virtual decimal PK_ID_PROCESS_MASTER
        {
            get
            {
                return this._PK_ID_PROCESS_MASTER;
            }
            set
            {
                this._PK_ID_PROCESS_MASTER = value;
            }
        }

        /// Column Comment...
        private decimal _MARRIAGE_DISPLAY_ORDER;
        public virtual decimal MARRIAGE_DISPLAY_ORDER
        {
            get
            {
                return this._MARRIAGE_DISPLAY_ORDER;
            }
            set
            {
                this._MARRIAGE_DISPLAY_ORDER = value;
            }
        }

        /// Column Comment...
        private string _PHOTO_PATH;
        public virtual string PHOTO_PATH
        {
            get
            {
                return this._PHOTO_PATH;
            }
            set
            {
                this._PHOTO_PATH = value;
            }
        }

        /// Column Comment...
        private string _QR_CODE;
        public virtual string QR_CODE
        {
            get
            {
                return this._QR_CODE;
            }
            set
            {
                this._QR_CODE = value;
            }
        }

        /// Column Comment...
        private decimal _SUFFIX_FROM;
        public virtual decimal SUFFIX_FROM
        {
            get
            {
                return this._SUFFIX_FROM;
            }
            set
            {
                this._SUFFIX_FROM = value;
            }
        }

        /// Column Comment...
        private decimal _SUFFIX_TO;
        public virtual decimal SUFFIX_TO
        {
            get
            {
                return this._SUFFIX_TO;
            }
            set
            {
                this._SUFFIX_TO = value;
            }
        }


        /// Column Comment...
        private decimal _COLOR_FROM;
        public virtual decimal COLOR_FROM
        {
            get
            {
                return this._COLOR_FROM;
            }
            set
            {
                this._COLOR_FROM = value;
            }
        }

        /// Column Comment...
        private decimal _COLOR_TO;
        public virtual decimal COLOR_TO
        {
            get
            {
                return this._COLOR_TO;
            }
            set
            {
                this._COLOR_TO = value;
            }
        }

        /// Column Comment...
        private decimal _SUBASSPARTNO_FROM;
        public virtual decimal SUBASSPARTNO_FROM
        {
            get
            {
                return this._SUBASSPARTNO_FROM;
            }
            set
            {
                this._SUBASSPARTNO_FROM = value;
            }
        }

        /// Column Comment...
        private decimal _SUBASSPARTNO_TO;
        public virtual decimal SUBASSPARTNO_TO
        {
            get
            {
                return this._SUBASSPARTNO_TO;
            }
            set
            {
                this._SUBASSPARTNO_TO = value;
            }
        }

        /// Column Comment...
        private string _CREATED_BY;
        public virtual string CREATED_BY
        {
            get
            {
                return this._CREATED_BY;
            }
            set
            {
                this._CREATED_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _CREATED_DATE;
        public virtual DateTime? CREATED_DATE
        {
            get
            {
                return this._CREATED_DATE;
            }
            set
            {
                this._CREATED_DATE = value;
            }
        }

        /// Column Comment...
        private string _UPDATE_BY;
        public virtual string UPDATE_BY
        {
            get
            {
                return this._UPDATE_BY;
            }
            set
            {
                this._UPDATE_BY = value;
            }
        }

        /// Column Comment...
        private DateTime? _UPDATE_DATE;
        public virtual DateTime? UPDATE_DATE
        {
            get
            {
                return this._UPDATE_DATE;
            }
            set
            {
                this._UPDATE_DATE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEFECT_RESPONSIBILITY;
        public virtual decimal PK_ID_DEFECT_RESPONSIBILITY
        {
            get
            {
                return this._PK_ID_DEFECT_RESPONSIBILITY;
            }
            set
            {
                this._PK_ID_DEFECT_RESPONSIBILITY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEFECT_RANK;
        public virtual decimal PK_ID_DEFECT_RANK
        {
            get
            {
                return this._PK_ID_DEFECT_RANK;
            }
            set
            {
                this._PK_ID_DEFECT_RANK = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_ABNORMAL_CONDITION;
        public virtual decimal PK_ID_ABNORMAL_CONDITION
        {
            get
            {
                return this._PK_ID_ABNORMAL_CONDITION;
            }
            set
            {
                this._PK_ID_ABNORMAL_CONDITION = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEFECT_CATEGORY;
        public virtual decimal PK_ID_DEFECT_CATEGORY
        {
            get
            {
                return this._PK_ID_DEFECT_CATEGORY;
            }
            set
            {
                this._PK_ID_DEFECT_CATEGORY = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEFECT_FEEDBACK_LINE;
        public virtual decimal PK_ID_DEFECT_FEEDBACK_LINE
        {
            get
            {
                return this._PK_ID_DEFECT_FEEDBACK_LINE;
            }
            set
            {
                this._PK_ID_DEFECT_FEEDBACK_LINE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_DEFECT_FEEDBACK_PROCESS_NAME;
        public virtual decimal PK_ID_DEFECT_FEEDBACK_PROCESS_NAME
        {
            get
            {
                return this._PK_ID_DEFECT_FEEDBACK_PROCESS_NAME;
            }
            set
            {
                this._PK_ID_DEFECT_FEEDBACK_PROCESS_NAME = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_VEHICLE_ZONE;
        public virtual decimal PK_ID_VEHICLE_ZONE
        {
            get
            {
                return this._PK_ID_VEHICLE_ZONE;
            }
            set
            {
                this._PK_ID_VEHICLE_ZONE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_AREA_MAIN;
        public virtual decimal PK_ID_AREA_MAIN
        {
            get
            {
                return this._PK_ID_AREA_MAIN;
            }
            set
            {
                this._PK_ID_AREA_MAIN = value;
            }
        }

        /// Column Comment...
        private string _SUFFIX_LENGTH;
        public virtual string SUFFIX_LENGTH
        {
            get
            {
                return this._SUFFIX_LENGTH;
            }
            set
            {
                this._SUFFIX_LENGTH = value;
            }
        }

        /// Column Comment...
        private string _COLOR_LENGTH;
        public virtual string COLOR_LENGTH
        {
            get
            {
                return this._COLOR_LENGTH;
            }
            set
            {
                this._COLOR_LENGTH = value;
            }
        }

        /// Column Comment...
        private string _SUBASSPARTNO_LENGTH;
        public virtual string SUBASSPARTNO_LENGTH
        {
            get
            {
                return this._SUBASSPARTNO_LENGTH;
            }
            set
            {
                this._SUBASSPARTNO_LENGTH = value;
            }
        }

        /// Column Comment...
        private bool _IS_ACTIVE;
        public virtual bool IS_ACTIVE
        {
            get
            {
                return this._IS_ACTIVE;
            }
            set
            {
                this._IS_ACTIVE = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_LINE;
        public virtual decimal PK_ID_LINE
        {
            get
            {
                return this._PK_ID_LINE;
            }
            set
            {
                this._PK_ID_LINE = value;
            }
        }

        /// Column Comment...
        private decimal _QRCODE_LENGTH;
        public virtual decimal QRCODE_LENGTH
        {
            get
            {
                return this._QRCODE_LENGTH;
            }
            set
            {
                this._QRCODE_LENGTH = value;
            }
        }

        /// Column Comment...
        private decimal _KATASHIKI_FROM;
        public virtual decimal KATASHIKI_FROM
        {
            get
            {
                return this._KATASHIKI_FROM;
            }
            set
            {
                this._KATASHIKI_FROM = value;
            }
        }

        /// Column Comment...
        private decimal _KATASHIKI_TO;
        public virtual decimal KATASHIKI_TO
        {
            get
            {
                return this._KATASHIKI_TO;
            }
            set
            {
                this._KATASHIKI_TO = value;
            }
        }

        /// Column Comment...
        private string _KATASHIKI_LENGTH;
        public virtual string KATASHIKI_LENGTH
        {
            get
            {
                return this._KATASHIKI_LENGTH;
            }
            set
            {
                this._KATASHIKI_LENGTH = value;
            }
        }

        /// Column Comment...
        private decimal _PK_ID_MODEL;
        public virtual decimal PK_ID_MODEL
        {
            get
            {
                return this._PK_ID_MODEL;
            }
            set
            {
                this._PK_ID_MODEL = value;
            }
        }

    }
}
