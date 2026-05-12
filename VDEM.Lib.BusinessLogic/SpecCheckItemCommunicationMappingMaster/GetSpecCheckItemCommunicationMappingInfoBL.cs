using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster
{
    public class GetSpecCheckItemCommunicationMappingInfoBL : BusinessLogicBC
    {
        public GetSpecCheckItemCommunicationMappingInfoBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Info of specific SpecCheckItemCommunicationMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemCommunicationMapping data</returns>
        public int GetSpecCheckItemCommunicationMappingInfo(ref GetSpecCheckItemCommunicationMappingInfoIP ip, ref GetSpecCheckItemCommunicationMappingInfoOP op)
        {
            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpProcessMap = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();


            if ( ip.specItemPkId != "")
            {
                whereCondition = "WHERE IS_ACTIVE = 1 AND PK_ID_SPEC_CHECKITEM ="  + ip.specItemPkId +"AND SPEC_CONDITION!= 'Out Of Spec' " ;
            }
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error fetching spec conditions: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var specCondition in tmpSpecCondition)
            {
                whereCondition = "WHERE IS_ACTIVE = 1 AND PK_ID_SPEC_CONDITION = " + specCondition.PK_ID;

                tmpProcessMap.Clear();

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcessMap);
                if (rc < 0)
                {
                    log.Error("Error fetching process spec condition map: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                bool isMapped = tmpProcessMap.Count > 0;


                var mapObject = new MapObject
                {
                    specItem = specCondition.PK_ID_SPEC_CHECKITEM.ToString(),
                    specCondition = specCondition.PK_ID.ToString(),
                    isMapped = isMapped
                };

                op.ProcessMapData.Add(mapObject);
            }

            return rc;
        }
    }
}