using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class DataSheetModel
    {
        public string plant { get; set; }
        public string region { get; set; }
        public double co2_cons_electric { get; set; }
        public double co2_cons_water { get; set; }
        public double co2_cons_gas { get; set; }
        public string unit { get; set; }
        public double salable { get; set; }
        public double salable_kg { get; set; }
        public double salable_pound { get; set; }
        public double tot_cons_electric { get; set; }
        public double tot_cons_water { get; set; }
        public double tot_cons_water_kwh { get; set; }
        public double tot_cons_gas_us { get; set; }
        public double tot_cons_gas_metric { get; set; }
        public double tot_cons_gas { get; set; }
        public double avg_energy { get; set; }
        public double avg_h2o { get; set; }
        public double co2_tot_electric { get; set; }
        public double co2_tot_water { get; set; }
        public double co2_tot_gas { get; set; }
        public double tot_tons_co2 { get; set; }
        public double avg_co2_emission { get; set; }
    }
}
