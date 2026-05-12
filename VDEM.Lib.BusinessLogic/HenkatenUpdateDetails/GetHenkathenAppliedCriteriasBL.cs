using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenUpdateDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenUpdateDetails
{
    public class GetHenkathenAppliedCriteriasBL : BusinessLogicBC
    {
        public GetHenkathenAppliedCriteriasBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetHenkathenAppliedCriterias(ref GetHenkathenAppliedCriteriasIP ip, ref GetHenkathenAppliedCriteriasOP op)
        {
            try
            {
                DataTable tmphenCriterias = new DataTable();
                string SqlQuery = string.Empty;
                SqlQuery = @"DECLARE @PK_ID INT;
DECLARE @SELECTED_TYPE VARCHAR(MAX);
DECLARE @SUFFIXES TABLE (VEHICLE_SUFFIX_CODE VARCHAR(MAX));  
DECLARE @COLORS TABLE (VEHICLE_COLOR_CODE VARCHAR(MAX));   
DECLARE @MODELS TABLE (PK_ID VARCHAR(MAX));
DECLARE @CLR_WITH_SUFFIX TABLE (COLOR_SUFFIX VARCHAR(MAX));
DECLARE @SELECTIONCRITERIA VARCHAR(MAX);
SET @PK_ID = {0};

SELECT @SELECTED_TYPE = SELECTED_TYPES, @SELECTIONCRITERIA = SELECTION_CRITERIA
FROM TB_R_HENKATEN_DETAILS 
WHERE PK_ID = @PK_ID;

-- Insert DISTINCT Suffixes
INSERT INTO @SUFFIXES (VEHICLE_SUFFIX_CODE)
                            SELECT DISTINCT  CONCAT(sm.VEHICLE_SUFFIX_CODE,MSFM.VEHICLE_MANUAL_CODE) as VEHICLE_SUFFIX_CODE
FROM TB_R_HENKATEN_SFX_MAP sfx
JOIN TB_M_SUFFIX_MASTER sm
    ON sfx.PK_ID_SUFFIX = sm.PK_ID
JOIN TB_M_MANUAL_SFX_MAP MSFM ON MSFM.PK_ID = sfx.PK_ID_MANUAL
WHERE PK_ID_HENKATEN = @PK_ID;

-- Insert Combined Color + Suffix WITHOUT DISTINCT
INSERT INTO @CLR_WITH_SUFFIX (COLOR_SUFFIX)
SELECT CONCAT(sm.VEHICLE_SUFFIX_CODE,MSFM.VEHICLE_MANUAL_CODE) + '-' + mc.VEHICLE_COLOR_CODE
FROM TB_R_HENKATEN_SFX_MAP sfx
JOIN TB_M_SUFFIX_MASTER sm ON sfx.PK_ID_SUFFIX = sm.PK_ID
JOIN TB_M_MODEL_COLOR mc ON sfx.PK_ID_COLOR = mc.PK_ID
JOIN TB_M_MANUAL_SFX_MAP MSFM ON MSFM.PK_ID = sfx.PK_ID_MANUAL
WHERE PK_ID_HENKATEN = @PK_ID;

-- Insert DISTINCT Models
INSERT INTO @MODELS (PK_ID)
SELECT DISTINCT mm.PK_ID
FROM TB_R_HENKATEN_SFX_MAP sfx
JOIN TB_M_MODEL_MASTER mm 
    ON sfx.PK_ID_MODEL = mm.PK_ID
WHERE PK_ID_HENKATEN = @PK_ID;

-- Final Output
SELECT 'SELECTED_TYPE' AS ResultType, @SELECTED_TYPE AS ResultValue
UNION ALL
SELECT 'SELECTIONCRITERIA', @SELECTIONCRITERIA
UNION ALL
SELECT 'SUFFIXES', VEHICLE_SUFFIX_CODE FROM @SUFFIXES
UNION ALL
SELECT 'COLORS', COLOR_SUFFIX FROM @CLR_WITH_SUFFIX
UNION ALL
SELECT 'MODELS', PK_ID FROM @MODELS;



                                 ";
                List<string> sParams = new List<string>();
                sParams.Add(ip.pk_Id_Henkaten.ToString());
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmphenCriterias);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.selected_Type = new List<string>();
                op.suffix = new List<string>();
                op.color = new List<string>();
                foreach (DataRow row in tmphenCriterias.Rows)
                {
                    string resultType = row["ResultType"].ToString();
                    string resultValue = row["ResultValue"].ToString();
                    if (resultType == "SELECTED_TYPE")
                    {
                        op.selected_Type = resultValue
                                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                            .Select(s => s.Trim())
                                            .ToList();
                    }
                    else if (resultType == "SUFFIXES")
                    {
                        op.suffix.Add(resultValue);
                    }
                    else if (resultType == "COLORS")
                    {
                        op.color.Add(resultValue);
                    }
                    else if (resultType == "SELECTIONCRITERIA")
                    {
                        int.TryParse(resultValue, out int parsedValue);
                        op.selectionCriteria= parsedValue;
                    }
                    else if(resultType == "MODELS")
                    {
                        int.TryParse(resultValue, out int parsedValue);
                        op.model.Add(parsedValue);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return rc;
        }
    }
}
