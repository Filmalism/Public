using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.Data
{
    public class ChartQuery
    {

        public ResultMessage GetPlantPerformance(string dbConn, ChartQueryModel query) {
            ResultMessage result = new ResultMessage();
            try
            {

                ChartDataModel lineChartData = new ChartDataModel();
                lineChartData.ChartLabels = new List<ChartLabelModel>();

                for (int yy = query.StartYear; yy <= query.EndYear; yy++)
                {
                    for (int mm = query.StartMonth; mm <= query.EndMonth; mm++)
                    {
                        ChartLabelModel lbl = new ChartLabelModel();
                        lbl.Label = mm.ToString() + "/" + yy.ToString();
                        lineChartData.ChartLabels.Add(lbl);
                    }
                }

                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();

                    string strSql = @"select TB1.entry_month,TB1.entry_year,concat(TB1.entry_month,'/',TB1.entry_year) as month_label,sum(TB1.salable_pounds) as salable_pounds,sum(TB1.salable_Kg) as salable_kg
,iif(sum(TB1.salable_pounds) != 0,sum(TB1.water_cons_ltrs) / sum(TB1.salable_pounds),0) as water_usage_pounds
,iif(sum(TB1.salable_kg) != 0,sum(TB1.water_cons_ltrs) / sum(TB1.salable_kg),0) as water_usage_kg
,iif(sum(TB1.salable_pounds) != 0,sum(TB1.elect_cons_kwh) / sum(TB1.salable_pounds),0) as electric_usage_pounds
,iif(sum(TB1.salable_kg) != 0,sum(TB1.elect_cons_kwh) / sum(TB1.salable_kg),0) as electric_usage_kg
,iif(sum(TB1.salable_pounds) != 0,(sum(TB1.elect_co2 + TB1.gas_co2 + TB1.water_co2) / sum(TB1.salable_pounds)) * 1000,0) as co2_emission_pounds
,iif(sum(TB1.salable_kg) != 0,(sum(TB1.elect_co2 + TB1.gas_co2 + TB1.water_co2) / sum(TB1.salable_kg)) * 1000,0) as co2_emission_kg
from
(select tDcs.entry_month, tDcs.entry_year,case tDcs.unit_salable
                                    when 'Pounds' Then sum(tDcs.salable)
                                    ELSE sum(tDcs.salable) * 2.204
                              END salable_pounds
                             ,case tDcs.unit_salable
                                    when 'Kg' Then sum(tDcs.salable)
                                    ELSE sum(tDcs.salable) / 2.204
                              END salable_Kg, tDcs.unit_salable
                             ,case tDcs.water_cons_unit
                                    when 'm3' Then sum(tDcs.water_cons) * 1000
                                    when 'USG' then sum(tDcs.water_cons) * 3.7853
									else sum(tDcs.water_cons)
                              END water_cons_ltrs, tDcs.water_cons_unit
                             , sum(tDcs.elect_cons) as elect_cons_kwh
                             , sum(tDcs.elect_cons * tDcs.co2_kwh) as elect_co2
                             ,case tDcs.water_cons_unit
                                    when 'm3' Then sum((tDcs.water_cons * 1000) * tDcs.co2_water * tDcs.co2_kwh)
                                    when 'USG' Then sum((tDcs.water_cons * 3.7853) * tDcs.co2_water * tDcs.co2_kwh)
									else sum(tDcs.water_cons * tDcs.co2_water * tDcs.co2_kwh)
                              END water_co2
                             ,case tDcs.gas_cons_unit
                                    when 'm3' Then sum((tDcs.gas_cons * 35.31) * tDcs.co2_gas)
									else sum(tDcs.gas_cons * tDcs.co2_gas)
                              END gas_co2
        , sum(tDcs.salable) as org_salable
from[dbo].[tbDataConsumption] tDcs left join [dbo].[tbPlant] tbPlt
on tDcs.plant_id = tbPlt.plant_id
 where tDcs.entry_month >= @entry_month1 and tDcs.entry_month <= @entry_month2 and tDcs.entry_year >= @entry_year1 and tDcs.entry_year <= @entry_year2 ";

                    if (query.PlantId > 0)
                    {
                        strSql = strSql + " and tbPlt.plant_id = '" + query.PlantId + "' ";
                    }

                    strSql = strSql + @" group by tDcs.entry_month, tDcs.entry_year, tDcs.unit_salable, tDcs.water_cons_unit, tDcs.gas_cons_unit) AS TB1
GROUP BY TB1.entry_month,TB1.entry_year order by TB1.entry_month,TB1.entry_year";



                    string _sql = strSql;
                    lineChartData.DataSets = new List<ChartDataSetModel>();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@entry_month1", SqlDbType.Int).Value = query.StartMonth;
                        command.Parameters.Add("@entry_month2", SqlDbType.Int).Value = query.EndMonth;
                        command.Parameters.Add("@entry_year1", SqlDbType.Int).Value = query.StartYear;
                        command.Parameters.Add("@entry_year2", SqlDbType.Int).Value = query.EndYear;

                        ChartDataSetModel dtSetSalable = new ChartDataSetModel();
                        dtSetSalable.Label = "Salable";
                        dtSetSalable.DataPoint = new double[lineChartData.ChartLabels.Count];

                        ChartDataSetModel dtSetWaterUsage = new ChartDataSetModel();
                        dtSetWaterUsage.Label = "Water Usage";
                        dtSetWaterUsage.DataPoint = new double[lineChartData.ChartLabels.Count];

                        ChartDataSetModel dtSetElectricUsage = new ChartDataSetModel();
                        dtSetElectricUsage.Label = "Electric Usage";
                        dtSetElectricUsage.DataPoint = new double[lineChartData.ChartLabels.Count];

                        ChartDataSetModel dtSetCO2Emission = new ChartDataSetModel();
                        dtSetCO2Emission.Label = "CO2 Emission";
                        dtSetCO2Emission.DataPoint = new double[lineChartData.ChartLabels.Count];


                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {

                            //Find index of data
                            int indexLabel = -1;
                            string lblMonth = (string)dt.Rows[i]["month_label"];
                            for (int k = 0; k < lineChartData.ChartLabels.Count; k++)
                            {
                                if (lineChartData.ChartLabels[k].Label == lblMonth)
                                {
                                    indexLabel = k;
                                    k = lineChartData.ChartLabels.Count;
                                }
                            }

                            //Fetching data and store in array with index
                            if (query.Unit == "Kg")
                            {
                                // Salable
                                dtSetSalable.DataPoint[indexLabel] = (double)dt.Rows[i]["salable_kg"];
                                // Water usage
                                dtSetWaterUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["water_usage_kg"];
                                // Electric Usage
                                dtSetElectricUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["electric_usage_kg"];
                                // CO2 Emmision
                                dtSetCO2Emission.DataPoint[indexLabel] = (double)dt.Rows[i]["co2_emission_kg"];
                            }
                            else
                            {
                                // Get data as pounds units
                                // Salable
                                dtSetSalable.DataPoint[indexLabel] = (double)dt.Rows[i]["salable_pounds"];
                                // Water usage
                                dtSetWaterUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["water_usage_pounds"];
                                // Electric Usage
                                dtSetElectricUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["electric_usage_pounds"];
                                // CO2 Emmision
                                dtSetCO2Emission.DataPoint[indexLabel] = (double)dt.Rows[i]["co2_emission_pounds"];
                            }
                        }

                        lineChartData.DataSets.Add(dtSetSalable);
                        lineChartData.DataSets.Add(dtSetWaterUsage);
                        lineChartData.DataSets.Add(dtSetElectricUsage);
                        lineChartData.DataSets.Add(dtSetCO2Emission);
                        result.result = true;
                        result._obj = lineChartData;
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

        public ResultMessage GetRegionPerformance(string dbConn, ChartQueryModel query) {
            ResultMessage result = new ResultMessage();
            try {

                ChartDataModel lineChartData = new ChartDataModel();
                lineChartData.ChartLabels = new List<ChartLabelModel>();

                for (int yy = query.StartYear; yy <= query.EndYear; yy++) {
                    for (int mm = query.StartMonth; mm <= query.EndMonth; mm++) {
                        ChartLabelModel lbl = new ChartLabelModel();
                        lbl.Label = mm.ToString() + "/" + yy.ToString();
                        lineChartData.ChartLabels.Add(lbl);
                    }
                }

                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    //StringBuilder sb = new StringBuilder();
                    //sb.Append("select tb1.entry_id,tb1.plant_id,tb1.entry_month,tb1.entry_year,tb1.region,tb1.salable,tb1.unit_salable,tb1.elect_cons,tb1.elect_cons_unit,tb1.water_cons,tb1.water_cons_unit,tb1.gas_cons,tb1.gas_cons_unit");
                    //sb.Append(",tb1.elect_cost,tb1.water_cost,tb1.gas_cost,tb1.exchange_rate,tb1.co2_kwh,tb1.co2_water,tb1.co2_gas,tb1.water_reduct_goal,tb1.energy_reduct_goal,tb1.comments,tb2.name ");
                    //sb.Append(" from [dbo].[tbDataConsumption] tb1 left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id where tb1.entry_month >= @entry_month1 and tb1.entry_month <= @entry_month2 ");
                    //sb.Append(" and tb1.entry_year >= @entry_year1 and tb1.entry_year <= @entry_year2 ");
                    //if (query.Region != "GLOBAL") {
                    //    sb.Append(" and tb1.region = '" + query.Region + "'");
                    //}
                    //sb.Append(" order by tb1.entry_year,tb1.entry_month");

                    string strSql = @"select TB1.entry_month,TB1.entry_year,concat(TB1.entry_month,'/',TB1.entry_year) as month_label,
sum(TB1.salable_pounds) as salable_pounds,sum(TB1.salable_Kg) as salable_kg
,iif(sum(TB1.salable_pounds) != 0,sum(TB1.water_cons_ltrs) / sum(TB1.salable_pounds),0) as water_usage_pounds
,iif(sum(TB1.salable_kg) != 0,sum(TB1.water_cons_ltrs) / sum(TB1.salable_kg),0) as water_usage_kg
,iif(sum(TB1.salable_pounds) != 0,sum(TB1.elect_cons_kwh) / sum(TB1.salable_pounds),0) as electric_usage_pounds
,iif(sum(TB1.salable_kg) != 0,sum(TB1.elect_cons_kwh) / sum(TB1.salable_kg),0) as electric_usage_kg
,iif(sum(TB1.salable_pounds) != 0,(sum(TB1.elect_co2 + TB1.gas_co2 + TB1.water_co2) / sum(TB1.salable_pounds)) * 1000,0) as co2_emission_pounds
,iif(sum(TB1.salable_kg) != 0,(sum(TB1.elect_co2 + TB1.gas_co2 + TB1.water_co2) / sum(TB1.salable_kg)) * 1000,0) as co2_emission_kg
from
(select tDcs.entry_month, tDcs.entry_year,case tDcs.unit_salable
                                    when 'Pounds' Then sum(tDcs.salable)
                                    ELSE sum(tDcs.salable) * 2.204
                              END salable_pounds
                             ,case tDcs.unit_salable
                                    when 'Kg' Then sum(tDcs.salable)
                                    ELSE sum(tDcs.salable) / 2.204
                              END salable_Kg, tDcs.unit_salable
                             ,case tDcs.water_cons_unit
                                    when 'm3' Then sum(tDcs.water_cons) * 1000
                                    when 'USG' then sum(tDcs.water_cons) * 3.7853
									else sum(tDcs.water_cons)
                              END water_cons_ltrs, tDcs.water_cons_unit
                             , sum(tDcs.elect_cons) as elect_cons_kwh
                             , sum(tDcs.elect_cons * tDcs.co2_kwh) as elect_co2
                             ,case tDcs.water_cons_unit
                                    when 'm3' Then sum((tDcs.water_cons * 1000) * tDcs.co2_water * tDcs.co2_kwh)
                                    when 'USG' Then sum((tDcs.water_cons * 3.7853) * tDcs.co2_water * tDcs.co2_kwh)
									else sum(tDcs.water_cons * tDcs.co2_water * tDcs.co2_kwh)
                              END water_co2
                             ,case tDcs.gas_cons_unit
                                    when 'm3' Then sum((tDcs.gas_cons * 35.31) * tDcs.co2_gas)
									else sum(tDcs.gas_cons * tDcs.co2_gas)
                              END gas_co2
        , sum(tDcs.salable) as org_salable
from[dbo].[tbDataConsumption] tDcs left join [dbo].[tbPlant] tbPlt
on tDcs.plant_id = tbPlt.plant_id
 where tDcs.entry_month >= @entry_month1 and tDcs.entry_month <= @entry_month2 and tDcs.entry_year >= @entry_year1 and tDcs.entry_year <= @entry_year2 ";

                    if (query.Region != "GLOBAL")
                    {
                        strSql = strSql + " and tbPlt.region = '" + query.Region + "' ";
                    }

                    strSql = strSql + @" group by tDcs.entry_month, tDcs.entry_year, tDcs.unit_salable, tDcs.water_cons_unit, tDcs.gas_cons_unit) AS TB1
GROUP BY TB1.entry_month,TB1.entry_year order by TB1.entry_month,TB1.entry_year";

                    

                    string _sql = strSql;
                    lineChartData.DataSets = new List<ChartDataSetModel>();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@entry_month1", SqlDbType.Int).Value = query.StartMonth;
                        command.Parameters.Add("@entry_month2", SqlDbType.Int).Value = query.EndMonth;
                        command.Parameters.Add("@entry_year1", SqlDbType.Int).Value = query.StartYear;
                        command.Parameters.Add("@entry_year2", SqlDbType.Int).Value = query.EndYear;

                        ChartDataSetModel dtSetSalable = new ChartDataSetModel();
                        dtSetSalable.Label = "Salable";
                        dtSetSalable.DataPoint = new double[lineChartData.ChartLabels.Count];

                        ChartDataSetModel dtSetWaterUsage = new ChartDataSetModel();
                        dtSetWaterUsage.Label = "Water Usage";
                        dtSetWaterUsage.DataPoint = new double[lineChartData.ChartLabels.Count];

                        ChartDataSetModel dtSetElectricUsage = new ChartDataSetModel();
                        dtSetElectricUsage.Label = "Electric Usage";
                        dtSetElectricUsage.DataPoint = new double[lineChartData.ChartLabels.Count];

                        ChartDataSetModel dtSetCO2Emission = new ChartDataSetModel();
                        dtSetCO2Emission.Label = "CO2 Emission";
                        dtSetCO2Emission.DataPoint = new double[lineChartData.ChartLabels.Count];


                        DataTable dt = SqlExtension.QueryTable(command);
                        for (int i = 0; i < dt.Rows.Count; i++) {

                            //Find index of data
                            int indexLabel = -1;
                            string lblMonth = (string)dt.Rows[i]["month_label"];
                            for (int k = 0; k < lineChartData.ChartLabels.Count; k++) {
                                if (lineChartData.ChartLabels[k].Label == lblMonth) {
                                    indexLabel = k;
                                    k = lineChartData.ChartLabels.Count;
                                }
                            }

                            //Fetching data and store in array with index
                            if (query.Unit == "Kg")
                            {
                                // Salable
                                dtSetSalable.DataPoint[indexLabel] = (double)dt.Rows[i]["salable_kg"];
                                // Water usage
                                dtSetWaterUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["water_usage_kg"];
                                // Electric Usage
                                dtSetElectricUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["electric_usage_kg"];
                                // CO2 Emmision
                                dtSetCO2Emission.DataPoint[indexLabel] = (double)dt.Rows[i]["co2_emission_kg"];
                            }
                            else {
                                // Get data as pounds units
                                // Salable
                                dtSetSalable.DataPoint[indexLabel] = (double)dt.Rows[i]["salable_pounds"];
                                // Water usage
                                dtSetWaterUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["water_usage_pounds"];
                                // Electric Usage
                                dtSetElectricUsage.DataPoint[indexLabel] = (double)dt.Rows[i]["electric_usage_pounds"];
                                // CO2 Emmision
                                dtSetCO2Emission.DataPoint[indexLabel] = (double)dt.Rows[i]["co2_emission_pounds"];
                            }
                        }

                        lineChartData.DataSets.Add(dtSetSalable);
                        lineChartData.DataSets.Add(dtSetWaterUsage);
                        lineChartData.DataSets.Add(dtSetElectricUsage);
                        lineChartData.DataSets.Add(dtSetCO2Emission);
                        result.result = true;
                        result._obj = lineChartData;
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
    }
}
