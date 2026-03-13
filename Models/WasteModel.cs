using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class SearchWasteModel { 
        public string search_text { get; set; }
        public string search_id { get; set; }
        public int get_by_id { get; set; }
        public int plant_id { get; set; }
        public int waste_type_id { get; set; }
        public int search_year { get; set; }
        public int search_month { get; set; }
        public string region { get; set; }
        public string metric { get; set; }
    }
    public class WasteDestinationTypeModel
    {
        public int dest_id { get; set; }
        public string destination { get; set; }
        public bool active { get; set; }
    }

    public class WasteTypeModel 
    { 
        public int waste_type_id { get; set; }
        public string waste_type { get; set; }
        public bool active { get; set; }
    }

    public class WasteConsumeModel 
    { 
        public int waste_consume_id { get; set; }
        public PlantModel plant { get; set; }
        public int entry_month { get; set; }
        public int entry_year { get; set; }
        public WasteTypeModel waste_type { get; set; }
        public WasteDestinationTypeModel waste_destination { get; set; }
        public double waste_value { get; set; }
        public string waste_unit { get; set; }
        public string user_name { get; set; }
        public DateTime user_date { get; set; }

        public int plant_id { get; set; }
        public string plant_region { get; set; }

    }

    public class WasteDataSheetModel {
        public PlantModel plant { get; set; }
        public int entry_month { get; set; }
        public int entry_year { get; set; }
        public Dictionary<string,WasteTypeDataSheetModel> waste_detail { get; set; }
    }

    public class WasteTypeDataSheetModel { 
        public string waste_type { get; set; }
        public double waste_value { get; set; }
        public string waste_unit { get; set; }
        public string destination { get; set; }
    }

    public class WastePlantDestination { 
        public int plant_dest_id { get; set; }
        public PlantModel plant { get; set; }
        public WasteTypeModel waste_type { get; set; }
        public WasteDestinationTypeModel destination { get; set; }
        public bool active { get; set; }
    }

    public class WasteTargetModel { 
        public int waste_target_id { get; set;  }
        public int plant_id { get; set; }
        public string plant { get; set; }
        public string plant_region { get; set; }
        public int entry_year { get; set; }
        public int dest_id { get; set; }
        public string destination { get; set; }
        public double waste_value { get; set; }
        public string waste_unit { get; set; }
        public string user_name { get; set; }
        public DateTime user_date { get; set; }
        public double salable_target { get; set; }
    }

    public class WasteGenerateModel { 
        public int year_generate { get; set; }
        public string region { get; set; }
        public string plant { get; set; }
        public string destination { get; set; }
        public double jan { get; set; }
        public double feb { get; set; }
        public double mar { get; set; }
        public double apr { get; set; }
        public double may { get; set; }
        public double jun { get; set; }
        public double jul { get; set; }
        public double aug { get; set; }
        public double sep { get; set; }
        public double oct { get; set; }
        public double nov { get; set; }
        public double dec { get; set; }
        public string unit { get; set; }
        public double total { get; set; }
        public double target_total { get; set; }
    }

    public class DashboardWasteModel { 
        public int previous_year { get; set; }
        public int current_year { get; set; }
        public double avg_pv_year { get; set; }
        public double avg_cur_year { get; set; }
        public double jan_avg { get; set; }
        public double feb_avg { get; set; }
        public double mar_avg { get; set; }
        public double apr_avg { get; set; }
        public double may_avg { get; set; }
        public double jun_avg { get; set; }
        public double jul_avg { get; set; }
        public double aug_avg { get; set; }
        public double sep_avg { get; set; }
        public double oct_avg { get; set; }
        public double nov_avg { get; set; }
        public double dec_avg { get; set; }
        public double target_line { get; set; }
        public List<DashboardWasteDetailModel> waste_detail { get; set; }
        public DashboardWasteDetailModel waste_total { get; set; }
        public DashboardWasteDetailModel waste_target { get; set; }
    }

    public class DashboardWasteDetailModel { 
        public string WasteType { get; set; }
        public double Disposal { get; set; }
        public double Landfill { get; set; }
        public double Recycle { get; set; }
        public double Total { get; set; }
    }
}
