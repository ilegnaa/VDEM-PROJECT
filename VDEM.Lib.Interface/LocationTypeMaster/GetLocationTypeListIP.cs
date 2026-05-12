using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.LocationTypeMaster
{
	[DataContract]
	public class GetLocationTypeListIP : InputDto
	{
		[DataMember]
		public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }

        public GetLocationTypeListIP()
		{
			isActive = string.Empty;
            plantName = string.Empty;
		}
	}
}
