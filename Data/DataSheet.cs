using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.Data
{
    public class DataSheet
    {
        public ResultMessage GetDataSheet(string dbConn,string year,string metric) {
            ResultMessage result = new ResultMessage();
            try
            {
                List<DataSheetModel> dataSheetList = new List<DataSheetModel>();
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();

                    sb.Append("select [plant_id],[name],[region] from [dbo].[tbPlant] order by region,name");
                    string _sql = sb.ToString();

                    List<PlantModel> listPlant = new List<PlantModel>();

                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        DataTable dt = SqlExtension.QueryTable(command);
                        
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            PlantModel plant = new PlantModel();
                            plant.plant_id = (int)dt.Rows[i]["plant_id"];
                            plant.name = (string)dt.Rows[i]["name"];
                            plant.region = (string)dt.Rows[i]["region"];
                            listPlant.Add(plant);
                        }
                    }


                    for (int i = 0; i < listPlant.Count; i++)
                    {

                        #region query by plant and year
                        _sql = @"select sum(t1.co2_kwh)/ (select count(*) from[dbo].[tbDataConsumption] where plant_id = " + listPlant[i].plant_id.ToString() + @" and entry_year = " + year + @") as co2_cons_electric
		                                ,sum(t1.co2_water) / (select count(*) from[dbo].[tbDataConsumption] where plant_id = " + listPlant[i].plant_id.ToString() + @" and entry_year = " + year + @") as co2_cons_water
		                                ,sum(t1.co2_gas) / (select count(*) from[dbo].[tbDataConsumption] where plant_id = " + listPlant[i].plant_id.ToString() + @" and entry_year = " + year + @") as co2_cons_gas
		                                ,sum(t1.salable_net_pound) as salable_net_pound
		                                ,sum(t1.salable_net_kg) as salable_net_kg
		                                ,sum(t1.elect_cons) as elect_cons
		                                ,sum(t1.water_cons) as water_cons
		                                ,sum(t1.water_cons_kwh) as water_cons_kwh
		                                ,sum(t1.gas_cons_cft) as gas_cons_cft_us
		                                ,sum(t1.gas_cons_cft / 35.31) as gas_cons_cft_metric
		                                ,sum(t1.tot_tons_co2_electric) as tot_co2_electric
		                                ,sum(t1.tot_tons_co2_water) as tot_co2_water
		                                ,sum(t1.co2_cft) as tot_co2_gas
                                    from
                                    (
                                    select co2_kwh, co2_water, co2_gas,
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
                                        ([water_cons]*1000)*co2_water

                                        when 'USG' then
                                        ([water_cons])*co2_water
	                                    else
		                                [water_cons]* co2_water

                                        END water_cons_kwh,
	                                    case upper([gas_cons_unit]) when 'M3' then
                                        [gas_cons]*35.31
	                                    else
	                                    [gas_cons]
                                        end gas_cons_cft,
                                        elect_cons*co2_kwh as tot_tons_co2_electric,
	                                    case UPPER([water_cons_unit]) when 'M3' then
                                        (([water_cons]*1000)* co2_water)*co2_kwh
                                        when 'USG' then
                                        (([water_cons]) * co2_water)*co2_kwh
	                                    else
		                                ([water_cons]* co2_water)*co2_kwh
                                        END tot_tons_co2_water,
	                                    case UPPER([gas_cons_unit]) when 'M3' then
                                        ((gas_cons)*35.31) * (co2_gas)
	                                    else
		                                (gas_cons) * (co2_gas)
                                        end co2_cft
                                    from[dbo].[tbDataConsumption] where plant_id = " + listPlant[i].plant_id.ToString() + @" and entry_year = " + year + @"
                                    ) t1";
                        #endregion

                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            DataTable dt = SqlExtension.QueryTable(command);
                            if (dt.Rows.Count > 0) {
                                DataSheetModel _dataSheet = new DataSheetModel();
                                _dataSheet.plant = listPlant[i].name;
                                _dataSheet.region = listPlant[i].region;
                                _dataSheet.co2_cons_electric = dt.Rows[0]["co2_cons_electric"] == DBNull.Value ? 0 : (double)dt.Rows[0]["co2_cons_electric"];
                                _dataSheet.co2_cons_water = dt.Rows[0]["co2_cons_water"] == DBNull.Value ? 0 : (double)dt.Rows[0]["co2_cons_water"];
                                _dataSheet.co2_cons_gas = dt.Rows[0]["co2_cons_gas"] == DBNull.Value ? 0 : (double)dt.Rows[0]["co2_cons_gas"];
                                _dataSheet.salable_kg = dt.Rows[0]["salable_net_kg"] == DBNull.Value ? 0 : (double)dt.Rows[0]["salable_net_kg"];
                                _dataSheet.salable_pound = dt.Rows[0]["salable_net_pound"] == DBNull.Value ? 0 : (double)dt.Rows[0]["salable_net_pound"];
                                _dataSheet.tot_cons_electric = dt.Rows[0]["elect_cons"] == DBNull.Value ? 0 : (double)dt.Rows[0]["elect_cons"];
                                _dataSheet.tot_cons_water = dt.Rows[0]["water_cons"] == DBNull.Value ? 0 : (double)dt.Rows[0]["water_cons"];
                                _dataSheet.tot_cons_water_kwh = dt.Rows[0]["water_cons_kwh"] == DBNull.Value ? 0 : (double)dt.Rows[0]["water_cons_kwh"];
                                _dataSheet.tot_cons_gas_us = dt.Rows[0]["gas_cons_cft_us"] == DBNull.Value ? 0 : (double)dt.Rows[0]["gas_cons_cft_us"];
                                _dataSheet.tot_cons_gas_metric = dt.Rows[0]["gas_cons_cft_metric"] == DBNull.Value ? 0 : (double)dt.Rows[0]["gas_cons_cft_metric"];
                                _dataSheet.co2_tot_electric = dt.Rows[0]["tot_co2_electric"] == DBNull.Value ? 0 : (double)dt.Rows[0]["tot_co2_electric"];
                                _dataSheet.co2_tot_water = dt.Rows[0]["tot_co2_water"] == DBNull.Value ? 0 : (double)dt.Rows[0]["tot_co2_water"];
                                _dataSheet.co2_tot_gas = dt.Rows[0]["tot_co2_gas"] == DBNull.Value ? 0 : (double)dt.Rows[0]["tot_co2_gas"];
                                if (metric == "US")
                                {
                                    _dataSheet.salable = _dataSheet.salable_pound;
                                    _dataSheet.tot_cons_gas = _dataSheet.tot_cons_gas_us;
                                }
                                else
                                {
                                    _dataSheet.salable = _dataSheet.salable_kg;
                                    _dataSheet.tot_cons_gas = _dataSheet.tot_cons_gas_metric;
                                }
                                _dataSheet.avg_energy = _dataSheet.tot_cons_electric / _dataSheet.salable;
                                _dataSheet.avg_h2o = _dataSheet.tot_cons_water / _dataSheet.salable;
                                _dataSheet.tot_tons_co2 = _dataSheet.co2_tot_electric + _dataSheet.co2_tot_water + _dataSheet.co2_tot_gas;
                                _dataSheet.avg_co2_emission = (_dataSheet.tot_tons_co2 * 1000) / _dataSheet.salable;
                                dataSheetList.Add(_dataSheet);
                            }
                        }
                    }
                }
                result.result = true;
                result._obj = dataSheetList;
            }
            catch (Exception ex) {
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }
    }
}
