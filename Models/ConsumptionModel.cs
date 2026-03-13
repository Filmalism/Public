using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class ConsumptionModel
    {
        public int entry_id { get; set; }
        public int plant_id { get; set; }
        public DateTime entry_date { get; set; }
        public int entry_month { get; set; }
        public int entry_year { get; set; }
        public string region { get; set; }
        public double salable { get; set; }
        public string unit_salable { get; set; }
        public double elect_cons { get; set; }
        public string elect_cons_unit { get; set; }
        public double water_cons { get; set; }
        public string water_cons_unit { get; set; }
        public double gas_cons { get; set; }
        public string gas_cons_unit { get; set; }
        public double elect_cost { get; set; }
        public double water_cost { get; set; }
        public double gas_cost { get; set; }
        public double exchange_rate { get; set; }
        public double co2_kwh { get; set; }
        public double co2_water { get; set; }
        public double co2_gas { get; set; }
        public double water_reduct_goal { get; set; }
        public double energy_reduct_goal { get; set; }
        public string comments { get; set; }
        public string username { get; set; }
        public string plant_name { get; set; }
        public int user_id { get; set; }

    }

    public class SearchDataModel{
        public int plant_id { get; set; }
        public int entry_month { get; set; }
        public int entry_year { get; set; }
        public string plant_text { get; set; }
        public string region { get; set; }
        public List<string> listRegion { get; set; }
    }

    public class EntryKeyModel {
        public int entry_id { get; set; }
    }

    public class TargetReductionModel { 
        public int target_id { get; set; }
        public int plant_id { get; set; }
        public string plant_name { get; set; }
        public int year { get; set; }
        public double issue_qty { get; set; }
        public string issue_qty_unit { get; set; }
        public double elect_cons { get; set; }
        public string elect_cons_unit { get; set; }
        public double water_cons { get; set; }
        public string water_cons_unit { get; set; }
        public string comments { get; set; }
        public int user_id { get; set; }
    }
}
