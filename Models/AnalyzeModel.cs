using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class AnalyzeModel
    {
        public double co2_kwh { get; set; }
        public double co2_water { get; set; }
        public double co2_gas { get; set; }
        public double salable_net_pound { get; set; }
        public double salable_net_kg { get; set; }
        public double elect_cons { get; set; }
        public double water_cons { get; set; }
        public double water_cons_kwh { get; set; }
        public double gas_cons_cft { get; set; }
        public double tot_tons_co2_electric { get; set; }
        public double tot_tons_co2_water { get; set; }
        public double co2_cft { get; set; }
        public double water_reduct_goal { get; set; }
        public double energy_reduct_goal { get; set; }
        public int entry_month { get; set; }
        public int entry_year { get; set; }
        public int plant_id { get; set; }
        public string name { get; set; }
        public string region { get; set; }
        public double water_reduct_goal_actual { get; set; }
        public double energy_reduct_goal_actual { get; set; }
        public double budget_sale_unit { get; set; }
        public double budget_energy_consume { get; set; }
        public double budget_water_consume { get; set; }
    }

    public class AnalyzeQuery {
        public int previous_year { get; set; }
        public int current_year { get; set; }
        public int current_month { get; set; }
        public string unit { get; set; }

        public string type { get; set; }
    }
}
