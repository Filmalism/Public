using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Models
{

    public class GroupPermissionModel 
    { 
        public int permission_id { get; set; }
        public int group_id { get; set; }
        public int menu_id { get; set; }
        public bool viewable { get; set; }
        public bool editable { get; set; }
    }

    public class MSGraphGroupResponeModel { 
        List<GroupModel> value { get; set; }
    }

    public class GroupModel
    {
        public int group_id { get; set; }
        public string group_name { get; set; }
        public string group_desc { get; set; }
        public bool admin_invoker { get; set; }
        public bool active { get; set; }
        public string id { get; set; }
        public string displayName { get; set; }
        public string base_region { get; set; }
        public string object_role { get; set; }
    }

    public class UserGroupModel
    { 
        public int usergroup_id { get; set; }
        public int user_id { get; set; }
        public int group_id { get; set; }
    }

    public class MenuModel
    {
        public int menu_id { get; set; }
        public string menu_name { get; set; }
        public string menu_label { get; set; }
        public string category { get; set; }
        public string sub_category { get; set; }
        public string url_action { get; set; }
        public bool active { get; set; }
    }

    public class QueryModel { 
        public string searchText { get; set; }
        public int menu_id { get; set; }
        public int group_id { get; set; }
    }

    public class MenuMasterModel { 
        public List<MenuCategory> menu_list { get; set; }
    }

    public class MenuCategory {
        public string main_category { get; set; }
        public List<MenuSubCategory> list_sub_items {get;set;}
    }

    public class MenuSubCategory { 
        public string sub_category { get; set; }
        public List<MenuItem> menu_items { get; set; }
    }

    public class MenuItem { 
        public string link_url { get; set; }
        public string menu_label { get; set; }
    }
}
