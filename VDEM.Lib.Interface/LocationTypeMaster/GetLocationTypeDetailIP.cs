using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.LocationTypeMaster
{
	[DataContract]
	public class GetLocationTypeDetailIP : InputDto
	{
		[DataMember]
		public string pkId { get; set; }

		public GetLocationTypeDetailIP()
		{
			pkId = string.Empty;
		}
	}
}
