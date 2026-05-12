using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class LoginModel
    {
        [JsonProperty("userId")]
        public string userId { get; set; }
        [JsonProperty("userPassword")]
        public string userPassword { get; set; }
    }
    public class LoginResponse
    {
        [JsonProperty("token")]
        public string token { get; set; }
        [JsonProperty("userId")]
        public string userId { get; set; }
        [JsonProperty("userFirstName")]
        public string userFirstName { get; set; }
        [JsonProperty("userLastName")]
        public string userLastName { get; set; }
        [JsonProperty("shiftID")]
        public int shiftID { get; set; }
        [JsonProperty("shiftName")]
        public string shiftName { get; set; }
        [JsonProperty("userRoleID")]
        public int userRoleID { get; set; }

    }
}
