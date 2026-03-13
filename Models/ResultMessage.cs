using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class ResultMessage
    {
        public bool result { get; set; }
        public string message { get; set; }
        public object _obj { get; set; }
    }
}
