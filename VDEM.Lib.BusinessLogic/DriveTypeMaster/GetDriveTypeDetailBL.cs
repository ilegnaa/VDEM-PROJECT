using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DriveTypeMaster;

namespace VDEM.Lib.BusinessLogic.DriveTypeMaster
{
    public class GetDriveTypeDetailBL : BusinessLogicBC
    {
        public GetDriveTypeDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Drive Type Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Drive Type data</returns>
        public int GetDriveTypeDetail(ref GetDriveTypeDetailIP ip, ref GetDriveTypeDetailOP op)
        {
            
            TB_M_DRIVE_TYPE tmpDriveType = new TB_M_DRIVE_TYPE();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDriveType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.DriveTypeMaster = tmpDriveType;
            return rc;
        }
    }
}
