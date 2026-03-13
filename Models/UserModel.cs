using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class UserModel
    {
        public int user_id { get; set; }
        public string user_name { get; set; }
        public string password { get; set; }
        public string mail { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public bool active { get; set; }
        public int session_id { get; set; }
        public string token { get; set; }
        public string[] ad_group { get; set; }
        public string[] region { get; set; }
        public string user_role { get; set; }
        public string obj_id { get; set; }
    }
}
