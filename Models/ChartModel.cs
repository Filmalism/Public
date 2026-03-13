using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{

    public class ChartQueryModel
    {
        public int StartMonth { get; set; }
        public int EndMonth { get; set; }
        public int StartYear { get; set; }
        public int EndYear { get; set; }
        public string Region { get; set; }
        public string Unit { get; set; }
        public int PlantId { get; set; }
        public string listPlantId { get; set; }
    }

    public class ChartDataModel
    {
        public List<ChartLabelModel> ChartLabels { get; set; }
        public List<ChartDataSetModel> DataSets { get; set; }
    }

    public class ChartDataSetModel
    {
        public string Label { get; set; }
        public double[] DataPoint { get; set; }
        //public List<ChartLabelModel> ChartLabels { get; set; }
    }

    public class ChartLabelModel
    {
        public string Label { get; set; }
    }

    
}
