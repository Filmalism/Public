using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.Data
{
    public class Consumption
    {

        public ResultMessage UploadBatch(string dbConn, List<ConsumptionModel> ListDataCons) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();

                    int entry_update_id = 0;

                    foreach (ConsumptionModel dataCons in ListDataCons) {
                        sb = new StringBuilder();
                        sb.Append("select entry_id from [dbo].[tbDataConsumption] where [plant_id] = @plant_id and [entry_year] = @entry_year and [entry_month] = @entry_month");
                        string _sql = sb.ToString();
                        bool isExist = false;
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@plant_id", SqlDbType.Int).Value = dataCons.plant_id;
                            command.Parameters.Add("@entry_year", SqlDbType.Int).Value = dataCons.entry_year;
                            command.Parameters.Add("@entry_month", SqlDbType.Int).Value = dataCons.entry_month;
                            DataTable dt = SqlExtension.QueryTable(command);
                            if (dt.Rows.Count > 0)
                            {
                                entry_update_id = (int)dt.Rows[0]["entry_id"];
                                isExist = true;
                            }
                        }

                        if (!isExist)
                        {
                            sb = new StringBuilder();
                            sb.Append("insert into [dbo].[tbDataConsumption]([plant_id],[entry_date],[entry_month],[entry_year],[region],[salable],[unit_salable],[elect_cons],[elect_cons_unit],");
                            sb.Append("[water_cons],[water_cons_unit],[gas_cons],[gas_cons_unit],[elect_cost],[water_cost],[gas_cost],[exchange_rate],[co2_kwh],[co2_water],[co2_gas],[water_reduct_goal],[energy_reduct_goal],");
                            sb.Append("[comments],[user_name],[user_id]) ");
                            sb.Append("values(@plant_id,CONVERT(datetime, '" + dataCons.entry_year.ToString() + "-" + dataCons.entry_month.ToString() + "-1'),@entry_month,@entry_year,@region,@salable,@unit_salable,@elect_cons,@elect_cons_unit,");
                            sb.Append("@water_cons,@water_cons_unit,@gas_cons,@gas_cons_unit,@elect_cost,@water_cost,@gas_cost,@exchange_rate,@co2_kwh,@co2_water,@co2_gas,@water_reduct_goal,@energy_reduct_goal,");
                            sb.Append("@comments,@user_name,@user_id);");

                            _sql = sb.ToString();

                            using (SqlCommand command = new SqlCommand(_sql, connection))
                            {
                                command.Parameters.Add("@plant_id", SqlDbType.Int).Value = dataCons.plant_id;
                                command.Parameters.Add("@entry_month", SqlDbType.Int).Value = dataCons.entry_month;
                                command.Parameters.Add("@entry_year", SqlDbType.Int).Value = dataCons.entry_year;
                                command.Parameters.Add("@region", SqlDbType.NVarChar).Value = dataCons.region;
                                command.Parameters.Add("@salable", SqlDbType.Float).Value = dataCons.salable;
                                command.Parameters.Add("@unit_salable", SqlDbType.NVarChar).Value = dataCons.unit_salable;
                                command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = dataCons.elect_cons;
                                command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = dataCons.elect_cons_unit;
                                command.Parameters.Add("@water_cons", SqlDbType.Float).Value = dataCons.water_cons;
                                command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = dataCons.water_cons_unit;
                                command.Parameters.Add("@gas_cons", SqlDbType.Float).Value = dataCons.gas_cons;
                                command.Parameters.Add("@gas_cons_unit", SqlDbType.NVarChar).Value = dataCons.gas_cons_unit;
                                command.Parameters.Add("@elect_cost", SqlDbType.Float).Value = dataCons.elect_cost;
                                command.Parameters.Add("@water_cost", SqlDbType.Float).Value = dataCons.water_cost;
                                command.Parameters.Add("@gas_cost", SqlDbType.Float).Value = dataCons.gas_cost;
                                command.Parameters.Add("@exchange_rate", SqlDbType.Float).Value = dataCons.exchange_rate;
                                command.Parameters.Add("@co2_kwh", SqlDbType.Float).Value = dataCons.co2_kwh;
                                command.Parameters.Add("@co2_water", SqlDbType.Float).Value = dataCons.co2_water;
                                command.Parameters.Add("@co2_gas", SqlDbType.Float).Value = dataCons.co2_gas;
                                command.Parameters.Add("@water_reduct_goal", SqlDbType.Float).Value = dataCons.water_reduct_goal;
                                command.Parameters.Add("@energy_reduct_goal", SqlDbType.Float).Value = dataCons.energy_reduct_goal;
                                command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = dataCons.comments;
                                command.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = dataCons.username;
                                command.Parameters.Add("@user_id", SqlDbType.Int).Value = dataCons.user_id;

                                SqlExtension.ExcuteNonQuery(command);

                            }
                        }
                        else {
                            sb = new StringBuilder();
                            sb.Append("update [dbo].[tbDataConsumption] set salable = @salable,unit_salable = @unit_salable,elect_cons = @elect_cons,elect_cons_unit = @elect_cons_unit");
                            sb.Append(",water_cons = @water_cons,water_cons_unit = @water_cons_unit,gas_cons = @gas_cons,gas_cons_unit = @gas_cons_unit,elect_cost = @elect_cost");
                            sb.Append(",water_cost = @water_cost,gas_cost = @gas_cost,exchange_rate = @exchange_rate,co2_kwh = @co2_kwh,co2_water = @co2_water,co2_gas = @co2_gas");
                            sb.Append(",water_reduct_goal = @water_reduct_goal,energy_reduct_goal = @energy_reduct_goal,comments = @comments,user_name = @user_name,user_date = getdate(),user_id = @user_id ");
                            sb.Append(" where entry_id = @entry_id");
                            _sql = sb.ToString();
                            using (SqlCommand command = new SqlCommand(_sql, connection))
                            {
                                command.Parameters.Add("@salable", SqlDbType.Float).Value = dataCons.salable;
                                command.Parameters.Add("@unit_salable", SqlDbType.NVarChar).Value = dataCons.unit_salable;
                                command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = dataCons.elect_cons;
                                command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = dataCons.elect_cons_unit;
                                command.Parameters.Add("@water_cons", SqlDbType.Float).Value = dataCons.water_cons;
                                command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = dataCons.water_cons_unit;
                                command.Parameters.Add("@gas_cons", SqlDbType.Float).Value = dataCons.gas_cons;
                                command.Parameters.Add("@gas_cons_unit", SqlDbType.NVarChar).Value = dataCons.gas_cons_unit;
                                command.Parameters.Add("@elect_cost", SqlDbType.Float).Value = dataCons.elect_cost;
                                command.Parameters.Add("@water_cost", SqlDbType.Float).Value = dataCons.water_cost;
                                command.Parameters.Add("@gas_cost", SqlDbType.Float).Value = dataCons.gas_cost;
                                command.Parameters.Add("@exchange_rate", SqlDbType.Float).Value = dataCons.exchange_rate;
                                command.Parameters.Add("@co2_kwh", SqlDbType.Float).Value = dataCons.co2_kwh;
                                command.Parameters.Add("@co2_water", SqlDbType.Float).Value = dataCons.co2_water;
                                command.Parameters.Add("@co2_gas", SqlDbType.Float).Value = dataCons.co2_gas;
                                command.Parameters.Add("@water_reduct_goal", SqlDbType.Float).Value = dataCons.water_reduct_goal;
                                command.Parameters.Add("@energy_reduct_goal", SqlDbType.Float).Value = dataCons.energy_reduct_goal;
                                command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = dataCons.comments;
                                command.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = dataCons.username;
                                command.Parameters.Add("@entry_id", SqlDbType.Int).Value = entry_update_id;
                                command.Parameters.Add("@user_id", SqlDbType.Int).Value = dataCons.user_id;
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


        public ResultMessage NewDataEntry(string dbConn, ConsumptionModel dataCons) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    string plant_name = "";
                    
                    sb.Append("select [name] from [dbo].[tbPlant] where [plant_id] = @plant_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@plant_id", SqlDbType.Int).Value = dataCons.plant_id;
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0)
                        {
                            plant_name = dt.Rows[0]["name"].ToString();
                        }
                        else {
                            result.result = false;
                            result.message = string.Format("Not found plan_id = {0} please chaeck pant master data.", dataCons.plant_id.ToString());
                            connection.Close();
                            return result;
                        }
                    }



                    sb = new StringBuilder();
                    sb.Append("select 1 from [dbo].[tbDataConsumption] where [plant_id] = @plant_id and [entry_year] = @entry_year and [entry_month] = @entry_month");
                    _sql = sb.ToString();
                    bool isExist = false;
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@plant_id", SqlDbType.Int).Value = dataCons.plant_id;
                        command.Parameters.Add("@entry_year", SqlDbType.Int).Value = dataCons.entry_year;
                        command.Parameters.Add("@entry_month", SqlDbType.Int).Value = dataCons.entry_month;
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0)
                        {
                            isExist = true;
                        }
                    }


                    if (!isExist)
                    {
                        sb = new StringBuilder();
                        sb.Append("insert into [dbo].[tbDataConsumption]([plant_id],[entry_date],[entry_month],[entry_year],[region],[salable],[unit_salable],[elect_cons],[elect_cons_unit],");
                        sb.Append("[water_cons],[water_cons_unit],[gas_cons],[gas_cons_unit],[elect_cost],[water_cost],[gas_cost],[exchange_rate],[co2_kwh],[co2_water],[co2_gas],[water_reduct_goal],[energy_reduct_goal],");
                        sb.Append("[comments],[user_name],[user_id]) ");
                        sb.Append("values(@plant_id,CONVERT(datetime, '" + dataCons.entry_year.ToString() + "-" + dataCons.entry_month.ToString() + "-1'),@entry_month,@entry_year,@region,@salable,@unit_salable,@elect_cons,@elect_cons_unit,");
                        sb.Append("@water_cons,@water_cons_unit,@gas_cons,@gas_cons_unit,@elect_cost,@water_cost,@gas_cost,@exchange_rate,@co2_kwh,@co2_water,@co2_gas,@water_reduct_goal,@energy_reduct_goal,");
                        sb.Append("@comments,@user_name,@user_id); SELECT CAST(scope_identity() AS int)");

                        _sql = sb.ToString();

                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@plant_id", SqlDbType.Int).Value = dataCons.plant_id;
                            command.Parameters.Add("@entry_month", SqlDbType.Int).Value = dataCons.entry_month;
                            command.Parameters.Add("@entry_year", SqlDbType.Int).Value = dataCons.entry_year;
                            command.Parameters.Add("@region", SqlDbType.NVarChar).Value = dataCons.region;
                            command.Parameters.Add("@salable", SqlDbType.Float).Value = dataCons.salable;
                            command.Parameters.Add("@unit_salable", SqlDbType.NVarChar).Value = dataCons.unit_salable;
                            command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = dataCons.elect_cons;
                            command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = dataCons.elect_cons_unit;
                            command.Parameters.Add("@water_cons", SqlDbType.Float).Value = dataCons.water_cons;
                            command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = dataCons.water_cons_unit;
                            command.Parameters.Add("@gas_cons", SqlDbType.Float).Value = dataCons.gas_cons;
                            command.Parameters.Add("@gas_cons_unit", SqlDbType.NVarChar).Value = dataCons.gas_cons_unit;
                            command.Parameters.Add("@elect_cost", SqlDbType.Float).Value = dataCons.elect_cost;
                            command.Parameters.Add("@water_cost", SqlDbType.Float).Value = dataCons.water_cost;
                            command.Parameters.Add("@gas_cost", SqlDbType.Float).Value = dataCons.gas_cost;
                            command.Parameters.Add("@exchange_rate", SqlDbType.Float).Value = dataCons.exchange_rate;
                            command.Parameters.Add("@co2_kwh", SqlDbType.Float).Value = dataCons.co2_kwh;
                            command.Parameters.Add("@co2_water", SqlDbType.Float).Value = dataCons.co2_water;
                            command.Parameters.Add("@co2_gas", SqlDbType.Float).Value = dataCons.co2_gas;
                            command.Parameters.Add("@water_reduct_goal", SqlDbType.Float).Value = dataCons.water_reduct_goal;
                            command.Parameters.Add("@energy_reduct_goal", SqlDbType.Float).Value = dataCons.energy_reduct_goal;
                            command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = dataCons.comments;
                            command.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = dataCons.username;
                            command.Parameters.Add("@user_id", SqlDbType.Int).Value = dataCons.user_id;

                            dataCons.entry_id = SqlExtension.QueryScalar(command);
                            result.result = true;
                            result._obj = dataCons;

                        }
                    }
                    else {
                        result.result = false;
                        result.message = string.Format("New data entry plant {0} for Month {1},Year {2} is already exist.",plant_name,dataCons.entry_month.ToString(), dataCons.entry_year.ToString()); 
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


        public ResultMessage GetDataEntry(string dbConn, EntryKeyModel entryKey) {
            ResultMessage result = new ResultMessage();
            try {
                ConsumptionModel data = new ConsumptionModel();
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select tb1.entry_id,tb1.plant_id,tb1.entry_month,tb1.entry_year,tb1.region,tb1.salable,tb1.unit_salable,tb1.elect_cons,tb1.elect_cons_unit,tb1.water_cons,tb1.water_cons_unit,tb1.gas_cons,tb1.gas_cons_unit");
                    sb.Append(",tb1.elect_cost,tb1.water_cost,tb1.gas_cost,tb1.exchange_rate,tb1.co2_kwh,tb1.co2_water,tb1.co2_gas,tb1.water_reduct_goal,tb1.energy_reduct_goal,tb1.comments,tb2.name ");
                    sb.Append(" from [dbo].[tbDataConsumption] tb1 left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id where tb1.entry_id = @entry_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@entry_id", SqlDbType.Int).Value = entryKey.entry_id;
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0) {
                            data.entry_id = (int)dt.Rows[0]["entry_id"];
                            data.plant_id = (int)dt.Rows[0]["plant_id"];
                            data.entry_month = (int)dt.Rows[0]["entry_month"];
                            data.entry_year = (int)dt.Rows[0]["entry_year"];
                            data.region = (string)dt.Rows[0]["region"];
                            data.salable = (double)dt.Rows[0]["salable"];
                            data.unit_salable = (string)dt.Rows[0]["unit_salable"];
                            data.elect_cons = (double)dt.Rows[0]["elect_cons"];
                            data.elect_cons_unit = (string)dt.Rows[0]["elect_cons_unit"];
                            data.water_cons = (double)dt.Rows[0]["water_cons"];
                            data.water_cons_unit = (string)dt.Rows[0]["water_cons_unit"];
                            data.gas_cons = (double)dt.Rows[0]["gas_cons"];
                            data.gas_cons_unit = (string)dt.Rows[0]["gas_cons_unit"];
                            data.elect_cost = (double)dt.Rows[0]["elect_cost"];
                            data.water_cost = (double)dt.Rows[0]["water_cost"];
                            data.gas_cost = (double)dt.Rows[0]["gas_cost"];
                            data.exchange_rate = (double)dt.Rows[0]["exchange_rate"];
                            data.co2_kwh = (double)dt.Rows[0]["co2_kwh"];
                            data.co2_water = (double)dt.Rows[0]["co2_water"];
                            data.co2_gas = (double)dt.Rows[0]["co2_gas"];
                            data.water_reduct_goal = (double)dt.Rows[0]["water_reduct_goal"];
                            data.energy_reduct_goal = (double)dt.Rows[0]["energy_reduct_goal"];
                            data.comments = (string)dt.Rows[0]["comments"];
                            data.plant_name = (string)dt.Rows[0]["name"];
                        }
                    }

                    connection.Close();

                    result.result = true;
                    result._obj = data;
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
                List<ConsumptionModel> listData = new List<ConsumptionModel>();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select tb1.entry_id,tb1.plant_id,tb1.entry_month,tb1.entry_year,tb1.region,tb1.salable,tb1.unit_salable,tb1.elect_cons,tb1.elect_cons_unit,tb1.water_cons,tb1.water_cons_unit,tb1.gas_cons,tb1.gas_cons_unit");
                    sb.Append(",tb1.elect_cost,tb1.water_cost,tb1.gas_cost,tb1.exchange_rate,tb1.co2_kwh,tb1.co2_water,tb1.co2_gas,tb1.water_reduct_goal,tb1.energy_reduct_goal,tb1.comments,tb2.name ");
                    sb.Append(" from [dbo].[tbDataConsumption] tb1 left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id where 1=1 ");

                    if (search.plant_id > 0) {
                        sb.Append(" and tb1.plant_id = ").Append(search.plant_id.ToString());
                    }

                    if (search.entry_year > 0) {
                        sb.Append(" and tb1.entry_year = ").Append(search.entry_year.ToString());
                    }

                    if (search.entry_month > 0) {
                        sb.Append(" and tb1.entry_month = ").Append(search.entry_month.ToString());
                    }

                    sb.Append(" order by tb2.name,tb1.entry_year,tb1.entry_month");

                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++) {
                            ConsumptionModel data = new ConsumptionModel();
                            data.entry_id = (int)dt.Rows[i]["entry_id"];
                            data.plant_id = (int)dt.Rows[i]["plant_id"];
                            data.entry_month = (int)dt.Rows[i]["entry_month"];
                            data.entry_year = (int)dt.Rows[i]["entry_year"];
                            data.region = (string)dt.Rows[i]["region"];
                            data.salable = (double)dt.Rows[i]["salable"];
                            data.unit_salable = (string)dt.Rows[i]["unit_salable"];
                            data.elect_cons = (double)dt.Rows[i]["elect_cons"];
                            data.elect_cons_unit = (string)dt.Rows[i]["elect_cons_unit"];
                            data.water_cons = (double)dt.Rows[i]["water_cons"];
                            data.water_cons_unit = (string)dt.Rows[i]["water_cons_unit"];
                            data.gas_cons = (double)dt.Rows[i]["gas_cons"];
                            data.gas_cons_unit = (string)dt.Rows[i]["gas_cons_unit"];
                            data.elect_cost = (double)dt.Rows[i]["elect_cost"];
                            data.water_cost = (double)dt.Rows[i]["water_cost"];
                            data.gas_cost = (double)dt.Rows[i]["gas_cost"];
                            data.exchange_rate = (double)dt.Rows[i]["exchange_rate"];
                            data.co2_kwh = (double)dt.Rows[i]["co2_kwh"];
                            data.co2_water = (double)dt.Rows[i]["co2_water"];
                            data.co2_gas = (double)dt.Rows[i]["co2_gas"];
                            data.water_reduct_goal = (double)dt.Rows[i]["water_reduct_goal"];
                            data.energy_reduct_goal = (double)dt.Rows[i]["energy_reduct_goal"];
                            data.comments = (string)dt.Rows[i]["comments"];
                            data.plant_name = (string)dt.Rows[i]["name"];
                            listData.Add(data);
                        }
                    }

                    connection.Close();

                    result.result = true;
                    result._obj = listData;
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage DeleteData(string dbConn, List<EntryKeyModel> listEntryId) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("delete from [dbo].[tbDataConsumption] where entry_id = @entry_id");

                    for (int i=0;i<listEntryId.Count;i++) {
                        string _sql = sb.ToString();
                        using (SqlCommand command = new SqlCommand(_sql, connection)) {
                            command.Parameters.Add("@entry_id", SqlDbType.Int).Value = listEntryId[i].entry_id;
                            SqlExtension.ExcuteNonQuery(command);
                        }
                    }

                    connection.Close();
                }

                result.result = true;
                result.message = "Deleted data " + listEntryId.Count.ToString() + " records";
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage UpdateData(string dbConn, ConsumptionModel dataCons) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("update [dbo].[tbDataConsumption] set salable = @salable,unit_salable = @unit_salable,elect_cons = @elect_cons,elect_cons_unit = @elect_cons_unit");
                    sb.Append(",water_cons = @water_cons,water_cons_unit = @water_cons_unit,gas_cons = @gas_cons,gas_cons_unit = @gas_cons_unit,elect_cost = @elect_cost");
                    sb.Append(",water_cost = @water_cost,gas_cost = @gas_cost,exchange_rate = @exchange_rate,co2_kwh = @co2_kwh,co2_water = @co2_water,co2_gas = @co2_gas");
                    sb.Append(",water_reduct_goal = @water_reduct_goal,energy_reduct_goal = @energy_reduct_goal,comments = @comments,user_name = @user_name,user_date = getdate(),user_id = @user_id ");
                    sb.Append(" where entry_id = @entry_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@salable", SqlDbType.Float).Value = dataCons.salable;
                        command.Parameters.Add("@unit_salable", SqlDbType.NVarChar).Value = dataCons.unit_salable;
                        command.Parameters.Add("@elect_cons", SqlDbType.Float).Value = dataCons.elect_cons;
                        command.Parameters.Add("@elect_cons_unit", SqlDbType.NVarChar).Value = dataCons.elect_cons_unit;
                        command.Parameters.Add("@water_cons", SqlDbType.Float).Value = dataCons.water_cons;
                        command.Parameters.Add("@water_cons_unit", SqlDbType.NVarChar).Value = dataCons.water_cons_unit;
                        command.Parameters.Add("@gas_cons", SqlDbType.Float).Value = dataCons.gas_cons;
                        command.Parameters.Add("@gas_cons_unit", SqlDbType.NVarChar).Value = dataCons.gas_cons_unit;
                        command.Parameters.Add("@elect_cost", SqlDbType.Float).Value = dataCons.elect_cost;
                        command.Parameters.Add("@water_cost", SqlDbType.Float).Value = dataCons.water_cost;
                        command.Parameters.Add("@gas_cost", SqlDbType.Float).Value = dataCons.gas_cost;
                        command.Parameters.Add("@exchange_rate", SqlDbType.Float).Value = dataCons.exchange_rate;
                        command.Parameters.Add("@co2_kwh", SqlDbType.Float).Value = dataCons.co2_kwh;
                        command.Parameters.Add("@co2_water", SqlDbType.Float).Value = dataCons.co2_water;
                        command.Parameters.Add("@co2_gas", SqlDbType.Float).Value = dataCons.co2_gas;
                        command.Parameters.Add("@water_reduct_goal", SqlDbType.Float).Value = dataCons.water_reduct_goal;
                        command.Parameters.Add("@energy_reduct_goal", SqlDbType.Float).Value = dataCons.energy_reduct_goal;
                        command.Parameters.Add("@comments", SqlDbType.NVarChar).Value = dataCons.comments;
                        command.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = dataCons.username;
                        command.Parameters.Add("@entry_id", SqlDbType.Int).Value = dataCons.entry_id;
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = dataCons.user_id;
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
