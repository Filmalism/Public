using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.Data
{
    public class Permission
    {
        public ResultMessage UpdateMenuItem(string dbConn, MenuModel objMenu) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) 
                {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("update [dbo].[tbMenu] set menu_label=@menu_label,category=@category,sub_category=@sub_category,url_action=@url_action,active=@active where menu_id = @menu_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@menu_label", SqlDbType.NVarChar).Value = objMenu.menu_label;
                        command.Parameters.Add("@category", SqlDbType.NVarChar).Value = objMenu.category;
                        command.Parameters.Add("@sub_category", SqlDbType.NVarChar).Value = objMenu.sub_category;
                        command.Parameters.Add("@url_action", SqlDbType.NVarChar).Value = objMenu.url_action;
                        command.Parameters.Add("@active", SqlDbType.Bit).Value = objMenu.active;
                        command.Parameters.Add("@menu_id", SqlDbType.Int).Value = objMenu.menu_id;
                        SqlExtension.ExcuteNonQuery(command);
                    }

                    result.result = true;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }
        public ResultMessage AddNewMenuItem(string dbConn, MenuModel objMenu) {
            ResultMessage result = new ResultMessage();
            try
            {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("insert into [dbo].[tbMenu](menu_name,menu_label,category,sub_category,url_action,active) ");
                    sb.Append(" values(@menu_name,@menu_label,@category,@sub_category,@url_action,1); SELECT CAST(scope_identity() AS int);");

                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@menu_name", SqlDbType.NVarChar).Value = objMenu.menu_name;
                        command.Parameters.Add("@menu_label", SqlDbType.NVarChar).Value = objMenu.menu_label;
                        command.Parameters.Add("@category", SqlDbType.NVarChar).Value = objMenu.category;
                        command.Parameters.Add("@sub_category", SqlDbType.NVarChar).Value = objMenu.sub_category;
                        command.Parameters.Add("@url_action", SqlDbType.NVarChar).Value = objMenu.url_action;
                        objMenu.menu_id = SqlExtension.QueryScalar(command);
                        result.result = true;
                        result._obj = objMenu;
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage GetMenuItem(string dbConn, QueryModel _query) {
            ResultMessage result = new ResultMessage();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select menu_id,menu_name,menu_label,category,sub_category,url_action,active from [tbMenu] where menu_id = @menu_id");
                string _sql = sb.ToString();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@menu_id", SqlDbType.Int).Value = _query.menu_id;

                        DataTable dtTable = SqlExtension.QueryTable(command);

                        if (dtTable.Rows.Count > 0) {
                            MenuModel _menu = new MenuModel();
                            _menu.menu_id = (int)dtTable.Rows[0]["menu_id"];
                            _menu.menu_name = (string)dtTable.Rows[0]["menu_name"];
                            _menu.menu_label = dtTable.Rows[0]["menu_label"] == DBNull.Value ? "" : (string)dtTable.Rows[0]["menu_label"];
                            _menu.category = dtTable.Rows[0]["category"] == DBNull.Value ? "" : (string)dtTable.Rows[0]["category"];
                            _menu.sub_category = dtTable.Rows[0]["sub_category"] == DBNull.Value ? "" : (string)dtTable.Rows[0]["sub_category"];
                            _menu.url_action = dtTable.Rows[0]["url_action"] == DBNull.Value ? "" : (string)dtTable.Rows[0]["url_action"];
                            _menu.active = dtTable.Rows[0]["active"] == DBNull.Value ? false : (bool)dtTable.Rows[0]["active"];
                            result._obj = _menu;
                        }

                        result.result = true;
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage SearchMenu(string dbConn, QueryModel _query) {
            ResultMessage result = new ResultMessage();
            try {
                List<MenuModel> _listMenu = new List<MenuModel>();
                StringBuilder sb = new StringBuilder();
                sb.Append("select menu_id,menu_name,menu_label,category,sub_category,url_action,active from [tbMenu] where menu_name like '%" + _query.searchText + "%' ");
                sb.Append("or menu_label like '%" + _query.searchText + "%'");
                string _sql = sb.ToString();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++) {
                            MenuModel _menu = new MenuModel();
                            _menu.menu_id = (int)dt.Rows[i]["menu_id"];
                            _menu.menu_name = (string)dt.Rows[i]["menu_name"];
                            _menu.menu_label = dt.Rows[i]["menu_label"] == DBNull.Value ? "" : (string)dt.Rows[i]["menu_label"];
                            _menu.category = dt.Rows[i]["category"] == DBNull.Value ? "" : (string)dt.Rows[i]["category"];
                            _menu.sub_category = dt.Rows[i]["sub_category"] == DBNull.Value ? "" : (string)dt.Rows[i]["sub_category"];
                            _menu.url_action = dt.Rows[i]["url_action"] == DBNull.Value ? "" : (string)dt.Rows[i]["url_action"];
                            _menu.active = dt.Rows[i]["active"] == DBNull.Value ? false : (bool)dt.Rows[i]["active"];
                            _listMenu.Add(_menu);
                        }

                        result._obj = _listMenu;
                        result.result = true;
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;

        }

        public ResultMessage DeleteMenuItem(string dbConn, List<QueryModel> _listMenu) {
            ResultMessage result = new ResultMessage();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [tbMenu] where menu_id = @menu_id");
                string _sql = sb.ToString();
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();

                    foreach (QueryModel _query in _listMenu) {
                        using (SqlCommand command = new SqlCommand(_sql, connection)) {
                            command.Parameters.Add("@menu_id", SqlDbType.Int).Value = _query.menu_id;
                            SqlExtension.ExcuteNonQuery(command);
                        }
                    }

                    result.result = true;
                    result.message = "Data has been deleted";
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;

        }

        // ====== Group Management process

        public ResultMessage AddNewGroup(string dbConn, GroupModel _group) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("insert into [dbo].[tbGroup]([group_name],[group_desc],[admin_invoker],[active],[object_id],[base_region],[object_role]) ");
                    sb.Append(" values(@group_name,@group_desc,0,@active,@object_id,@base_region,@object_role); SELECT CAST(scope_identity() AS int);");
                    string _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@group_name", SqlDbType.NVarChar).Value = _group.group_name;
                        command.Parameters.Add("@group_desc", SqlDbType.NVarChar).Value = _group.group_desc;
                        command.Parameters.Add("@active", SqlDbType.Bit).Value = _group.active;
                        command.Parameters.Add("@object_id", SqlDbType.NVarChar).Value = _group.id;
                        command.Parameters.Add("@base_region", SqlDbType.NVarChar).Value = _group.base_region;
                        command.Parameters.Add("@object_role", SqlDbType.NVarChar).Value = _group.object_role;

                        _group.group_id = SqlExtension.QueryScalar(command);
                        result.result = true;
                        result._obj = _group;
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage UpdateGroup(string dbConn, GroupModel _group) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("update [dbo].[tbGroup] set group_desc = @group_desc,[active] = @active,base_region = @base_region,object_role = @object_role where group_id = @group_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@group_desc", SqlDbType.NVarChar).Value = _group.group_desc;
                        command.Parameters.Add("@active", SqlDbType.Bit).Value = _group.active;
                        command.Parameters.Add("@base_region", SqlDbType.NVarChar).Value = _group.base_region;
                        command.Parameters.Add("@object_role", SqlDbType.NVarChar).Value = _group.object_role;
                        command.Parameters.Add("@group_id", SqlDbType.Int).Value = _group.group_id;
                        SqlExtension.ExcuteNonQuery(command);

                    }
                    result.result = true;
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage GetGroup(string dbConn, QueryModel _query) {
            ResultMessage result = new ResultMessage();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select group_id,group_name,group_desc,admin_invoker,active,object_id,base_region,object_role from [dbo].[tbGroup] where group_id = @group_id");
                string _sql = sb.ToString();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@group_id", SqlDbType.Int).Value = _query.group_id;

                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0) {
                            GroupModel _group = new GroupModel();
                            _group.group_id = (int)dt.Rows[0]["group_id"];
                            _group.group_name = (string)dt.Rows[0]["group_name"];
                            _group.group_desc = dt.Rows[0]["group_desc"] == DBNull.Value ? "" : (string)dt.Rows[0]["group_desc"];
                            _group.admin_invoker = dt.Rows[0]["admin_invoker"] == DBNull.Value ? false : (bool)dt.Rows[0]["admin_invoker"];
                            _group.active = dt.Rows[0]["active"] == DBNull.Value ? false : (bool)dt.Rows[0]["active"];
                            _group.id = dt.Rows[0]["object_id"] == DBNull.Value ? "" : (string)dt.Rows[0]["object_id"];
                            _group.base_region = dt.Rows[0]["base_region"] == DBNull.Value ? "" : (string)dt.Rows[0]["base_region"];
                            _group.object_role = dt.Rows[0]["object_role"] == DBNull.Value ? "" : (string)dt.Rows[0]["object_role"];

                            result._obj = _group;

                        }

                        result.result = true;
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage SearchGroup(string dbConn, QueryModel _query) {
            ResultMessage result = new ResultMessage();
            try {
                List<GroupModel> _listGroup = new List<GroupModel>();
                StringBuilder sb = new StringBuilder();
                sb.Append("select group_id,group_name,group_desc,admin_invoker,active,object_id,base_region,object_role from [dbo].[tbGroup] where group_name like '%" + _query.searchText + "%' ");
                sb.Append(" or group_desc like '%" + _query.searchText + "%'");
                string _sql = sb.ToString();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            GroupModel _group = new GroupModel();
                            _group.group_id = (int)dt.Rows[i]["group_id"];
                            _group.group_name = (string)dt.Rows[i]["group_name"];
                            _group.group_desc = dt.Rows[i]["group_desc"] == DBNull.Value ? "" : (string)dt.Rows[i]["group_desc"];
                            _group.admin_invoker = dt.Rows[i]["admin_invoker"] == DBNull.Value ? false : (bool)dt.Rows[i]["admin_invoker"];
                            _group.active = dt.Rows[i]["active"] == DBNull.Value ? false : (bool)dt.Rows[i]["active"];
                            _group.id = dt.Rows[i]["object_id"] == DBNull.Value ? "" : (string)dt.Rows[i]["object_id"];
                            _group.base_region = dt.Rows[i]["base_region"] == DBNull.Value ? "" : (string)dt.Rows[i]["base_region"];
                            _group.object_role = dt.Rows[i]["object_role"] == DBNull.Value ? "" : (string)dt.Rows[i]["object_role"];

                            _listGroup.Add(_group);
                        }

                        result._obj = _listGroup;
                        result.result = true;
                    }

                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage DeleteGroup(string dbConn, List<QueryModel> _listGroup) {
            ResultMessage result = new ResultMessage();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [dbo].[tbGroup] where group_id = @group_id");
                string _sql = sb.ToString();
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();

                    foreach (QueryModel _query in _listGroup)
                    {
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@group_id", SqlDbType.Int).Value = _query.group_id;
                            SqlExtension.ExcuteNonQuery(command);
                        }
                    }

                    result.result = true;
                    result.message = "Data has been deleted";
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }
    }
}
