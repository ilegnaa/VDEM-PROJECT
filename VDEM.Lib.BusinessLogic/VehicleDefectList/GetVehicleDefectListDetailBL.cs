using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleDefectList;
using System.IO;
using System;

namespace VDEM.Lib.BusinessLogic.VehicleDefectList
{
    public class GetVehicleDefectListDetailBL : BusinessLogicBC
    {
        public GetVehicleDefectListDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific image.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing image data</returns>
        public int GetVehicleDefectListDetail(ref GetVehicleDefectListDetailIP ip, ref GetVehicleDefectListDetailOP op)
        {
            if (!string.IsNullOrWhiteSpace(ip.ImagePath))
            {
                System.IO.FileInfo syncFile = new System.IO.FileInfo(ip.ImagePath);

                if (syncFile.Exists)
                {
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(ip.ImagePath);
                    op.ItemImage = Convert.ToBase64String(filebyteArr);
                }
            }
                return rc;
        }
    }
}
