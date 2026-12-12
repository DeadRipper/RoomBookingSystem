using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.Models.Models.AuthModels
{
    public class AuthModel
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime CreationDate { get; set; }
        public int ErrorCode { get; set; }
    }
}