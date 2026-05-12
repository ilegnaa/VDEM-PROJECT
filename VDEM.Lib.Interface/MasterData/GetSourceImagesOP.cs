using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.MasterData
{
    [DataContract]
    public class GetSourceImagesOP : OutputDto
    {
        [DataMember]
        public List<ImageDetails> imageLists { get; set; }
        public GetSourceImagesOP()
        {
            imageLists = new List<ImageDetails>();
        }
    }
    [DataContract]
    public class ImageDetails
    {
        [DataMember]
        public decimal pkId { get; set; }
        [DataMember]
        public string imageContent { get; set; }
        [DataMember]
        public string filePath { get; set; }
        public ImageDetails()
        {
            pkId = 0;
            imageContent = string.Empty;
            filePath = string.Empty;
        }
    }
}
