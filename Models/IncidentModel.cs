using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class IncidentModel
    {
        public int incident_id { get; set; }
        public int plant_id { get; set; }
        public string plant { get; set; }
        public DateTime entry_date { get; set; }
        public int entry_month { get; set; }
        public int entry_year { get; set; }
        public string region { get; set; }
        public int head_count { get; set; }
        public int workable_days { get; set; }
        public double lost_hours { get; set; }
        public double num_days_without_oshas { get; set; }
        public DateTime user_datetime { get; set; }
        public int user_id { get; set; }
        public string user_name { get; set; }
        public List<IncidentDetailModel> incident_items { get; set; }
    }

    public class IncidentDetailModel { 
        public int inc_detail_id { get; set; }
        public int incident_id { get; set; }
        public IncidentMasterModel incident { get; set; }
        public int tot_incident { get; set; }
    }

    public class IncidentMasterModel { 
        public int id { get; set; }
        public int seq { get; set; }
        public string incident_type { get; set; }
        public string incident { get; set; }
        public bool active { get; set; }
    }

    public class IncidentQuery { 
        public int incident_id { get; set; }
        public int plant_id { get; set; }
        public int from_month { get; set; }
        public int to_month { get; set; }
        public int from_year { get; set; }
        public int to_year { get; set; }
    }
}
