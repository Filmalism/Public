using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{
    public class DashboardTargetModel 
    { 
        public string ChartTitle { get; set; }
        public double py_target { get; set; }
        public double cy_target_line { get; set; }
        public double cy_average { get; set; }
        public int previous_year { get; set; }
        public int current_year { get; set; }
        public double jan_act { get; set; }
        public double feb_act { get; set; }
        public double mar_act { get; set; }
        public double apr_act { get; set; }
        public double may_act { get; set; }
        public double jun_act { get; set; }
        public double jul_act { get; set; }
        public double aug_act { get; set; }
        public double sep_act { get; set; }
        public double oct_act { get; set; }
        public double nov_act { get; set; }
        public double dec_act { get; set; }
    }

    public class TargetGoalWaterModel
    {
        public int previous_year { get; set; }
        public int current_year { get; set; }
        public int current_month { get; set; }

        public string headTitle { get; set; }

        public Dictionary<string, List<TargetGoalWaterRecord>> RegionTarget { get; set; }

        //public List<TargetGoalRegion> RegionList { get; set; }

        //public List<TargetGoalWaterRecord> NATargetGoal { get; set; }
        //public List<TargetGoalWaterRecord> EUROPETargetGoal { get; set; }

        //public List<TargetGoalWaterRecord> LATargetGoal { get; set; }
        //public List<TargetGoalWaterRecord> ASIATargetGoal { get; set; }
        public TargetGoalWaterRecord AMPTargetGoal { get; set; }
        //public Dictionary<string, int>  {get;set;}
    }

    public class TargetGoalRegion {
        public Dictionary<string, List<TargetGoalWaterRecord>> RegionTarget { get; set; }
    }

    public class TargetGoalWaterRecord {
        public string plant_name { get; set; }
        public double previous_ytd { get; set; }
        public double previous_fy { get; set; }
        public double current_ytd { get; set; }
        public double current_target { get; set; }
        public double reduction_ytd { get; set; }
        public double reduction_fy { get; set; }
        public double reduction_target { get; set; }
        public double reduction_target_actual { get; set; }
        public double budget_sale_unit { get; set; }
        public double budget_consumption { get; set; }
    }



}
