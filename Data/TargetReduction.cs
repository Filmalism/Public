using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.Data
{
    public class TargetReduction
    {
        public ResultMessage UploadBatch(string dbConn, List<TargetReductionModel> ListDataCons) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();

                    int entry_target_id = 0;

                    foreach (TargetReductionModel _reduct in ListDataCons) {
                        sb = new StringBuilder();

                        sb.Append("select target_id from [dbo].[tbTarget] where plant_id = @plant_id and target_year = @target_year");
                        string _sql = sb.ToString();
                        bool isExist = false;
                        using (SqlCommand command = new SqlCommand(_sql, connection)) {
                            command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _reduct.plant_id;
                            command.Parameters.Add("@target_year", SqlDbType.Int).Value = _reduct.year;
                            DataTable dt = SqlExtension.QueryTable(command);
                            if (dt.Rows.Count > 0)
                            {
                                entry_target_id = (int)dt.Rows[0]["target_id"];
                                isExist = true;
                            }
                        }

                        if (!isExist)
                        {
                            sb = new StringBuilder();
                            sb.Append("insert into [dbo].[tbTarget]([plant_id],[target_year],[issue_qty],[issue_qty_unit],[elect_cons],[elect_cons_unit],[water_cons],[water_cons_unit],[comments],[user_id]) ");
                            sb.Append("values(@plant_id,@target_year,@issue_qty,@issue_qty_unit,@elect_cons,@elect_cons_unit,@water_cons,@water_cons_unit,@comments,@user_id)");
                            _sql = sb.ToString();
                            using (SqlCommand command = new SqlCommand(_sql, connection))
                            {
                                command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _reduct.plant_id;
                                command.Parameters.Add("@target_year", SqlDbType.Int).Value = _reduct.year;
                                command.Parameters.Add("@issue_qty", SqlDbType.Float).Value = _reduct.issue_qty;
                                command.Parameters.Add("@issue_qty_unit", SqlDbType.NVarChar).Value = _reduct.issue_qty_unit;
                                command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = _reduct.elect_cons;
                                command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = _reduct.elect_cons_unit;
                                command.Parameters.Add("@water_cons", SqlDbType.Float).Value = _reduct.water_cons;
                                command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = _reduct.water_cons_unit;
                                command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = _reduct.comments;
                                command.Parameters.Add("@user_id", SqlDbType.Int).Value = _reduct.user_id;

                                SqlExtension.ExcuteNonQuery(command);
                            }
                        }
                        else {
                            sb = new StringBuilder();
                            sb.Append("update [dbo].[tbTarget] set [issue_qty]=@issue_qty,[issue_qty_unit]=@issue_qty_unit,[elect_cons]=@elect_cons,[elect_cons_unit]=@elect_cons_unit");
                            sb.Append(",[water_cons]=@water_cons,[water_cons_unit]=@water_cons_unit,[comments]=@comments,[user_id]=@user_id,[user_date]=getdate() where [target_id] = @target_id");
                            _sql = sb.ToString();
                            using (SqlCommand command = new SqlCommand(_sql, connection))
                            {
                                command.Parameters.Add("@issue_qty", SqlDbType.Float).Value = _reduct.issue_qty;
                                command.Parameters.Add("@issue_qty_unit", SqlDbType.NVarChar).Value = _reduct.issue_qty_unit;
                                command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = _reduct.elect_cons;
                                command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = _reduct.elect_cons_unit;
                                command.Parameters.Add("@water_cons", SqlDbType.Float).Value = _reduct.water_cons;
                                command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = _reduct.water_cons_unit;
                                command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = _reduct.comments;
                                command.Parameters.Add("@user_id", SqlDbType.Int).Value = _reduct.user_id;
                                command.Parameters.Add("@target_id", SqlDbType.Int).Value = entry_target_id;

                                SqlExtension.ExcuteNonQuery(command);
                            }
                        }
                    }

                    connection.Close();
                    result.result = true;
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage NewTargetGoal(string dbConn, TargetReductionModel targetGoal) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    string plant_name = "";

                    sb.Append("select [name] from [dbo].[tbPlant] where [plant_id] = @plant_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@plant_id", SqlDbType.Int).Value = targetGoal.plant_id;
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0)
                        {
                            plant_name = dt.Rows[0]["name"].ToString();
                        }
                        else
                        {
                            result.result = false;
                            result.message = string.Format("Not found plan_id = {0} please chaeck pant master data.", targetGoal.plant_id.ToString());
                            connection.Close();
                            return result;
                        }
                    }

                    sb = new StringBuilder();
                    sb.Append("select 1 from [dbo].[tbTarget] where plant_id = @plant_id and target_year = @target_year");
                    _sql = sb.ToString();
                    bool isExist = false;
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@plant_id", SqlDbType.Int).Value = targetGoal.plant_id;
                        command.Parameters.Add("@target_year", SqlDbType.Int).Value = targetGoal.year;
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0)
                        {
                            isExist = true;
                        }
                    }

                    if (!isExist) {
                        sb = new StringBuilder();
                        sb.Append("insert into [dbo].[tbTarget]([plant_id],[target_year],[issue_qty],[issue_qty_unit],[elect_cons],[elect_cons_unit],[water_cons],[water_cons_unit],[comments],[user_id]) ");
                        sb.Append("values(@plant_id,@target_year,@issue_qty,@issue_qty_unit,@elect_cons,@elect_cons_unit,@water_cons,@water_cons_unit,@comments,@user_id);SELECT CAST(scope_identity() AS int)");
                        _sql = sb.ToString();
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@plant_id", SqlDbType.Int).Value = targetGoal.plant_id;
                            command.Parameters.Add("@target_year", SqlDbType.Int).Value = targetGoal.year;
                            command.Parameters.Add("@issue_qty", SqlDbType.Float).Value = targetGoal.issue_qty;
                            command.Parameters.Add("@issue_qty_unit", SqlDbType.NVarChar).Value = targetGoal.issue_qty_unit;
                            command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = targetGoal.elect_cons;
                            command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = targetGoal.elect_cons_unit;
                            command.Parameters.Add("@water_cons", SqlDbType.Float).Value = targetGoal.water_cons;
                            command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = targetGoal.water_cons_unit;
                            command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = targetGoal.comments;
                            command.Parameters.Add("@user_id", SqlDbType.Int).Value = targetGoal.user_id;

                            targetGoal.target_id = SqlExtension.QueryScalar(command);
                            result.result = true;
                            result._obj = targetGoal;

                        }
                    }
                    else
                    {
                        result.result = false;
                        result.message = string.Format("New data entry target reduction {0} for Year {1} is already exist.", plant_name, targetGoal.year.ToString());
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

        public ResultMessage GetTargetGoal(string dbConn, EntryKeyModel entryKey) {
            ResultMessage result = new ResultMessage();
            try {
                TargetReductionModel target = new TargetReductionModel();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select [target_id],a.[plant_id],b.[name] as plant_name,[target_year],[issue_qty],[issue_qty_unit],[elect_cons],[elect_cons_unit],[water_cons],[water_cons_unit],[comments],[user_id] ");
                    sb.Append(" from [dbo].[tbTarget] a left join [dbo].[tbPlant] b on a.plant_id = b.plant_id where a.target_id = @target_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) 
                    {
                        command.Parameters.Add("@target_id", SqlDbType.Int).Value = entryKey.entry_id;
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0)
                        {
                            target.target_id = (int)dt.Rows[0]["target_id"];
                            target.plant_id = (int)dt.Rows[0]["plant_id"];
                            target.plant_name = (string)dt.Rows[0]["plant_name"];
                            target.year = (int)dt.Rows[0]["target_year"];
                            target.issue_qty = (double)dt.Rows[0]["issue_qty"];
                            target.issue_qty_unit = (string)dt.Rows[0]["issue_qty_unit"];
                            target.elect_cons = (double)dt.Rows[0]["elect_cons"];
                            target.elect_cons_unit = (string)dt.Rows[0]["elect_cons_unit"];
                            target.water_cons = (double)dt.Rows[0]["water_cons"];
                            target.water_cons_unit = (string)dt.Rows[0]["water_cons_unit"];
                            target.comments = (string)dt.Rows[0]["comments"];
                            target.user_id = (int)dt.Rows[0]["user_id"];
                        }
                    }

                    connection.Close();

                    result.result = true;
                    result._obj = target;
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage SearchData(string dbConn, SearchDataModel search) {
            ResultMessage result = new ResultMessage();
            try {
                List<TargetReductionModel> listData = new List<TargetReductionModel>();
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("select [target_id],a.[plant_id],b.[name] as plant_name,[target_year],[issue_qty],[issue_qty_unit],[elect_cons],[elect_cons_unit],[water_cons],[water_cons_unit],[comments],[user_id] ");
                    sb.Append(" from [dbo].[tbTarget] a left join [dbo].[tbPlant] b on a.plant_id = b.plant_id where 1=1 ");

                    if (search.plant_id > 0)
                    {
                        sb.Append(" and a.plant_id = ").Append(search.plant_id.ToString());
                    }

                    if (search.entry_year > 0)
                    {
                        sb.Append(" and a.target_year = ").Append(search.entry_year.ToString());
                    }

                    sb.Append(" order by b.[name],a.target_year");

                    string _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            TargetReductionModel target = new TargetReductionModel();
                            target.target_id = (int)dt.Rows[i]["target_id"];
                            target.plant_id = (int)dt.Rows[i]["plant_id"];
                            target.plant_name = (string)dt.Rows[i]["plant_name"];
                            target.year = (int)dt.Rows[i]["target_year"];
                            target.issue_qty = (double)dt.Rows[i]["issue_qty"];
                            target.issue_qty_unit = (string)dt.Rows[i]["issue_qty_unit"];
                            target.elect_cons = (double)dt.Rows[i]["elect_cons"];
                            target.elect_cons_unit = (string)dt.Rows[i]["elect_cons_unit"];
                            target.water_cons = (double)dt.Rows[i]["water_cons"];
                            target.water_cons_unit = (string)dt.Rows[i]["water_cons_unit"];
                            target.comments = (string)dt.Rows[i]["comments"];
                            target.user_id = (int)dt.Rows[i]["user_id"];
                            listData.Add(target);
                        }
                    }

                    result.result = true;
                    result._obj = listData;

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

        public ResultMessage DeleteData(string dbConn, List<EntryKeyModel> listTargetId)
        {
            ResultMessage result = new ResultMessage();
            try
            {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("delete from [dbo].[tbTarget] where target_id = @target_id");

                    for (int i = 0; i < listTargetId.Count; i++)
                    {
                        string _sql = sb.ToString();
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@target_id", SqlDbType.Int).Value = listTargetId[i].entry_id;
                            SqlExtension.ExcuteNonQuery(command);
                        }
                    }

                    connection.Close();
                }

                result.result = true;
                result.message = "Deleted data " + listTargetId.Count.ToString() + " records";
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage UpdateData(string dbConn, TargetReductionModel dataTarget)
        {
            ResultMessage result = new ResultMessage();
            try
            {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();


                    sb.Append("update [dbo].[tbTarget] set [issue_qty]=@issue_qty,[issue_qty_unit]=@issue_qty_unit,[elect_cons]=@elect_cons,[elect_cons_unit]=@elect_cons_unit");
                    sb.Append(",[water_cons]=@water_cons,[water_cons_unit]=@water_cons_unit,[comments]=@comments,[user_id]=@user_id,[user_date]=getdate() where [target_id] = @target_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@issue_qty", SqlDbType.Float).Value = dataTarget.issue_qty;
                        command.Parameters.Add("@issue_qty_unit", SqlDbType.NVarChar).Value = dataTarget.issue_qty_unit;
                        command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = dataTarget.elect_cons;
                        command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = dataTarget.elect_cons_unit;
                        command.Parameters.Add("@water_cons", SqlDbType.Float).Value = dataTarget.water_cons;
                        command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = dataTarget.water_cons_unit;
                        command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = dataTarget.comments;
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = dataTarget.user_id;
                        command.Parameters.Add("@target_id", SqlDbType.Int).Value = dataTarget.target_id;

                        SqlExtension.ExcuteNonQuery(command);
                    }

                    connection.Close();
                    result.result = true;
                    result.message = "Data was updated";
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
