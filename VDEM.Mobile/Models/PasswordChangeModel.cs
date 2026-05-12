using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class PasswordChangeRequest
    {
        [JsonProperty("userId")]
        public string userId { get; set; }
        [JsonProperty("oldPassword")]
        public string oldPassword { get; set; }

        [JsonProperty("newPassword")]
        public string newPassword { get; set; }
    }

    public class PasswordChangeResponse
    {
        [JsonProperty("userId")]
        public string userId { get; set; }
    }
}
