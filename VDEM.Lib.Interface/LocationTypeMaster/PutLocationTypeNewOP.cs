using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LocationTypeMaster
{
	[DataContract]
	public class PutLocationTypeNewOP : OutputDto
	{
		[DataMember]
		public TB_M_LOCATION_TYPE locationTypeMaster { get; set; }

		public PutLocationTypeNewOP()
		{
			locationTypeMaster = new TB_M_LOCATION_TYPE();
		}
	}
}
