using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class PlantModel
    {
        public int plant_id { get; set; }
        public string name { get; set; }
        public string region { get; set; }
        public double co2_kwh { get; set; }
        public double co2_water { get; set; }
        public double co2_gas { get; set; }
        public double water_reduct_goal { get; set; }
        public double energy_reduct_goal { get; set; }
        public bool active { get; set; }
    }

    public class GoalRegionModel {
        public string region { get; set; }
        public List<GoaltModel> goal { get; set; }
    }

    public class GoaltModel
    {
        public string region { get; set; }
        public double water { get; set; }
        public double energy { get; set; }
    }
}
