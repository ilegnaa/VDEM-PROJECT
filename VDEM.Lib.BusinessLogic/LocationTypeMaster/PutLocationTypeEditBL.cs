using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LocationTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.LocationTypeMaster
{
    public class PutLocationTypeEditBL : BusinessLogicBC
    {
        public PutLocationTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutLocationTypeEdit(ref PutLocationTypeEditIP ip, ref PutLocationTypeEditOP op)
        {

            if (ip.locationTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.locationTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_LOCATION_TYPE> tmpLocationType = new List<TB_M_LOCATION_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.locationTypeMaster.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLocationType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpLocationType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.locationTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            //if (tmpLocationType[0].IS_ACTIVE != ip.locationTypeMaster.IS_ACTIVE)
            //{
            //    if (ip.locationTypeMaster.IS_ACTIVE == false)
            //    {
            //        DataTable oData = new DataTable();
            //        DataSet tmpData = new DataSet();
            //        List<string> QuerLists = new List<string>();
            //        string strQuery;

            //        QuerLists.Add("select Count(*) as tmpKatashiki from TB_M_KATASHIKI_MASTER where PK_ID_ENGINE_TYPE = " + ip.locationTypeMaster.PK_ID + " and IS_ACTIVE = 1");

            //        rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
            //        if (rc < 0)
            //        {
            //            log.Error("Error: " + errorMessage);
            //            op.returnValue = rc;
            //            op.returnMessage = errorMessage;
            //            return rc;
            //        }

            //        if (tmpData.Tables.Count > 0)
            //        {
            //            bool isReturn = false;
            //            if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpKatashiki"]) > 0)
            //            {
            //                isReturn = true;
            //                if (op.returnMessage != null)
            //                {
            //                    op.returnMessage = op.returnMessage + ", katashiki";
            //                }
            //                else
            //                {
            //                    op.returnMessage = "This location type is referenced to katashiki";
            //                }
            //            }

            //            if (isReturn == true)
            //            {
            //                op.returnValue = -9;
            //                return -1;
            //            }
            //        }
            //    }
            //}

            if (ip.locationTypeMaster.LOCATION_CODE != tmpLocationType[0].LOCATION_CODE)
            {
                List<TB_M_LOCATION_TYPE> tmp = new List<TB_M_LOCATION_TYPE>();
                whereCondition = " Where LOCATION_CODE = '" + ip.locationTypeMaster.LOCATION_CODE + "'";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = "Duplicate Code Entry";
                    return -1;
                }
            }

            if (ip.locationTypeMaster.LOCATION_NAME.ToUpper() != tmpLocationType[0].LOCATION_NAME.ToUpper())
            {
                List<TB_M_LOCATION_TYPE> tmp = new List<TB_M_LOCATION_TYPE>();
                whereCondition = " Where LOCATION_NAME = '" + ip.locationTypeMaster.LOCATION_NAME + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -3;
                    op.returnMessage = "Duplicate Location Name";
                    return -1;
                }
            }

            tmpLocationType[0].LOCATION_CODE = ip.locationTypeMaster.LOCATION_CODE;
            tmpLocationType[0].LOCATION_NAME = ip.locationTypeMaster.LOCATION_NAME;
            tmpLocationType[0].SLOTS = ip.locationTypeMaster.SLOTS;
            tmpLocationType[0].IS_ACTIVE = ip.locationTypeMaster.IS_ACTIVE;
            tmpLocationType[0].UPDATE_BY = ip.locationTypeMaster.UPDATE_BY;
            tmpLocationType[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpLocationType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.locationTypeMaster = tmpLocationType[0];

            return rc;
        }
    }
}
