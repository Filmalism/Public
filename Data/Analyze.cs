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
    public class Analyze
    {
        public ResultMessage GetAnalyzeCompare(string dbConn, AnalyzeQuery _query) {
            ResultMessage result = new ResultMessage();
            try {
                List<AnalyzeModel> analyzeList = new List<AnalyzeModel>();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();

                    #region Query
                    sb.Append(@"select cs.co2_kwh, cs.co2_water, cs.co2_gas,
	                            case upper([unit_salable]) when 'KG' then
                                        [salable] * 2.204
			                        else

                                        [salable]
                                end salable_net_pound,
	                            case [unit_salable] when 'POUNDS' then
                                        [salable]/2.204
			                        else
				                        [salable]
                                end salable_net_kg,
                                    elect_cons,
	                            case UPPER([water_cons_unit]) when 'M3' then
                                [water_cons]*1000
	                            when 'USG' then
                                [water_cons]*3.7853
	                            else
		                        [water_cons]
                                END water_cons,
	                            case UPPER([water_cons_unit]) when 'M3' then
                                ([water_cons]*1000)*cs.co2_water

                                when 'USG' then
                                ([water_cons]*3.7853)*cs.co2_water
	                            else
		                        [water_cons]* cs.co2_water

                                END water_cons_kwh,
	                            case upper([gas_cons_unit]) when 'M3' then
                                [gas_cons]*35.31
	                            else
	                            [gas_cons]
                                end gas_cons_cft,
                                elect_cons*cs.co2_kwh as tot_tons_co2_electric,
	                            case UPPER([water_cons_unit]) when 'M3' then
                                (([water_cons]*1000)* cs.co2_water)*cs.co2_kwh
                                when 'USG' then
                                (([water_cons]*3.7853) * cs.co2_water)*cs.co2_kwh
	                            else
		                        ([water_cons]* cs.co2_water)*cs.co2_kwh
                                END tot_tons_co2_water,
	                            case UPPER([gas_cons_unit]) when 'M3' then
                                ((gas_cons)*35.31) * (cs.co2_gas)
	                            else
		                        (gas_cons) * (cs.co2_gas)
                                end co2_cft,
		                        cs.water_reduct_goal,cs.energy_reduct_goal
		                        ,entry_month,entry_year,cs.plant_id,pt.name,pt.region
                            from[dbo].[tbDataConsumption] cs
	                        left join [dbo].[tbPlant] pt on pt.plant_id = cs.plant_id 
	                        where entry_year >= @entry_year_previous and entry_year <= @entry_year_current and pt.active = 1
	                        order by entry_year,region,name,entry_month");
                    #endregion

                    string _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@entry_year_previous", SqlDbType.Int).Value = _query.previous_year;
                        command.Parameters.Add("@entry_year_current", SqlDbType.Int).Value = _query.current_year;

                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++) {
                            AnalyzeModel _model = new AnalyzeModel();
                            _model.co2_cft = dt.Rows[i]["co2_cft"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_cft"];
                            _model.co2_gas = dt.Rows[i]["co2_gas"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_gas"];
                            _model.co2_kwh = dt.Rows[i]["co2_kwh"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_kwh"];
                            _model.co2_water = dt.Rows[i]["co2_water"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_water"];
                            _model.elect_cons = dt.Rows[i]["elect_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["elect_cons"];
                            _model.energy_reduct_goal = dt.Rows[i]["energy_reduct_goal"] == DBNull.Value ? 0 : (double)dt.Rows[i]["energy_reduct_goal"];
                            _model.entry_month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                            _model.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                            _model.gas_cons_cft = dt.Rows[i]["gas_cons_cft"] == DBNull.Value ? 0 : (double)dt.Rows[i]["gas_cons_cft"];
                            _model.name = dt.Rows[i]["name"] == DBNull.Value ? "" : (string)dt.Rows[i]["name"];
                            _model.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                            _model.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                            _model.salable_net_kg = dt.Rows[i]["salable_net_kg"] == DBNull.Value ? 0 : (double)dt.Rows[i]["salable_net_kg"];
                            _model.salable_net_pound = dt.Rows[i]["salable_net_pound"] == DBNull.Value ? 0 : (double)dt.Rows[i]["salable_net_pound"];
                            _model.tot_tons_co2_electric = dt.Rows[i]["tot_tons_co2_electric"] == DBNull.Value ? 0 : (double)dt.Rows[i]["tot_tons_co2_electric"];
                            _model.tot_tons_co2_water = dt.Rows[i]["tot_tons_co2_water"] == DBNull.Value ? 0 : (double)dt.Rows[i]["tot_tons_co2_water"];
                            _model.water_cons = dt.Rows[i]["water_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_cons"];
                            _model.water_cons_kwh = dt.Rows[i]["water_cons_kwh"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_cons_kwh"];
                            _model.water_reduct_goal = dt.Rows[i]["water_reduct_goal"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_reduct_goal"];
                            analyzeList.Add(_model);
                        }
                    }

                    List<PlantModel> listPlant = new List<PlantModel>();

                    sb = new StringBuilder();
                    sb.Append("select name,region from [dbo].[tbPlant] where active = 1 order by region,name");
                    _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            PlantModel _model = new PlantModel();
                            _model.name = (string)dt.Rows[i]["name"];
                            _model.region = (string)dt.Rows[i]["region"];
                            listPlant.Add(_model);
                        }
                    }

                    //Overwrite yearly target
                    OverwriteTargetGoal(dbConn, ref analyzeList, listPlant, _query);


                    if (_query.type == "WATER")
                    {
                        TargetGoalWaterModel tgt = CalculateWaterTargetGoal(analyzeList, listPlant, _query);
                        result.result = true;
                        result._obj = tgt;
                    }
                    else if (_query.type == "ELECTRIC")
                    {
                        TargetGoalWaterModel tgt = CalculateEnergyTargetGoal(analyzeList, listPlant, _query);
                        result.result = true;
                        result._obj = tgt;
                    }
                    else if (_query.type == "CO2") {
                        TargetGoalWaterModel tgt = CalculateCO2TargetGoal(analyzeList, listPlant, _query);
                        result.result = true;
                        result._obj = tgt;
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

        private void OverwriteTargetGoal(string dbConn,ref List<AnalyzeModel> listAnalyze, List<PlantModel> listPLant, AnalyzeQuery _query) {
            try {

                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select plant_id,issue_qty,issue_qty_unit,elect_cons,elect_cons_unit,water_cons,water_cons_unit from [dbo].[tbTarget] where target_year = @target_year");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@target_year", SqlDbType.Int).Value = _query.current_year;
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            int _plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                            double _issue_qty = dt.Rows[i]["issue_qty"] == DBNull.Value ? 0 : (double)dt.Rows[i]["issue_qty"];
                            string _issue_qty_unit = dt.Rows[i]["issue_qty_unit"] == DBNull.Value ? "KG" : (string)dt.Rows[i]["issue_qty_unit"];
                            double _elect_cons = dt.Rows[i]["elect_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["elect_cons"];
                            string _elect_cons_unit = dt.Rows[i]["elect_cons_unit"] == DBNull.Value ? "KWH" : (string)dt.Rows[i]["elect_cons_unit"];
                            double _water_cons = dt.Rows[i]["water_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_cons"];
                            string _water_cons_unit = dt.Rows[i]["water_cons_unit"] == DBNull.Value ? "LTRS" : (string)dt.Rows[i]["water_cons_unit"];

                            if (_query.unit == "US")
                            {
                                if (_issue_qty_unit.Trim().ToUpper() == "KG")
                                {
                                    _issue_qty = _issue_qty * 2.204;
                                }
                            }
                            else
                            {
                                if (_issue_qty_unit.Trim().ToUpper() == "POUNDS")
                                {
                                    _issue_qty = _issue_qty / 2.204;
                                }
                            }

                            if (_water_cons_unit.Trim().ToUpper() == "M3")
                            {
                                _water_cons = _water_cons * 1000;
                            }
                            else if (_water_cons_unit.Trim().ToUpper() == "USG")
                            {
                                _water_cons = _water_cons * 3.7853;
                            }


                            double salable_weight_py = 0;
                            double water_consumption_py = 0;
                            double elect_consumption_py = 0;

                            if (_query.unit == "US")
                            {
                                salable_weight_py = listAnalyze.Where(c => c.plant_id == _plant_id && c.entry_year == _query.previous_year)
                                    .Sum(c => c.salable_net_pound);
                            }
                            else
                            {
                                salable_weight_py = listAnalyze.Where(c => c.plant_id == _plant_id && c.entry_year == _query.previous_year)
                                    .Sum(c => c.salable_net_kg);
                            }

                            water_consumption_py = listAnalyze.Where(c => c.plant_id == _plant_id && c.entry_year == _query.previous_year)
                                    .Sum(c => c.water_cons);

                            elect_consumption_py = listAnalyze.Where(c => c.plant_id == _plant_id && c.entry_year == _query.previous_year)
                                    .Sum(c => c.elect_cons);

                            double water_py_consume = water_consumption_py / salable_weight_py;
                            double elect_py_consume = elect_consumption_py / salable_weight_py;

                            double water_reduction_percent = (((_water_cons / _issue_qty) - water_py_consume) / water_py_consume) * 100;
                            double elect_reduction_percent = (((_elect_cons / _issue_qty) - elect_py_consume) / elect_py_consume) * 100;

                            int count_year = 0;

                            for (int k = 0; k < listAnalyze.Count; k++) {
                                if (listAnalyze[k].plant_id == _plant_id && listAnalyze[k].entry_year == _query.current_year) {
                                    listAnalyze[k].energy_reduct_goal = elect_reduction_percent;
                                    listAnalyze[k].water_reduct_goal = water_reduction_percent;
                                    listAnalyze[k].energy_reduct_goal_actual = (_elect_cons / _issue_qty);
                                    listAnalyze[k].water_reduct_goal_actual = (_water_cons / _issue_qty);

                                    listAnalyze[k].budget_sale_unit = _issue_qty;
                                    listAnalyze[k].budget_water_consume = _water_cons;
                                    listAnalyze[k].budget_energy_consume = _elect_cons;

                                    count_year = count_year + 1;
                                }
                            }

                            if (count_year == 0) {
                                try
                                {
                                    int countRec = listAnalyze.Where(c => c.plant_id == _plant_id && c.entry_year == _query.previous_year).Count();

                                    if (countRec > 0)
                                    {
                                        // So;ve issue when not found consume record for current year
                                        AnalyzeModel _anl = new AnalyzeModel();
                                        _anl.plant_id = _plant_id;
                                        _anl.entry_year = _query.current_year;
                                        _anl.entry_month = 1;
                                        _anl.name = listAnalyze.Where(c => c.plant_id == _plant_id && c.entry_year == _query.previous_year).FirstOrDefault().name;
                                        _anl.region = listAnalyze.Where(c => c.plant_id == _plant_id && c.entry_year == _query.previous_year).FirstOrDefault().region;
                                        _anl.energy_reduct_goal = elect_reduction_percent;
                                        _anl.water_reduct_goal = water_reduction_percent;
                                        _anl.energy_reduct_goal_actual = (_elect_cons / _issue_qty);
                                        _anl.water_reduct_goal_actual = (_water_cons / _issue_qty);

                                        _anl.budget_sale_unit = _issue_qty;
                                        _anl.budget_water_consume = _water_cons;
                                        _anl.budget_energy_consume = _elect_cons;
                                        listAnalyze.Add(_anl);
                                    }
                                }
                                catch (Exception ex) { 
                                
                                }
                                
                            }
                        }
                    }

                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private TargetGoalWaterModel CalculateWaterTargetGoal(List<AnalyzeModel> listAnalyze, List<PlantModel> listPlant, AnalyzeQuery _query) {
            TargetGoalWaterModel target = new TargetGoalWaterModel();
            try
            {
                target.current_month = _query.current_month;
                target.current_year = _query.current_year;
                target.previous_year = _query.previous_year;
                string title = "Water Consumption {0}";
                target.headTitle = _query.unit == "US" ? string.Format(title, "(Ltrs/Pounds)") : string.Format(title, "(Ltrs/Kg)");

                target.RegionTarget = new Dictionary<string, List<TargetGoalWaterRecord>>();

                //Global total parameter
                double glb_budget_sale_unit_total = 0;
                double glb_budget_water_consume_total = 0;
                double glb_water_consumption_previous_ytd = 0;
                double glb_salable_weight_total_previous_ytd = 0;
                double glb_water_consumption_previous_fy = 0;
                double glb_salable_weight_total_previous_fy = 0;
                double glb_water_consumption_current_ytd = 0;
                double glb_salable_weight_total_current_ytd = 0;

                foreach (string _region in listPlant.Select(e => e.region).Distinct()) {
                    TargetGoalRegion _targetReg = new TargetGoalRegion();
                    List<TargetGoalWaterRecord> _recs = new List<TargetGoalWaterRecord>();

                    double salable_weight_total_previous_fy = 0;
                    double salable_weight_total_previous_ytd = 0;
                    double salable_weight_total_current_fy = 0;
                    double salable_weight_total_current_ytd = 0;

                    double water_consumption_previous_fy = 0;
                    double water_consumption_previous_ytd = 0;
                    double water_consumption_current_fy = 0;
                    double water_consumption_current_ytd = 0;
                    double water_reduction_goal_total = 0;
                    double water_reduction_goal_actual_total = 0;
                    int tot_rec_reduction = 0;

                    double budget_sale_unit_total = 0;
                    double budget_water_consume_total = 0;






                    foreach (PlantModel _plant in listPlant.Where(x => x.region == _region)){
                        TargetGoalWaterRecord tgRec = new TargetGoalWaterRecord();
                        tgRec.plant_name = _plant.name;


                        double salable_weight = 0;

                        // ==================== Previous YTD
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year 
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_pound);
                        }
                        else {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year 
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_kg);
                        }


                        double water_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year 
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.water_cons);

                        salable_weight_total_previous_ytd = salable_weight_total_previous_ytd + salable_weight;
                        water_consumption_previous_ytd = water_consumption_previous_ytd + water_consumption;

                        tgRec.previous_ytd = water_consumption / salable_weight;

                        //================== Previous FY
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.salable_net_kg);
                        }

                        water_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.water_cons);

                        salable_weight_total_previous_fy = salable_weight_total_previous_fy + salable_weight;
                        water_consumption_previous_fy = water_consumption_previous_fy + water_consumption;

                        tgRec.previous_fy = water_consumption / salable_weight;

                        //================ Current YTD
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_kg);
                        }

                        water_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.water_cons);

                        salable_weight_total_current_ytd = salable_weight_total_current_ytd + salable_weight;
                        water_consumption_current_ytd = water_consumption_current_ytd + water_consumption;

                        tgRec.current_ytd = water_consumption / salable_weight;

                        // ======= Current Year target reduction as percentage
                        int totRec = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Count();
                        double water_reduct_goal = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.water_reduct_goal);
                        double water_reduct_goal_actual = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.water_reduct_goal_actual);

                        water_reduction_goal_total = water_reduction_goal_total + water_reduct_goal;
                        water_reduction_goal_actual_total = water_reduction_goal_actual_total + water_reduct_goal_actual;

                        tot_rec_reduction = tot_rec_reduction + totRec;

                        tgRec.reduction_target = water_reduct_goal / totRec;
                        tgRec.reduction_target_actual = water_reduct_goal_actual / totRec;
                        tgRec.current_target = tgRec.previous_fy * (1 + (tgRec.reduction_target/100));
                        tgRec.reduction_ytd = ((tgRec.current_ytd - tgRec.previous_ytd) / tgRec.previous_ytd)*100;
                        tgRec.reduction_fy = ((tgRec.current_ytd - tgRec.previous_fy) / tgRec.previous_fy)*100;

                        double budget_sale_unit = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.budget_sale_unit);
                        tgRec.budget_sale_unit = budget_sale_unit / totRec;

                        if (double.IsNaN(tgRec.budget_sale_unit)) {
                            tgRec.budget_sale_unit = 0;
                        }

                        budget_sale_unit_total = budget_sale_unit_total + tgRec.budget_sale_unit;

                        double budget_water_consume = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.budget_water_consume);
                        tgRec.budget_consumption = budget_water_consume / totRec;
                        if (double.IsNaN(tgRec.budget_consumption))
                        {
                            tgRec.budget_consumption = 0;
                        }
                        budget_water_consume_total = budget_water_consume_total + tgRec.budget_consumption;


                        _recs.Add(tgRec);

                        //tgRec.previous_ytd = 
                    }

                    //Summary value for global
                    glb_budget_sale_unit_total = glb_budget_sale_unit_total + budget_sale_unit_total;
                    glb_budget_water_consume_total = glb_budget_water_consume_total + budget_water_consume_total;
                    glb_water_consumption_previous_ytd = glb_water_consumption_previous_ytd + water_consumption_previous_ytd;
                    glb_salable_weight_total_previous_ytd = glb_salable_weight_total_previous_ytd + salable_weight_total_previous_ytd;
                    glb_water_consumption_previous_fy = glb_water_consumption_previous_fy + water_consumption_previous_fy;
                    glb_salable_weight_total_previous_fy = glb_salable_weight_total_previous_fy + salable_weight_total_previous_fy;
                    glb_water_consumption_current_ytd = glb_water_consumption_current_ytd + water_consumption_current_ytd;
                    glb_salable_weight_total_current_ytd = glb_salable_weight_total_current_ytd + salable_weight_total_current_ytd;



                    // Summary for region records
                    TargetGoalWaterRecord tgRecTot = new TargetGoalWaterRecord();
                    tgRecTot.plant_name = "Total";
                    tgRecTot.budget_sale_unit = budget_sale_unit_total;
                    tgRecTot.budget_consumption = budget_water_consume_total;

                    tgRecTot.previous_ytd = water_consumption_previous_ytd / salable_weight_total_previous_ytd;
                    tgRecTot.previous_fy = water_consumption_previous_fy / salable_weight_total_previous_fy;
                    tgRecTot.current_ytd = water_consumption_current_ytd / salable_weight_total_current_ytd;

                    tgRecTot.reduction_target_actual = budget_water_consume_total / budget_sale_unit_total;
                    tgRecTot.reduction_target = ((tgRecTot.reduction_target_actual - tgRecTot.previous_fy) / tgRecTot.previous_fy) * 100;
                    //tgRecTot.reduction_target = water_reduction_goal_total / tot_rec_reduction;
                    //tgRecTot.reduction_target_actual = water_reduction_goal_actual_total / tot_rec_reduction;
                    tgRecTot.current_target = tgRecTot.previous_fy * (1 + (tgRecTot.reduction_target/100));
                    tgRecTot.reduction_ytd = ((tgRecTot.current_ytd - tgRecTot.previous_ytd) / tgRecTot.previous_ytd)*100;
                    tgRecTot.reduction_fy = ((tgRecTot.current_ytd - tgRecTot.previous_fy) / tgRecTot.previous_fy)*100;
                    _recs.Add(tgRecTot);

                    target.RegionTarget.Add(_region, _recs);
                }


                List<TargetGoalWaterRecord> _glb_recs = new List<TargetGoalWaterRecord>();
                // Add summary global record
                TargetGoalWaterRecord tgGlbRecTot = new TargetGoalWaterRecord();
                tgGlbRecTot.plant_name = "Total";
                tgGlbRecTot.budget_sale_unit = glb_budget_sale_unit_total;
                tgGlbRecTot.budget_consumption = glb_budget_water_consume_total;

                tgGlbRecTot.previous_ytd = glb_water_consumption_previous_ytd / glb_salable_weight_total_previous_ytd;
                tgGlbRecTot.previous_fy = glb_water_consumption_previous_fy / glb_salable_weight_total_previous_fy;
                tgGlbRecTot.current_ytd = glb_water_consumption_current_ytd / glb_salable_weight_total_current_ytd;

                tgGlbRecTot.reduction_target_actual = glb_budget_water_consume_total / glb_budget_sale_unit_total;
                tgGlbRecTot.reduction_target = ((tgGlbRecTot.reduction_target_actual - tgGlbRecTot.previous_fy) / tgGlbRecTot.previous_fy) * 100;
                tgGlbRecTot.current_target = tgGlbRecTot.previous_fy * (1 + (tgGlbRecTot.reduction_target / 100));
                tgGlbRecTot.reduction_ytd = ((tgGlbRecTot.current_ytd - tgGlbRecTot.previous_ytd) / tgGlbRecTot.previous_ytd) * 100;
                tgGlbRecTot.reduction_fy = ((tgGlbRecTot.current_ytd - tgGlbRecTot.previous_fy) / tgGlbRecTot.previous_fy) * 100;
                _glb_recs.Add(tgGlbRecTot);

                target.RegionTarget.Add("GLOBAL", _glb_recs);

                //List<AnalyzeModel> aList = listAnalyze.FindAll(e => e.region == "NA" && e.name);

            }
            catch (Exception ex) {
                throw ex;
            }
            return target;
        }

        private TargetGoalWaterModel CalculateEnergyTargetGoal(List<AnalyzeModel> listAnalyze, List<PlantModel> listPlant, AnalyzeQuery _query) {
            TargetGoalWaterModel target = new TargetGoalWaterModel();
            try {
                target.current_month = _query.current_month;
                target.current_year = _query.current_year;
                target.previous_year = _query.previous_year;
                string title = "Electric Consumption {0}";
                target.headTitle = _query.unit == "US" ? string.Format(title, "(KWh/Pounds)") : string.Format(title, "(KWh/Kg)");

                target.RegionTarget = new Dictionary<string, List<TargetGoalWaterRecord>>();

                //Declare var for global
                double glb_budget_sale_unit_total = 0;
                double glb_budget_energy_consume_total = 0;
                double glb_energy_consumption_previous_ytd = 0;
                double glb_salable_weight_total_previous_ytd = 0;
                double glb_energy_consumption_previous_fy = 0;
                double glb_salable_weight_total_previous_fy = 0;
                double glb_energy_consumption_current_ytd = 0;
                double glb_salable_weight_total_current_ytd = 0;

                foreach (string _region in listPlant.Select(e => e.region).Distinct())
                {
                    TargetGoalRegion _targetReg = new TargetGoalRegion();
                    List<TargetGoalWaterRecord> _recs = new List<TargetGoalWaterRecord>();

                    double salable_weight_total_previous_fy = 0;
                    double salable_weight_total_previous_ytd = 0;
                    double salable_weight_total_current_fy = 0;
                    double salable_weight_total_current_ytd = 0;

                    double energy_consumption_previous_fy = 0;
                    double energy_consumption_previous_ytd = 0;
                    double energy_consumption_current_fy = 0;
                    double energy_consumption_current_ytd = 0;
                    double energy_reduction_goal_total = 0;
                    double energy_reduction_goal_actual_total = 0;
                    int tot_rec_reduction = 0;

                    double budget_sale_unit_total = 0;
                    double budget_energy_consume_total = 0;

                    foreach (PlantModel _plant in listPlant.Where(x => x.region == _region))
                    {
                        TargetGoalWaterRecord tgRec = new TargetGoalWaterRecord();
                        tgRec.plant_name = _plant.name;


                        double salable_weight = 0;

                        // ==================== Previous YTD
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_kg);
                        }


                        double enerygy_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.elect_cons);

                        salable_weight_total_previous_ytd = salable_weight_total_previous_ytd + salable_weight;
                        energy_consumption_previous_ytd = energy_consumption_previous_ytd + enerygy_consumption;

                        tgRec.previous_ytd = enerygy_consumption / salable_weight;

                        //================== Previous FY
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.salable_net_kg);
                        }

                        enerygy_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.elect_cons);

                        salable_weight_total_previous_fy = salable_weight_total_previous_fy + salable_weight;
                        energy_consumption_previous_fy = energy_consumption_previous_fy + enerygy_consumption;

                        tgRec.previous_fy = enerygy_consumption / salable_weight;

                        //================ Current YTD
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_kg);
                        }

                        enerygy_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.elect_cons);

                        salable_weight_total_current_ytd = salable_weight_total_current_ytd + salable_weight;
                        energy_consumption_current_ytd = energy_consumption_current_ytd + enerygy_consumption;

                        tgRec.current_ytd = enerygy_consumption / salable_weight;

                        // ======= Current Year target reduction as percentage
                        int totRec = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Count();
                        double energy_reduct_goal = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.energy_reduct_goal);
                        double energy_reduct_goal_actual = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.energy_reduct_goal_actual);

                        energy_reduction_goal_total = energy_reduction_goal_total + energy_reduct_goal;
                        energy_reduction_goal_actual_total = energy_reduction_goal_actual_total + energy_reduct_goal_actual;
                        tot_rec_reduction = tot_rec_reduction + totRec;

                        tgRec.reduction_target = energy_reduct_goal / totRec;
                        tgRec.reduction_target_actual = energy_reduct_goal_actual / totRec;
                        tgRec.current_target = tgRec.previous_fy * (1 + (tgRec.reduction_target / 100));
                        tgRec.reduction_ytd = ((tgRec.current_ytd - tgRec.previous_ytd) / tgRec.previous_ytd) * 100;
                        tgRec.reduction_fy = ((tgRec.current_ytd - tgRec.previous_fy) / tgRec.previous_fy) * 100;

                        double budget_sale_unit = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.budget_sale_unit);
                        tgRec.budget_sale_unit = budget_sale_unit / totRec;

                        if (double.IsNaN(tgRec.budget_sale_unit))
                        {
                            tgRec.budget_sale_unit = 0;
                        }
                        
                        
                        budget_sale_unit_total = budget_sale_unit_total + tgRec.budget_sale_unit;

                        double budget_energy_consume = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year).Sum(c => c.budget_energy_consume);
                        tgRec.budget_consumption = budget_energy_consume / totRec;

                        if (double.IsNaN(tgRec.budget_consumption))
                        {
                            tgRec.budget_consumption = 0;
                        }

                        budget_energy_consume_total = budget_energy_consume_total + tgRec.budget_consumption;

                        _recs.Add(tgRec);

                        //tgRec.previous_ytd = 
                    }

                    //Summary total for global value
                    glb_budget_sale_unit_total = glb_budget_sale_unit_total + budget_sale_unit_total;
                    glb_budget_energy_consume_total = glb_budget_energy_consume_total + budget_energy_consume_total;
                    glb_energy_consumption_previous_ytd = glb_energy_consumption_previous_ytd + energy_consumption_previous_ytd;
                    glb_salable_weight_total_previous_ytd = glb_salable_weight_total_previous_ytd + salable_weight_total_previous_ytd;
                    glb_energy_consumption_previous_fy = glb_energy_consumption_previous_fy + energy_consumption_previous_fy;
                    glb_salable_weight_total_previous_fy = glb_salable_weight_total_previous_fy + salable_weight_total_previous_fy;
                    glb_energy_consumption_current_ytd = glb_energy_consumption_current_ytd + energy_consumption_current_ytd;
                    glb_salable_weight_total_current_ytd = glb_salable_weight_total_current_ytd + salable_weight_total_current_ytd;



                    // Summary for region records
                    TargetGoalWaterRecord tgRecTot = new TargetGoalWaterRecord();
                    tgRecTot.plant_name = "Total";
                    tgRecTot.budget_sale_unit = budget_sale_unit_total;
                    tgRecTot.budget_consumption = budget_energy_consume_total;

                    tgRecTot.previous_ytd = energy_consumption_previous_ytd / salable_weight_total_previous_ytd;
                    tgRecTot.previous_fy = energy_consumption_previous_fy / salable_weight_total_previous_fy;
                    tgRecTot.current_ytd = energy_consumption_current_ytd / salable_weight_total_current_ytd;

                    tgRecTot.reduction_target_actual = budget_energy_consume_total / budget_sale_unit_total;
                    tgRecTot.reduction_target = ((tgRecTot.reduction_target_actual - tgRecTot.previous_fy) / tgRecTot.previous_fy) * 100;
                    //tgRecTot.reduction_target = energy_reduction_goal_total / tot_rec_reduction;
                    //tgRecTot.reduction_target_actual = energy_reduction_goal_actual_total / tot_rec_reduction;
                    tgRecTot.current_target = tgRecTot.previous_fy * (1 + (tgRecTot.reduction_target / 100));
                    tgRecTot.reduction_ytd = ((tgRecTot.current_ytd - tgRecTot.previous_ytd) / tgRecTot.previous_ytd) * 100;
                    tgRecTot.reduction_fy = ((tgRecTot.current_ytd - tgRecTot.previous_fy) / tgRecTot.previous_fy) * 100;
                    _recs.Add(tgRecTot);

                    target.RegionTarget.Add(_region, _recs);
                }

                List<TargetGoalWaterRecord> _glb_recs = new List<TargetGoalWaterRecord>();
                // Summary for global record
                TargetGoalWaterRecord tgGlbRecTot = new TargetGoalWaterRecord();
                tgGlbRecTot.plant_name = "Total";
                tgGlbRecTot.budget_sale_unit = glb_budget_sale_unit_total;
                tgGlbRecTot.budget_consumption = glb_budget_energy_consume_total;

                tgGlbRecTot.previous_ytd = glb_energy_consumption_previous_ytd / glb_salable_weight_total_previous_ytd;
                tgGlbRecTot.previous_fy = glb_energy_consumption_previous_fy / glb_salable_weight_total_previous_fy;
                tgGlbRecTot.current_ytd = glb_energy_consumption_current_ytd / glb_salable_weight_total_current_ytd;

                tgGlbRecTot.reduction_target_actual = glb_budget_energy_consume_total / glb_budget_sale_unit_total;
                tgGlbRecTot.reduction_target = ((tgGlbRecTot.reduction_target_actual - tgGlbRecTot.previous_fy) / tgGlbRecTot.previous_fy) * 100;
                //tgRecTot.reduction_target = energy_reduction_goal_total / tot_rec_reduction;
                //tgRecTot.reduction_target_actual = energy_reduction_goal_actual_total / tot_rec_reduction;
                tgGlbRecTot.current_target = tgGlbRecTot.previous_fy * (1 + (tgGlbRecTot.reduction_target / 100));
                tgGlbRecTot.reduction_ytd = ((tgGlbRecTot.current_ytd - tgGlbRecTot.previous_ytd) / tgGlbRecTot.previous_ytd) * 100;
                tgGlbRecTot.reduction_fy = ((tgGlbRecTot.current_ytd - tgGlbRecTot.previous_fy) / tgGlbRecTot.previous_fy) * 100;
                _glb_recs.Add(tgGlbRecTot);
                target.RegionTarget.Add("GLOBAL", _glb_recs);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return target;
        }

        private TargetGoalWaterModel CalculateCO2TargetGoal(List<AnalyzeModel> listAnalyze, List<PlantModel> listPlant, AnalyzeQuery _query) {
            TargetGoalWaterModel target = new TargetGoalWaterModel();
            try
            {
                target.current_month = _query.current_month;
                target.current_year = _query.current_year;
                target.previous_year = _query.previous_year;
                string title = "CO2 Footprint {0}";
                target.headTitle = _query.unit == "US" ? string.Format(title, "(KWh/Pounds)") : string.Format(title, "(KWh/Kg)");

                target.RegionTarget = new Dictionary<string, List<TargetGoalWaterRecord>>();

                //Declare global variable
                double glb_co2_consumption_previous_ytd = 0;
                double glb_salable_weight_total_previous_ytd = 0;
                double glb_co2_consumption_previous_fy = 0;
                double glb_salable_weight_total_previous_fy = 0;
                double glb_co2_consumption_current_ytd = 0;
                double glb_salable_weight_total_current_ytd = 0;

                foreach (string _region in listPlant.Select(e => e.region).Distinct())
                {
                    TargetGoalRegion _targetReg = new TargetGoalRegion();
                    List<TargetGoalWaterRecord> _recs = new List<TargetGoalWaterRecord>();

                    double salable_weight_total_previous_fy = 0;
                    double salable_weight_total_previous_ytd = 0;
                    double salable_weight_total_current_fy = 0;
                    double salable_weight_total_current_ytd = 0;

                    double co2_consumption_previous_fy = 0;
                    double co2_consumption_previous_ytd = 0;
                    double co2_consumption_current_fy = 0;
                    double co2_consumption_current_ytd = 0;
                    double co2_reduction_goal_total = 0;
                    int tot_rec_reduction = 0;


                    foreach (PlantModel _plant in listPlant.Where(x => x.region == _region))
                    {
                        TargetGoalWaterRecord tgRec = new TargetGoalWaterRecord();
                        tgRec.plant_name = _plant.name;


                        double salable_weight = 0;

                        // ==================== Previous YTD
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_kg);
                        }


                        double co2_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.tot_tons_co2_electric);

                        co2_consumption = co2_consumption + listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.tot_tons_co2_water);

                        co2_consumption = co2_consumption + listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.co2_cft);

                        salable_weight_total_previous_ytd = salable_weight_total_previous_ytd + salable_weight;
                        co2_consumption_previous_ytd = co2_consumption_previous_ytd + co2_consumption;

                        tgRec.previous_ytd = (co2_consumption / salable_weight) * 1000;

                        //================== Previous FY
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.salable_net_kg);
                        }

                        co2_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.tot_tons_co2_electric);

                        co2_consumption = co2_consumption + listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.tot_tons_co2_water);

                        co2_consumption = co2_consumption + listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.previous_year)
                                .Sum(c => c.co2_cft);

                        salable_weight_total_previous_fy = salable_weight_total_previous_fy + salable_weight;
                        co2_consumption_previous_fy = co2_consumption_previous_fy + co2_consumption;

                        tgRec.previous_fy = (co2_consumption / salable_weight) * 1000;

                        //================ Current YTD
                        if (_query.unit == "US")
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_pound);
                        }
                        else
                        {
                            salable_weight = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.salable_net_kg);
                        }

                        co2_consumption = listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.tot_tons_co2_electric);

                        co2_consumption = co2_consumption + listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.tot_tons_co2_water);

                        co2_consumption = co2_consumption + listAnalyze.Where(c => c.name == _plant.name && c.entry_year == _query.current_year
                                && c.entry_month <= _query.current_month)
                                .Sum(c => c.co2_cft);

                        salable_weight_total_current_ytd = salable_weight_total_current_ytd + salable_weight;
                        co2_consumption_current_ytd = co2_consumption_current_ytd + co2_consumption;

                        tgRec.current_ytd = (co2_consumption / salable_weight) * 1000;

                        // ======= Current Year target reduction as percentage
                        
                        tgRec.reduction_ytd = ((tgRec.current_ytd - tgRec.previous_ytd) / tgRec.previous_ytd) * 100;
                        tgRec.reduction_fy = ((tgRec.current_ytd - tgRec.previous_fy) / tgRec.previous_fy) * 100;



                        _recs.Add(tgRec);

                        //tgRec.previous_ytd = 
                    }

                    //Summary global value
                    glb_co2_consumption_previous_ytd = glb_co2_consumption_previous_ytd + co2_consumption_previous_ytd;
                    glb_salable_weight_total_previous_ytd = glb_salable_weight_total_previous_ytd + salable_weight_total_previous_ytd;
                    glb_co2_consumption_previous_fy = glb_co2_consumption_previous_fy  + co2_consumption_previous_fy;
                    glb_salable_weight_total_previous_fy = glb_salable_weight_total_previous_fy + salable_weight_total_previous_fy;
                    glb_co2_consumption_current_ytd = glb_co2_consumption_current_ytd + co2_consumption_current_ytd;
                    glb_salable_weight_total_current_ytd = glb_salable_weight_total_current_ytd + salable_weight_total_current_ytd;

                    // Summary for region records
                    TargetGoalWaterRecord tgRecTot = new TargetGoalWaterRecord();
                    tgRecTot.plant_name = _region;
                    tgRecTot.previous_ytd = (co2_consumption_previous_ytd / salable_weight_total_previous_ytd) * 1000;
                    tgRecTot.previous_fy = (co2_consumption_previous_fy / salable_weight_total_previous_fy) * 1000;
                    tgRecTot.current_ytd = (co2_consumption_current_ytd / salable_weight_total_current_ytd) * 1000;

                    //tgRecTot.reduction_target = energy_reduction_goal_total / tot_rec_reduction;
                    //tgRecTot.current_target = tgRecTot.previous_fy * (1 + (tgRecTot.reduction_target / 100));
                    tgRecTot.reduction_ytd = ((tgRecTot.current_ytd - tgRecTot.previous_ytd) / tgRecTot.previous_ytd) * 100;
                    tgRecTot.reduction_fy = ((tgRecTot.current_ytd - tgRecTot.previous_fy) / tgRecTot.previous_fy) * 100;
                    _recs.Add(tgRecTot);

                    target.RegionTarget.Add(_region, _recs);
                }


                // Summary for global records
                List<TargetGoalWaterRecord> _glb_recs = new List<TargetGoalWaterRecord>();
                TargetGoalWaterRecord tgGlbRecTot = new TargetGoalWaterRecord();
                tgGlbRecTot.plant_name = "Total";
                tgGlbRecTot.previous_ytd = (glb_co2_consumption_previous_ytd / glb_salable_weight_total_previous_ytd) * 1000;
                tgGlbRecTot.previous_fy = (glb_co2_consumption_previous_fy / glb_salable_weight_total_previous_fy) * 1000;
                tgGlbRecTot.current_ytd = (glb_co2_consumption_current_ytd / glb_salable_weight_total_current_ytd) * 1000;

                tgGlbRecTot.reduction_ytd = ((tgGlbRecTot.current_ytd - tgGlbRecTot.previous_ytd) / tgGlbRecTot.previous_ytd) * 100;
                tgGlbRecTot.reduction_fy = ((tgGlbRecTot.current_ytd - tgGlbRecTot.previous_fy) / tgGlbRecTot.previous_fy) * 100;
                _glb_recs.Add(tgGlbRecTot);

                target.RegionTarget.Add("GLOBAL", _glb_recs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return target;
        }

        public ResultMessage GetEnergyDashboard(string dbConn, int year, string region, string plant_id,string targetType) {
            ResultMessage result = new ResultMessage();
            try {
                DashboardTargetModel dbTg = new DashboardTargetModel();
                List<AnalyzeModel> analyzeList = new List<AnalyzeModel>();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    int pv_year = year - 1;
                    dbTg.current_year = year;
                    dbTg.previous_year = pv_year;
                    StringBuilder sb = new StringBuilder();

                    #region Query
                    sb.Append(@"select cs.co2_kwh, cs.co2_water, cs.co2_gas,
	                            case upper([unit_salable]) when 'KG' then
                                        [salable] * 2.204
			                        else

                                        [salable]
                                end salable_net_pound,
	                            case [unit_salable] when 'POUNDS' then
                                        [salable]/2.204
			                        else
				                        [salable]
                                end salable_net_kg,
                                    elect_cons,
	                            case UPPER([water_cons_unit]) when 'M3' then
                                [water_cons]*1000
	                            when 'USG' then
                                [water_cons]*3.7853
	                            else
		                        [water_cons]
                                END water_cons,
	                            case UPPER([water_cons_unit]) when 'M3' then
                                ([water_cons]*1000)*cs.co2_water

                                when 'USG' then
                                ([water_cons]*3.7853)*cs.co2_water
	                            else
		                        [water_cons]* cs.co2_water

                                END water_cons_kwh,
	                            case upper([gas_cons_unit]) when 'M3' then
                                [gas_cons]*35.31
	                            else
	                            [gas_cons]
                                end gas_cons_cft,
                                elect_cons*cs.co2_kwh as tot_tons_co2_electric,
	                            case UPPER([water_cons_unit]) when 'M3' then
                                (([water_cons]*1000)* cs.co2_water)*cs.co2_kwh
                                when 'USG' then
                                (([water_cons]*3.7853) * cs.co2_water)*cs.co2_kwh
	                            else
		                        ([water_cons]* cs.co2_water)*cs.co2_kwh
                                END tot_tons_co2_water,
	                            case UPPER([gas_cons_unit]) when 'M3' then
                                ((gas_cons)*35.31) * (cs.co2_gas)
	                            else
		                        (gas_cons) * (cs.co2_gas)
                                end co2_cft,
		                        cs.water_reduct_goal,cs.energy_reduct_goal
		                        ,entry_month,entry_year,cs.plant_id,pt.name,pt.region
                            from[dbo].[tbDataConsumption] cs
	                        left join [dbo].[tbPlant] pt on pt.plant_id = cs.plant_id 
	                        where entry_year >= @entry_year_previous and entry_year <= @entry_year_current and pt.active = 1 ");

                    if (!string.IsNullOrEmpty(region)) {
                        
                        string[] region_list = region.Split(',');
                        string reg_query = "";
                        foreach (string reg in region_list) {
                            if (!string.IsNullOrEmpty(reg)) {
                                reg_query = reg_query + "'" + reg + "',";
                            }
                        }

                        if (!string.IsNullOrEmpty(reg_query)) {
                            reg_query = reg_query.Substring(0, reg_query.Length - 1);
                            sb.Append(" and pt.region in (" + reg_query + ") ");
                        }
                    }

                    if (!string.IsNullOrEmpty(plant_id)) {
                        string[] plant_list = plant_id.Split(',');
                        string plant_query = "";
                        foreach (string plant in plant_list) {
                            if (!string.IsNullOrEmpty(plant)) {
                                plant_query = plant_query + "'" + plant + "',";
                            }
                        }

                        if (!string.IsNullOrEmpty(plant_query)) {
                            plant_query = plant_query.Substring(0, plant_query.Length - 1);
                            sb.Append(" and pt.plant_id in (" + plant_query + ") ");
                        }
                    }

                    sb.Append(" order by entry_year,region,name,entry_month");
                    #endregion

                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) 
                    {
                        command.Parameters.Add("@entry_year_previous", SqlDbType.Int).Value = pv_year;
                        command.Parameters.Add("@entry_year_current", SqlDbType.Int).Value = year;

                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            AnalyzeModel _model = new AnalyzeModel();
                            _model.co2_cft = dt.Rows[i]["co2_cft"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_cft"];
                            _model.co2_gas = dt.Rows[i]["co2_gas"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_gas"];
                            _model.co2_kwh = dt.Rows[i]["co2_kwh"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_kwh"];
                            _model.co2_water = dt.Rows[i]["co2_water"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_water"];
                            _model.elect_cons = dt.Rows[i]["elect_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["elect_cons"];
                            _model.energy_reduct_goal = dt.Rows[i]["energy_reduct_goal"] == DBNull.Value ? 0 : (double)dt.Rows[i]["energy_reduct_goal"];
                            _model.entry_month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                            _model.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                            _model.gas_cons_cft = dt.Rows[i]["gas_cons_cft"] == DBNull.Value ? 0 : (double)dt.Rows[i]["gas_cons_cft"];
                            _model.name = dt.Rows[i]["name"] == DBNull.Value ? "" : (string)dt.Rows[i]["name"];
                            _model.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                            _model.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                            _model.salable_net_kg = dt.Rows[i]["salable_net_kg"] == DBNull.Value ? 0 : (double)dt.Rows[i]["salable_net_kg"];
                            _model.salable_net_pound = dt.Rows[i]["salable_net_pound"] == DBNull.Value ? 0 : (double)dt.Rows[i]["salable_net_pound"];
                            _model.tot_tons_co2_electric = dt.Rows[i]["tot_tons_co2_electric"] == DBNull.Value ? 0 : (double)dt.Rows[i]["tot_tons_co2_electric"];
                            _model.tot_tons_co2_water = dt.Rows[i]["tot_tons_co2_water"] == DBNull.Value ? 0 : (double)dt.Rows[i]["tot_tons_co2_water"];
                            _model.water_cons = dt.Rows[i]["water_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_cons"];
                            _model.water_cons_kwh = dt.Rows[i]["water_cons_kwh"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_cons_kwh"];
                            _model.water_reduct_goal = dt.Rows[i]["water_reduct_goal"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_reduct_goal"];
                            analyzeList.Add(_model);
                        }
                    }

                    List<PlantModel> listPlant = new List<PlantModel>();

                    sb = new StringBuilder();
                    sb.Append("select name,region from [dbo].[tbPlant] where active = 1 order by region,name");
                    _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            PlantModel _model = new PlantModel();
                            _model.name = (string)dt.Rows[i]["name"];
                            _model.region = (string)dt.Rows[i]["region"];
                            listPlant.Add(_model);
                        }
                    }

                    AnalyzeQuery _query = new AnalyzeQuery();
                    _query.current_year = year;
                    _query.previous_year = pv_year;
                    _query.unit = "METRIC";

                    //Overwrite yearly target
                    OverwriteTargetGoal(dbConn, ref analyzeList, listPlant, _query);

                    double energy_consumption_pst_year = 0;
                    double sale_tot_past_year = 0;

                    if (targetType == "ELECTRIC") {
                        sale_tot_past_year = analyzeList.Where(c => c.entry_year == pv_year).Sum(c => c.salable_net_kg);
                        energy_consumption_pst_year = analyzeList.Where(c => c.entry_year == pv_year).Sum(c => c.elect_cons);
                        dbTg.py_target = energy_consumption_pst_year / sale_tot_past_year;
                        dbTg.cy_target_line = analyzeList.Where(c => c.entry_year == year).Sum(c => c.budget_energy_consume) / analyzeList.Where(c => c.entry_year == year).Sum(c => c.budget_sale_unit);
                        //

                        double year_tot_cons = 0;
                        double year_tot_sale = 0;
                        for (int i = 1; i <= 12; i++) {
                            double tot_cons = analyzeList.Where(c => c.entry_year == year && c.entry_month == i).Sum(c => c.elect_cons);
                            double tot_sale = analyzeList.Where(c => c.entry_year == year && c.entry_month == i).Sum(c => c.salable_net_kg);

                            year_tot_cons = year_tot_cons + tot_cons;
                            year_tot_sale = year_tot_sale + tot_sale;

                            if ((tot_cons > 0) && (tot_sale > 0))
                            {

                                switch (i)
                                {
                                    case 1:
                                        try
                                        {
                                            dbTg.jan_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.jan_act = 0;
                                        }
                                        break;
                                    case 2:
                                        try
                                        {
                                            dbTg.feb_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.feb_act = 0;
                                        }
                                        break;
                                    case 3:
                                        try
                                        {
                                            dbTg.mar_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.mar_act = 0;
                                        }
                                        break;
                                    case 4:
                                        try
                                        {
                                            dbTg.apr_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.apr_act = 0;
                                        }
                                        break;
                                    case 5:
                                        try
                                        {
                                            dbTg.may_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.may_act = 0;
                                        }
                                        break;
                                    case 6:
                                        try
                                        {
                                            dbTg.jun_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.jun_act = 0;
                                        }
                                        break;
                                    case 7:
                                        try
                                        {
                                            dbTg.jul_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.jul_act = 0;
                                        }
                                        break;
                                    case 8:
                                        try
                                        {
                                            dbTg.aug_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.aug_act = 0;
                                        }
                                        break;
                                    case 9:
                                        try
                                        {
                                            dbTg.sep_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.sep_act = 0;
                                        }
                                        break;
                                    case 10:
                                        try
                                        {
                                            dbTg.oct_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.oct_act = 0;
                                        }
                                        break;
                                    case 11:
                                        try
                                        {
                                            dbTg.nov_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.nov_act = 0;
                                        }
                                        break;
                                    case 12:
                                        try
                                        {
                                            dbTg.dec_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.dec_act = 0;
                                        }
                                        break;
                                }

                            }

                        }

                        dbTg.cy_average = year_tot_cons / year_tot_sale;

                    } else if (targetType == "WATER") 
                    {
                        sale_tot_past_year = analyzeList.Where(c => c.entry_year == pv_year).Sum(c => c.salable_net_kg);
                        energy_consumption_pst_year = analyzeList.Where(c => c.entry_year == pv_year).Sum(c => c.water_cons);
                        dbTg.py_target = energy_consumption_pst_year / sale_tot_past_year;
                        dbTg.cy_target_line = analyzeList.Where(c => c.entry_year == year).Sum(c => c.budget_water_consume) / analyzeList.Where(c => c.entry_year == year).Sum(c => c.budget_sale_unit);
                        //

                        double year_tot_cons = 0;
                        double year_tot_sale = 0;
                        for (int i = 1; i <= 12; i++)
                        {
                            double tot_cons = analyzeList.Where(c => c.entry_year == year && c.entry_month == i).Sum(c => c.water_cons);
                            double tot_sale = analyzeList.Where(c => c.entry_year == year && c.entry_month == i).Sum(c => c.salable_net_kg);

                            year_tot_cons = year_tot_cons + tot_cons;
                            year_tot_sale = year_tot_sale + tot_sale;

                            if ((tot_cons > 0) && (tot_sale > 0))
                            {

                                switch (i)
                                {
                                    case 1:
                                        try
                                        {
                                            dbTg.jan_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.jan_act = 0;
                                        }
                                        break;
                                    case 2:
                                        try
                                        {
                                            dbTg.feb_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.feb_act = 0;
                                        }
                                        break;
                                    case 3:
                                        try
                                        {
                                            dbTg.mar_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.mar_act = 0;
                                        }
                                        break;
                                    case 4:
                                        try
                                        {
                                            dbTg.apr_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.apr_act = 0;
                                        }
                                        break;
                                    case 5:
                                        try
                                        {
                                            dbTg.may_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.may_act = 0;
                                        }
                                        break;
                                    case 6:
                                        try
                                        {
                                            dbTg.jun_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.jun_act = 0;
                                        }
                                        break;
                                    case 7:
                                        try
                                        {
                                            dbTg.jul_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.jul_act = 0;
                                        }
                                        break;
                                    case 8:
                                        try
                                        {
                                            dbTg.aug_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.aug_act = 0;
                                        }
                                        break;
                                    case 9:
                                        try
                                        {
                                            dbTg.sep_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.sep_act = 0;
                                        }
                                        break;
                                    case 10:
                                        try
                                        {
                                            dbTg.oct_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.oct_act = 0;
                                        }
                                        break;
                                    case 11:
                                        try
                                        {
                                            dbTg.nov_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.nov_act = 0;
                                        }
                                        break;
                                    case 12:
                                        try
                                        {
                                            dbTg.dec_act = tot_cons / tot_sale;
                                        }
                                        catch (Exception ex)
                                        {
                                            dbTg.dec_act = 0;
                                        }
                                        break;
                                }

                            }

                        }

                        dbTg.cy_average = year_tot_cons / year_tot_sale;
                    }

                }

                dbTg.py_target = Math.Round(dbTg.py_target, 4);
                //dbTg.cy_target_line = Math.Round(dbTg.cy_target_line, 4);
                dbTg.cy_target_line = GetTargetGoal(dbConn, year, plant_id, targetType);
                dbTg.cy_average = Math.Round(dbTg.cy_average, 4);

                dbTg.jan_act = Math.Round(dbTg.jan_act, 4);
                dbTg.feb_act = Math.Round(dbTg.feb_act, 4);
                dbTg.mar_act = Math.Round(dbTg.mar_act, 4);
                dbTg.apr_act = Math.Round(dbTg.apr_act, 4);
                dbTg.may_act = Math.Round(dbTg.may_act, 4);
                dbTg.jun_act = Math.Round(dbTg.jun_act, 4);
                dbTg.jul_act = Math.Round(dbTg.jul_act, 4);
                dbTg.aug_act = Math.Round(dbTg.aug_act, 4);
                dbTg.sep_act = Math.Round(dbTg.sep_act, 4);
                dbTg.oct_act = Math.Round(dbTg.oct_act, 4);
                dbTg.nov_act = Math.Round(dbTg.nov_act, 4);
                dbTg.dec_act = Math.Round(dbTg.dec_act, 4);

                result.result = true;
                result._obj = dbTg;
            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }


        public ResultMessage GetWasteConsume(string dbConn, int year, string region, string plant_id) 
        {
            ResultMessage result = new ResultMessage();
            try {
                //Waste _waste = new Waste();
                //ResultMessage msg = _waste.ReportingGetDestinationCompareProd(_dbConn, _search.search_year, _search.region);

            }
            catch (Exception ex)
            {
                result.result = false;
                result.message = ex.Message;
            }
            return result;

        }

        public double GetTargetGoal(string dbConn, int year, string plant_id,string targetType,string _unit_metric = "METRIC") {
            try
            {
                double avg_target = 0;
                StringBuilder sb = new StringBuilder();
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    sb.Append("select issue_qty,issue_qty_unit,elect_cons,elect_cons_unit,water_cons,water_cons_unit from [dbo].[tbTarget] where target_year = @target_year ");

                    if (!string.IsNullOrEmpty(plant_id))
                    {
                        string[] plant_list = plant_id.Split(',');
                        string plant_query = "";
                        foreach (string plant in plant_list)
                        {
                            if (!string.IsNullOrEmpty(plant))
                            {
                                plant_query = plant_query + "'" + plant + "',";
                            }
                        }

                        if (!string.IsNullOrEmpty(plant_query))
                        {
                            plant_query = plant_query.Substring(0, plant_query.Length - 1);
                            sb.Append(" and plant_id in (" + plant_query + ") ");
                        }
                    }

                    double sum_issue_qty = 0;
                    double sum_electric_consume = 0;
                    double sum_water_consume = 0;

                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@target_year", SqlDbType.Int).Value = year;
                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++) {

                            double _issue_qty = dt.Rows[i]["issue_qty"] == DBNull.Value ? 0 : (double)dt.Rows[i]["issue_qty"];
                            string _issue_qty_unit = dt.Rows[i]["issue_qty_unit"] == DBNull.Value ? "KG" : (string)dt.Rows[i]["issue_qty_unit"];
                            double _elect_cons = dt.Rows[i]["elect_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["elect_cons"];
                            string _elect_cons_unit = dt.Rows[i]["elect_cons_unit"] == DBNull.Value ? "KWH" : (string)dt.Rows[i]["elect_cons_unit"];
                            double _water_cons = dt.Rows[i]["water_cons"] == DBNull.Value ? 0 : (double)dt.Rows[i]["water_cons"];
                            string _water_cons_unit = dt.Rows[i]["water_cons_unit"] == DBNull.Value ? "LTRS" : (string)dt.Rows[i]["water_cons_unit"];

                            if (_unit_metric == "US")
                            {
                                if (_issue_qty_unit.Trim().ToUpper() == "KG")
                                {
                                    _issue_qty = _issue_qty * 2.204;
                                }
                            }
                            else
                            {
                                if (_issue_qty_unit.Trim().ToUpper() == "POUNDS")
                                {
                                    _issue_qty = _issue_qty / 2.204;
                                }
                            }

                            if (_water_cons_unit.Trim().ToUpper() == "M3")
                            {
                                _water_cons = _water_cons * 1000;
                            }
                            else if (_water_cons_unit.Trim().ToUpper() == "USG")
                            {
                                _water_cons = _water_cons * 3.7853;
                            }

                            sum_issue_qty = sum_issue_qty + _issue_qty;
                            sum_electric_consume = sum_electric_consume + _elect_cons;
                            sum_water_consume = sum_water_consume + _water_cons;

                        }


                        //dt.Rows[i]["co2_cft"] == DBNull.Value ? 0 : (double)dt.Rows[i]["co2_cft"];
                    }

                    try
                    {
                        if (targetType == "ELECTRIC")
                        {
                            avg_target = sum_electric_consume / sum_issue_qty;
                        }
                        else
                        {
                            avg_target = sum_water_consume / sum_issue_qty;
                        }
                    }
                    catch (Exception ex) {
                        avg_target = 0;
                    }
                    

                }
                    

                

                return Math.Round(avg_target,4);
            }
            catch (Exception ex) {
                throw ex;
            }
        }


    }
}
