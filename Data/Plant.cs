using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DataLayer.Data
{
    public class Plant
    {

        public ResultMessage GetPlantById(string dbConn, SearchDataModel search) {
            ResultMessage result = new ResultMessage();
            try
            {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select plant_id,name,region,co2_kwh,co2_water,co2_gas,water_reduct_goal,energy_reduct_goal,active from [dbo].[tbPlant] where plant_id = @plant_id");

                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@plant_id", SqlDbType.Int).Value = search.plant_id;
                        DataTable dt = SqlExtension.QueryTable(command);
                        List<PlantModel> listPlant = new List<PlantModel>();
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            PlantModel plant = new PlantModel();
                            plant.plant_id = (int)dt.Rows[i]["plant_id"];
                            plant.name = (string)dt.Rows[i]["name"];
                            plant.region = (string)dt.Rows[i]["region"];
                            plant.co2_kwh = (double)dt.Rows[i]["co2_kwh"];
                            plant.co2_water = (double)dt.Rows[i]["co2_water"];
                            plant.co2_gas = (double)dt.Rows[i]["co2_gas"];
                            plant.water_reduct_goal = (double)dt.Rows[i]["water_reduct_goal"];
                            plant.energy_reduct_goal = (double)dt.Rows[i]["energy_reduct_goal"];
                            plant.active = (bool)dt.Rows[i]["active"];
                            listPlant.Add(plant);
                        }
                        result.result = true;
                        result._obj = listPlant;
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

        //public ResultMessage GetPlantByRegion(string dbConn, List<string> regionList) {
        //    ResultMessage result = new ResultMessage();
        //    try {
        //        using (SqlConnection connection = new SqlConnection(dbConn)) {
        //            connection.Open();
        //            StringBuilder sb = new StringBuilder();
        //            sb.Append("select plant_id,name,region,co2_kwh,co2_water,co2_gas,water_reduct_goal,energy_reduct_goal,active from [dbo].[tbPlant] where active = 1 ");

        //            if ((regionList != null) && (regionList.Count > 0)) {
        //                string _where = " and region in (";
        //                for (int i = 0; i < regionList.Count; i++) {
        //                    _where = _where + "'" + regionList[i] + "',";
        //                }

        //                _where = _where.Substring(0, _where.Length - 1);
        //                _where = _where + ")";
        //                sb.Append(_where);
        //            }
        //            sb.Append(" order by name ");

        //            string _sql = sb.ToString();

        //            using (SqlCommand command = new SqlCommand(_sql, connection))
        //            {
        //                DataTable dt = SqlExtension.QueryTable(command);
        //                List<PlantModel> listPlant = new List<PlantModel>();
        //                for (int i = 0; i < dt.Rows.Count; i++)
        //                {
        //                    PlantModel plant = new PlantModel();
        //                    plant.plant_id = (int)dt.Rows[i]["plant_id"];
        //                    plant.name = (string)dt.Rows[i]["name"];
        //                    plant.region = (string)dt.Rows[i]["region"];
        //                    plant.co2_kwh = (double)dt.Rows[i]["co2_kwh"];
        //                    plant.co2_water = (double)dt.Rows[i]["co2_water"];
        //                    plant.co2_gas = (double)dt.Rows[i]["co2_gas"];
        //                    plant.water_reduct_goal = (double)dt.Rows[i]["water_reduct_goal"];
        //                    plant.energy_reduct_goal = (double)dt.Rows[i]["energy_reduct_goal"];
        //                    plant.active = (bool)dt.Rows[i]["active"];
        //                    listPlant.Add(plant);
        //                }
        //                result.result = true;
        //                result._obj = listPlant;
        //            }

        //            connection.Close();
        //        }
                    
        //    }
        //    catch (Exception ex)
        //    {
        //        result.result = false;
        //        result.message = ex.Message;
        //    }
        //    return result;
        //}

        public ResultMessage GetPlant(string dbConn) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select plant_id,name,region,co2_kwh,co2_water,co2_gas,water_reduct_goal,energy_reduct_goal,active from [dbo].[tbPlant] where active = 1 order by name");
                    string _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        DataTable dt = SqlExtension.QueryTable(command);
                        List<PlantModel> listPlant = new List<PlantModel>();
                        for (int i = 0; i < dt.Rows.Count; i++) {
                            PlantModel plant = new PlantModel();
                            plant.plant_id = (int)dt.Rows[i]["plant_id"];
                            plant.name = (string)dt.Rows[i]["name"];
                            plant.region = (string)dt.Rows[i]["region"];
                            plant.co2_kwh = (double)dt.Rows[i]["co2_kwh"];
                            plant.co2_water = (double)dt.Rows[i]["co2_water"];
                            plant.co2_gas = (double)dt.Rows[i]["co2_gas"];
                            plant.water_reduct_goal = (double)dt.Rows[i]["water_reduct_goal"];
                            plant.energy_reduct_goal = (double)dt.Rows[i]["energy_reduct_goal"];
                            plant.active = (bool)dt.Rows[i]["active"];
                            listPlant.Add(plant);
                        }
                        result.result = true;
                        result._obj = listPlant;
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

        public ResultMessage GetPlantByRegion(string dbConn, SearchDataModel search) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    if (search.listRegion.Where(e => e.Contains("GLOBAL")).Count() > 0)
                    {
                        sb.Append("select plant_id,name,region,co2_kwh,co2_water,co2_gas,water_reduct_goal,energy_reduct_goal,active from [dbo].[tbPlant] order by name");
                    }
                    else {
                        string regionFilter = "";
                        foreach (string strRegion in search.listRegion.Where(e => !e.Contains("GLOBAL")).ToArray<string>()) {
                            regionFilter = regionFilter + "'" + strRegion + "',";
                        }
                        regionFilter = regionFilter.Substring(0, regionFilter.Length - 1);

                        sb.Append("select plant_id,name,region,co2_kwh,co2_water,co2_gas,water_reduct_goal,energy_reduct_goal,active from [dbo].[tbPlant] where region in (" + regionFilter + ") order by name");
                    }

                    string _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        DataTable dt = SqlExtension.QueryTable(command);
                        List<PlantModel> listPlant = new List<PlantModel>();
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            PlantModel plant = new PlantModel();
                            plant.plant_id = (int)dt.Rows[i]["plant_id"];
                            plant.name = (string)dt.Rows[i]["name"];
                            plant.region = (string)dt.Rows[i]["region"];
                            plant.co2_kwh = (double)dt.Rows[i]["co2_kwh"];
                            plant.co2_water = (double)dt.Rows[i]["co2_water"];
                            plant.co2_gas = (double)dt.Rows[i]["co2_gas"];
                            plant.water_reduct_goal = (double)dt.Rows[i]["water_reduct_goal"];
                            plant.energy_reduct_goal = (double)dt.Rows[i]["energy_reduct_goal"];
                            plant.active = (bool)dt.Rows[i]["active"];
                            listPlant.Add(plant);
                        }
                        result.result = true;
                        result._obj = listPlant;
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

        public ResultMessage FilterPlant(string dbConn, SearchDataModel search) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select plant_id,name,region,co2_kwh,co2_water,co2_gas,water_reduct_goal,energy_reduct_goal,active from [dbo].[tbPlant] where 1 = 1 ");

                    if (!string.IsNullOrEmpty(search.plant_text)) {
                        sb.Append(" and name like '%" + search.plant_text + "%' ");
                    }

                    if (!string.IsNullOrEmpty(search.region)) {
                        sb.Append(" and region = '" + search.region + "' ");
                    }

                    sb.Append(" order by region,name");

                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        DataTable dt = SqlExtension.QueryTable(command);
                        List<PlantModel> listPlant = new List<PlantModel>();
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            PlantModel plant = new PlantModel();
                            plant.plant_id = (int)dt.Rows[i]["plant_id"];
                            plant.name = (string)dt.Rows[i]["name"];
                            plant.region = (string)dt.Rows[i]["region"];
                            plant.co2_kwh = (double)dt.Rows[i]["co2_kwh"];
                            plant.co2_water = (double)dt.Rows[i]["co2_water"];
                            plant.co2_gas = (double)dt.Rows[i]["co2_gas"];
                            plant.water_reduct_goal = (double)dt.Rows[i]["water_reduct_goal"];
                            plant.energy_reduct_goal = (double)dt.Rows[i]["energy_reduct_goal"];
                            plant.active = (bool)dt.Rows[i]["active"];
                            listPlant.Add(plant);
                        }
                        result.result = true;
                        result._obj = listPlant;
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

        public ResultMessage AddNewPlant(string dbConn, PlantModel model) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("insert into [dbo].[tbPlant]([name],[region],[co2_kwh],[co2_water],[co2_gas],[water_reduct_goal],[energy_reduct_goal]) ");
                    sb.Append(" values(@name,@region,@co2_kwh,@co2_water,@co2_gas,@water_reduct_goal,@energy_reduct_goal);SELECT CAST(scope_identity() AS int); ");

                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@name", SqlDbType.NVarChar).Value = model.name;
                        command.Parameters.Add("@region", SqlDbType.NVarChar).Value = model.region;
                        command.Parameters.Add("@co2_kwh", SqlDbType.Float).Value = model.co2_kwh;
                        command.Parameters.Add("@co2_water", SqlDbType.Float).Value = model.co2_water;
                        command.Parameters.Add("@co2_gas", SqlDbType.Float).Value = model.co2_gas;
                        command.Parameters.Add("@water_reduct_goal", SqlDbType.Float).Value = model.water_reduct_goal;
                        command.Parameters.Add("@energy_reduct_goal", SqlDbType.Float).Value = model.energy_reduct_goal;
                        model.plant_id = SqlExtension.QueryScalar(command);
                        result.result = true;
                        result._obj = model;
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

        public ResultMessage UpdatePlant(string dbConn, PlantModel model) {
            ResultMessage result = new ResultMessage();
            try
            {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("update [dbo].[tbPlant] set co2_kwh = @co2_kwh,co2_water = @co2_water,co2_gas = @co2_gas,water_reduct_goal = @water_reduct_goal");
                    sb.Append(",energy_reduct_goal = @energy_reduct_goal,active = @active where plant_id = @plant_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@co2_kwh", SqlDbType.Float).Value = model.co2_kwh;
                        command.Parameters.Add("@co2_water", SqlDbType.Float).Value = model.co2_water;
                        command.Parameters.Add("@co2_gas", SqlDbType.Float).Value = model.co2_gas;
                        command.Parameters.Add("@water_reduct_goal", SqlDbType.Float).Value = model.water_reduct_goal;
                        command.Parameters.Add("@energy_reduct_goal", SqlDbType.Float).Value = model.energy_reduct_goal;
                        command.Parameters.Add("@active", SqlDbType.Bit).Value = model.active;
                        command.Parameters.Add("@plant_id", SqlDbType.Int).Value = model.plant_id;
                        SqlExtension.ExcuteNonQuery(command);
                    }
                    connection.Close();
                }

                result.result = true;
                result.message = "Data was updated";

            }
            catch (Exception ex) {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage DeletePlant(string dbConn, List<PlantModel> model) {
            ResultMessage result = new ResultMessage();
            try {

                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("delete from [dbo].[tbPlant] where plant_id = @plant_id");
                    string _sql = sb.ToString();

                    for (int i = 0; i < model.Count; i++)
                    {
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@plant_id", SqlDbType.Int).Value = model[i].plant_id;
                            SqlExtension.ExcuteNonQuery(command);
                        }
                    }

                    connection.Close();
                }

                result.result = true;
                result.message = "Plant has been deleted";
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage GetGoalAdjustment(string dbConn) {
            ResultMessage result = new ResultMessage();
            try {
                List<GoaltModel> listGoal = new List<GoaltModel>();
                StringBuilder sb = new StringBuilder();
                sb.Append("select dti.value as region from [dbo].[tbDataGroup] dtg ");
                sb.Append("left join[dbo].[tbDataItem] dti on dti.data_group_id = dtg.data_group_id ");
                sb.Append(" where dtg.name = 'region'");
                string _sql = sb.ToString();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++) {
                            GoaltModel _goal = new GoaltModel();
                            _goal.region = (string)dt.Rows[i]["region"];
                            _goal.energy = 0;
                            _goal.water = 0;
                            listGoal.Add(_goal);
                        }
                    }

                    for (int i = 0; i < listGoal.Count; i++) {
                        sb = new StringBuilder();
                        sb.Append("select type,region,measure_weight from [dbo].[tbGoalAdjustment] where region = @region");
                        _sql = sb.ToString();
                        using (SqlCommand command = new SqlCommand(_sql, connection)) {
                            command.Parameters.Add("@region", SqlDbType.VarChar).Value = listGoal[i].region;
                            DataTable dt = SqlExtension.QueryTable(command);
                            for (int nRow = 0; nRow < dt.Rows.Count; nRow++) {
                                if ((string)dt.Rows[nRow]["type"] == "WATER")
                                {
                                    listGoal[i].water = (double)dt.Rows[nRow]["measure_weight"];
                                }
                                else if ((string)dt.Rows[nRow]["type"] == "ENERGY") {
                                    listGoal[i].energy = (double)dt.Rows[nRow]["measure_weight"];
                                }
                            }
                        }
                    }
                    connection.Close();
                }

                result.result = true;
                result._obj = listGoal;
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage UpdateGoalAdjustment(string dbConn, List<GoaltModel> listGoal) {
            ResultMessage result = new ResultMessage();
            try {
                    using (SqlConnection connection = new SqlConnection(dbConn)) {
                        connection.Open();

                        for (int i = 0; i < listGoal.Count; i++)
                        {
                            StringBuilder sb = new StringBuilder();
                            sb.Append("select 1 from [dbo].[tbGoalAdjustment] where region = @region and type = @type");
                            string _sql = sb.ToString();
                            // Check for water goal
                            bool isNew = true;
                            using (SqlCommand command = new SqlCommand(_sql, connection)) {
                                command.Parameters.Add("@region", SqlDbType.Int).Value = listGoal[i].region;
                                command.Parameters.Add("@type", SqlDbType.VarChar).Value = "WATER";
                                DataTable dt = SqlExtension.QueryTable(command);
                                if (dt.Rows.Count > 0) {
                                    isNew = false;
                                }
                            }

                            if (isNew)
                            {
                                sb = new StringBuilder();
                                sb.Append("insert into [dbo].[tbGoalAdjustment]([type],[region],[measure_weight]) values(@type,@region,@measure_weight)");
                                _sql = sb.ToString();
                                using (SqlCommand command = new SqlCommand(_sql, connection))
                                {
                                    command.Parameters.Add("@type", SqlDbType.VarChar).Value = "WATER";
                                    command.Parameters.Add("@region", SqlDbType.VarChar).Value = listGoal[i].region;
                                    command.Parameters.Add("@measure_weight", SqlDbType.Float).Value = listGoal[i].water;
                                    SqlExtension.ExcuteNonQuery(command);
                                }
                            }
                            else {
                                sb = new StringBuilder();
                                sb.Append("update [dbo].[tbGoalAdjustment] set [measure_weight] = @measure_weight where region = @region and type = @type");
                                _sql = sb.ToString();
                                using (SqlCommand command = new SqlCommand(_sql, connection))
                                {
                                    command.Parameters.Add("@type", SqlDbType.VarChar).Value = "WATER";
                                    command.Parameters.Add("@region", SqlDbType.VarChar).Value = listGoal[i].region;
                                    command.Parameters.Add("@measure_weight", SqlDbType.Float).Value = listGoal[i].water;
                                    SqlExtension.ExcuteNonQuery(command);
                                }
                            }

                            // Check for energy goal
                            isNew = true;
                            sb = new StringBuilder();
                            sb.Append("select 1 from [dbo].[tbGoalAdjustment] where region = @region and type = @type");
                            using (SqlCommand command = new SqlCommand(_sql, connection))
                            {
                                command.Parameters.Add("@region", SqlDbType.Int).Value = listGoal[i].region;
                                command.Parameters.Add("@type", SqlDbType.VarChar).Value = "ENERGY";
                                DataTable dt = SqlExtension.QueryTable(command);
                                if (dt.Rows.Count > 0)
                                {
                                    isNew = false;
                                }
                            }

                            if (isNew)
                            {
                                sb = new StringBuilder();
                                sb.Append("insert into [dbo].[tbGoalAdjustment]([type],[region],[measure_weight]) values(@type,@region,@measure_weight)");
                                _sql = sb.ToString();
                                using (SqlCommand command = new SqlCommand(_sql, connection))
                                {
                                    command.Parameters.Add("@type", SqlDbType.VarChar).Value = "ENERGY";
                                    command.Parameters.Add("@region", SqlDbType.VarChar).Value = listGoal[i].region;
                                    command.Parameters.Add("@measure_weight", SqlDbType.Float).Value = listGoal[i].water;
                                    SqlExtension.ExcuteNonQuery(command);
                                }
                            }
                            else
                            {
                                sb = new StringBuilder();
                                sb.Append("update [dbo].[tbGoalAdjustment] set [measure_weight] = @measure_weight where region = @region and type = @type");
                                _sql = sb.ToString();
                                using (SqlCommand command = new SqlCommand(_sql, connection))
                                {
                                    command.Parameters.Add("@type", SqlDbType.VarChar).Value = "ENERGY";
                                    command.Parameters.Add("@region", SqlDbType.VarChar).Value = listGoal[i].region;
                                    command.Parameters.Add("@measure_weight", SqlDbType.Float).Value = listGoal[i].water;
                                    SqlExtension.ExcuteNonQuery(command);
                                }
                            }
                        }

                        connection.Close();
                    }

                    result.result = true;
                    result.message = "Data was saved";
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
