using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class MyResult
    {
        public MyResult() {
            Data = new List<Dictionary<string, object>>();
        }

        public Boolean IsSuccess { get; set; }
        public List<Dictionary<string, object>> Data{get;set;}
        public string ErrorDescription { get; set; }
        public TimeSpan timeSpan { get; set; }
    }
}