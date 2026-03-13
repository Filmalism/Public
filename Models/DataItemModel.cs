using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{

    public class DataItemGroupModel {
        public int data_group_id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public List<DataItemModel> items { get; set; }
    }

    public class DataItemModel
    {
        public int data_item_id { get; set; }
        public string name { get; set; }
        public string value { get; set; }

    }
}
