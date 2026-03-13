using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.Data
{
    public class DataItem
    {
        public ResultMessage GetDataItem(string dbConn) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select data_group_id,name,description from [dbo].[tbDataGroup] where active = 1 order by name");
                    string _sql = sb.ToString();

                    List<DataItemGroupModel> listDataGroup = new List<DataItemGroupModel>();

                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        DataTable dt = SqlExtension.QueryTable(command);
                        
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataItemGroupModel dtg = new DataItemGroupModel();
                            dtg.data_group_id = (int)dt.Rows[i]["data_group_id"];
                            dtg.name = (string)dt.Rows[i]["name"];
                            dtg.description = (string)dt.Rows[i]["description"];
                            listDataGroup.Add(dtg);
                        }
                        
                    }

                    // Retrieve data item from group
                    for (int i = 0; i < listDataGroup.Count; i++)
                    {
                        sb.Clear();
                        sb.Append("select data_item_id,name,value from [dbo].[tbDataItem] where data_group_id = @data_group_id and active = 1 order by name");
                        _sql = sb.ToString();

                        List<DataItemModel> listData = new List<DataItemModel>();
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@data_group_id", SqlDbType.Int).Value = listDataGroup[i].data_group_id;
                            DataTable dt = SqlExtension.QueryTable(command);

                            for (int k = 0; k < dt.Rows.Count; k++) {
                                DataItemModel itm = new DataItemModel();
                                itm.data_item_id = (int)dt.Rows[k]["data_item_id"];
                                itm.name = (string)dt.Rows[k]["name"];
                                itm.value = (string)dt.Rows[k]["value"];
                                listData.Add(itm);
                            }
                        }

                        listDataGroup[i].items = listData;
                    }

                    result.result = true;
                    result._obj = listDataGroup;
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage GetYearList(string dbConn) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select entry_year from [dbo].[tbDataConsumption] group by entry_year order by entry_year");
                    string _sql = sb.ToString();

                    Dictionary<string, List<int>> listYear = new Dictionary<string, List<int>>();
                    List<int> yearList = new List<int>();

                    using (SqlCommand command = new SqlCommand(_sql, connection)){
                        DataTable dt = SqlExtension.QueryTable(command);

                        for (int i = 0; i < dt.Rows.Count; i++) { 
                            int yr = (int)dt.Rows[i]["entry_year"];
                            yearList.Add(yr);
                        }

                        listYear.Add("years", yearList);
                        result.result = true;
                        result._obj = listYear;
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

        public ResultMessage GetDataItemByName(string dbConn,string name)
        {
            ResultMessage result = new ResultMessage();
            try
            {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select data_group_id,name,description from [dbo].[tbDataGroup] where name = @name and active = 1 order by name");
                    string _sql = sb.ToString();

                    List<DataItemGroupModel> listDataGroup = new List<DataItemGroupModel>();

                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@name", SqlDbType.NVarChar).Value = name;
                        DataTable dt = SqlExtension.QueryTable(command);

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataItemGroupModel dtg = new DataItemGroupModel();
                            dtg.data_group_id = (int)dt.Rows[i]["data_group_id"];
                            dtg.name = (string)dt.Rows[i]["name"];
                            dtg.description = (string)dt.Rows[i]["description"];
                            listDataGroup.Add(dtg);
                        }

                    }

                    // Retrieve data item from group
                    for (int i = 0; i < listDataGroup.Count; i++)
                    {
                        sb.Clear();
                        sb.Append("select data_item_id,name,value from [dbo].[tbDataItem] where data_group_id = @data_group_id and active = 1 order by name");
                        _sql = sb.ToString();

                        List<DataItemModel> listData = new List<DataItemModel>();
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@data_group_id", SqlDbType.Int).Value = listDataGroup[i].data_group_id;
                            DataTable dt = SqlExtension.QueryTable(command);

                            for (int k = 0; k < dt.Rows.Count; k++)
                            {
                                DataItemModel itm = new DataItemModel();
                                itm.data_item_id = (int)dt.Rows[k]["data_item_id"];
                                itm.name = (string)dt.Rows[k]["name"];
                                itm.value = (string)dt.Rows[k]["value"];
                                listData.Add(itm);
                            }
                        }

                        listDataGroup[i].items = listData;
                    }

                    result.result = true;
                    result._obj = listDataGroup;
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
