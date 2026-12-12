using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.Models.Request.GetToken
{
    public class GetTokenRequest
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }
}