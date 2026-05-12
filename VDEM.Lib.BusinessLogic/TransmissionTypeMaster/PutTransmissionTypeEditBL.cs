using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransmissionTypeMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.TransmissionTypeMaster
{
    public class PutTransmissionTypeEditBL : BusinessLogicBC
    {
        public PutTransmissionTypeEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransmissionTypeEdit(ref PutTransmissionTypeEditIP ip, ref PutTransmissionTypeEditOP op)
        {
            
            if (ip.TransmissionTypeMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.TransmissionTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_TRANSMISSION_TYPE> tmpTransmissionType = new List<TB_M_TRANSMISSION_TYPE>();
            whereCondition = "WHERE PK_ID = " + ip.TransmissionTypeMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTransmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpTransmissionType.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.TransmissionTypeMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpTransmissionType[0].IS_ACTIVE != ip.TransmissionTypeMaster.IS_ACTIVE)
            {
                if (ip.TransmissionTypeMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_TRANSMISSION_TYPE = " + ip.TransmissionTypeMaster.PK_ID);

                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    if (tmpData.Tables.Count > 0)
                    {
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSuffix"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", suffix";
                            }
                            else
                            {
                                op.returnMessage = "This transmission type is referenced to suffix";
                            }
                        }

                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }

            if (ip.TransmissionTypeMaster.TRANSMISSION_CODE != tmpTransmissionType[0].TRANSMISSION_CODE)
            {
                List<TB_M_TRANSMISSION_TYPE> tmp = new List<TB_M_TRANSMISSION_TYPE>();
                whereCondition = " Where TRANSMISSION_CODE = '" + ip.TransmissionTypeMaster.TRANSMISSION_CODE + "' AND PK_ID_PLANT = " + ip.TransmissionTypeMaster.PK_ID_PLANT;
                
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
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }

            if (ip.TransmissionTypeMaster.TRANSMISSION_NAME.ToUpper() != tmpTransmissionType[0].TRANSMISSION_NAME.ToUpper())
            {
                List<TB_M_TRANSMISSION_TYPE> tmp = new List<TB_M_TRANSMISSION_TYPE>();
                whereCondition = " Where TRANSMISSION_NAME = '" + ip.TransmissionTypeMaster.TRANSMISSION_NAME + "' AND PK_ID_PLANT = " + ip.TransmissionTypeMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Transmission Name";
                    return -1;
                }
            }

            tmpTransmissionType[0].PK_ID_PLANT = ip.TransmissionTypeMaster.PK_ID_PLANT;
            tmpTransmissionType[0].TRANSMISSION_CODE = ip.TransmissionTypeMaster.TRANSMISSION_CODE;
            tmpTransmissionType[0].TRANSMISSION_NAME = ip.TransmissionTypeMaster.TRANSMISSION_NAME;
            tmpTransmissionType[0].TRANSMISSION_NAME = ip.TransmissionTypeMaster.TRANSMISSION_NAME;
            tmpTransmissionType[0].IS_ACTIVE = ip.TransmissionTypeMaster.IS_ACTIVE;
            tmpTransmissionType[0].UPDATE_BY = ip.TransmissionTypeMaster.UPDATE_BY;
            tmpTransmissionType[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpTransmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.TransmissionTypeMaster = tmpTransmissionType[0];

            return rc;
        }
    }
}
