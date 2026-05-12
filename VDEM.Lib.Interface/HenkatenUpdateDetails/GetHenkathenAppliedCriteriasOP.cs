using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenUpdateDetails
{
    [DataContract]
    public class GetHenkathenAppliedCriteriasOP : OutputDto
    {
        [DataMember]
        public List<string> selected_Type=new List<string>();
        [DataMember]
        public List<string> suffix=new List<string>();
        [DataMember]
        public List<string> color=new List<string>();
        [DataMember]
        public int selectionCriteria {  get; set; }
        [DataMember]
        public List<int> model = new List<int>();

        public GetHenkathenAppliedCriteriasOP()
        {
            selected_Type = new List<string>();
            suffix = new List<string>();
            color = new List<string>();
            selectionCriteria = 0;
            model = new List<int>();
        }
    }
}
