using DataLayer.Models;
using DataLayer.SqlLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.Data
{
    public class Incident
    {
        public ResultMessage SaveIncidentData(string dbConn, IncidentModel _incident) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                //Save incident header will insert/update
                _incident.incident_id = AddIncidentHeader(connection, _incident, sqlTrans);

                foreach (IncidentDetailModel _incident_item in _incident.incident_items) {
                    //Save incident detail
                    AddIncidentDetail(connection, _incident_item, sqlTrans);
                }

                sqlTrans.Commit();
                result.result = true;

            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                result.result = false;
                result.message = ex.Message;
            }
            finally {
                
                connection.Close();
                connection.Dispose();
            }
            return result;
        }

        public ResultMessage SaveBatchIncidentData(string dbConn, List<IncidentModel> _incident_list) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                foreach (IncidentModel _incident in _incident_list) {
                    //Save incident header will insert/update
                    _incident.incident_id = AddIncidentHeader(connection, _incident, sqlTrans);

                    foreach (IncidentDetailModel _incident_item in _incident.incident_items)
                    {
                        //Save incident detail
                        AddIncidentDetail(connection, _incident_item, sqlTrans);
                    }
                }
                
                sqlTrans.Commit();
                result.result = true;
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                result.result = false;
                result.message = ex.Message;
            }
            finally
            {

                connection.Close();
                connection.Dispose();
            }
            return result;
        }

        public ResultMessage GetIncidentById(string dbConn, IncidentQuery _query) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    result._obj = GetIncidentByIncidentId(connection, _query.incident_id);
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

        public ResultMessage SearchIncident(string dbConn, IncidentQuery _query) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    result._obj = SearchIncident(connection, _query);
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

        private bool DeleteIncident(SqlConnection _conn, int incident_id, SqlTransaction sqlTrans = null) {
            bool isDelete = false;
            try {
                StringBuilder sb = new StringBuilder();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isDelete;
        }

        private List<IncidentModel> SearchIncident(SqlConnection _conn, IncidentQuery _query, SqlTransaction sqlTrans = null) {
            List<IncidentModel> _listIncident = new List<IncidentModel>();
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.[incident_id],tb1.[plant_id],tb4.[name] as plant_name,tb1.[entry_date],tb1.[entry_month],tb1.[entry_year],tb1.[region],tb1.[head_count],tb1.[workable_days]");
                sb.Append(",tb1.[lost_hours],tb1.[num_days_without_oshas],tb1.[datetime],tb1.[user_id],tb2.[inc_detail_id],tb2.[inc_master_id],tb2.[tot_incident]");
                sb.Append(",tb3.[seq],tb3.[incident_type],tb3.[incident] ");
                sb.Append(" from [dbo].[tbDataIncident] tb1 ");
                sb.Append("left join [dbo].[tbDataIncidentDetail] tb2 on tb2.incident_id = tb1.incident_id ");
                sb.Append("left join [dbo].[tbIncidentMaster] tb3 on tb3.id = tb2.inc_master_id ");
                sb.Append("left join [dbo].[tbPlant] tb4 on tb4.plant_id = tb1.plant_id ");
                sb.Append("where 1 = 1  ");
                if (_query.plant_id > 0) {
                    sb.Append("and tb4.plant_id = '" + _query.plant_id + "' ");
                }
                if ((_query.from_month > 0) && (_query.to_month > 0)) {
                    sb.Append("and tb1.[entry_month] >= '" + _query.from_month + "' and tb1.[entry_month] <= '" + _query.to_year + "' ");
                }
                if ((_query.from_year > 0) && (_query.to_year > 0)) {
                    sb.Append("and tb1.[entry_year] >= '" + _query.from_year + "' and tb1.[entry_year] <= '" + _query.to_year + "' ");
                }
                sb.Append(" order by tb1.incident_id, tb3.incident_type, tb3.seq");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }

                    DataTable dt = SqlExtension.QueryTable(command);

                    int current_incident_id = 0;

                    IncidentModel _incident = new IncidentModel();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (current_incident_id != (int)dt.Rows[i]["incident_id"])
                        {
                            current_incident_id = (int)dt.Rows[i]["incident_id"];
                            _incident = new IncidentModel();
                            _incident.incident_id = dt.Rows[i]["incident_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["incident_id"];
                            _incident.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                            _incident.plant = dt.Rows[i]["plant_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant_name"];
                            _incident.entry_date = dt.Rows[i]["entry_date"] == DBNull.Value ? DateTime.Now : (DateTime)dt.Rows[i]["entry_date"];
                            _incident.entry_month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                            _incident.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                            _incident.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                            _incident.head_count = dt.Rows[i]["head_count"] == DBNull.Value ? 0 : (int)dt.Rows[i]["head_count"];
                            _incident.workable_days = dt.Rows[i]["workable_days"] == DBNull.Value ? 0 : (int)dt.Rows[i]["workable_days"];
                            _incident.lost_hours = dt.Rows[i]["lost_hours"] == DBNull.Value ? 0 : (double)dt.Rows[i]["lost_hours"];
                            _incident.num_days_without_oshas = dt.Rows[i]["num_days_without_oshas"] == DBNull.Value ? 0 : (double)dt.Rows[i]["num_days_without_oshas"];
                            _incident.user_id = dt.Rows[i]["user_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["user_id"];
                            _incident.incident_items = new List<IncidentDetailModel>();
                        }
                        else {
                            IncidentDetailModel _detail = new IncidentDetailModel();
                            _detail.incident_id = dt.Rows[i]["incident_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["incident_id"];
                            _detail.inc_detail_id = dt.Rows[i]["inc_detail_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["inc_detail_id"];
                            _detail.tot_incident = dt.Rows[i]["tot_incident"] == DBNull.Value ? 0 : (int)dt.Rows[i]["tot_incident"];
                            _detail.incident = new IncidentMasterModel();
                            _detail.incident.seq = dt.Rows[i]["seq"] == DBNull.Value ? 0 : (int)dt.Rows[i]["seq"];
                            _detail.incident.incident_type = dt.Rows[i]["incident_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["incident_type"];
                            _detail.incident.incident = dt.Rows[i]["incident"] == DBNull.Value ? "" : (string)dt.Rows[i]["incident"];
                            _incident.incident_items.Add(_detail);
                        }

                        if ((i + 1) < dt.Rows.Count)
                        {
                            if ((int)dt.Rows[i + 1]["incident_id"] != current_incident_id) {
                                _listIncident.Add(_incident);
                            }
                        }
                        else {
                            _listIncident.Add(_incident);
                        }
                    }
                }

            }
            catch (Exception ex) {
                throw ex;
            }
            return _listIncident;
        }

        private IncidentModel GetIncidentByIncidentId(SqlConnection _conn, int incident_id, SqlTransaction sqlTrans = null)
        {
            IncidentModel _incident = new IncidentModel();
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.[incident_id],tb1.[plant_id],tb4.[name] as plant_name,tb1.[entry_date],tb1.[entry_month],tb1.[entry_year],tb1.[region],tb1.[head_count],tb1.[workable_days]");
                sb.Append(",tb1.[lost_hours],tb1.[num_days_without_oshas],tb1.[datetime],tb1.[user_id],tb2.[inc_detail_id],tb2.[inc_master_id],tb2.[tot_incident]");
                sb.Append(",tb3.[seq],tb3.[incident_type],tb3.[incident] ");
                sb.Append(" from [dbo].[tbDataIncident] tb1 ");
                sb.Append("left join [dbo].[tbDataIncidentDetail] tb2 on tb2.incident_id = tb1.incident_id ");
                sb.Append("left join [dbo].[tbIncidentMaster] tb3 on tb3.id = tb2.inc_master_id ");
                sb.Append("left join [dbo].[tbPlant] tb4 on tb4.plant_id = tb1.plant_id ");
                sb.Append("where tb1.incident_id = @incident_id ");
                sb.Append(" order by tb1.incident_id, tb3.incident_type, tb3.seq");
                string _sql = sb.ToString();

                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@incident_id", SqlDbType.Int).Value = incident_id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++) {
                        if (i == 0) {
                            _incident.incident_id = dt.Rows[i]["incident_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["incident_id"];
                            _incident.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                            _incident.plant = dt.Rows[i]["plant_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant_name"];
                            _incident.entry_date = dt.Rows[i]["entry_date"] == DBNull.Value ? DateTime.Now : (DateTime)dt.Rows[i]["entry_date"];
                            _incident.entry_month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                            _incident.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                            _incident.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                            _incident.head_count = dt.Rows[i]["head_count"] == DBNull.Value ? 0 : (int)dt.Rows[i]["head_count"];
                            _incident.workable_days = dt.Rows[i]["workable_days"] == DBNull.Value ? 0 : (int)dt.Rows[i]["workable_days"];
                            _incident.lost_hours = dt.Rows[i]["lost_hours"] == DBNull.Value ? 0 : (double)dt.Rows[i]["lost_hours"];
                            _incident.num_days_without_oshas = dt.Rows[i]["num_days_without_oshas"] == DBNull.Value ? 0 : (double)dt.Rows[i]["num_days_without_oshas"];
                            _incident.user_id = dt.Rows[i]["user_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["user_id"];
                            _incident.incident_items = new List<IncidentDetailModel>();
                        }
                        IncidentDetailModel _detail = new IncidentDetailModel();
                        _detail.incident_id = dt.Rows[i]["incident_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["incident_id"];
                        _detail.inc_detail_id = dt.Rows[i]["inc_detail_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["inc_detail_id"];
                        _detail.tot_incident = dt.Rows[i]["tot_incident"] == DBNull.Value ? 0 : (int)dt.Rows[i]["tot_incident"];
                        _detail.incident = new IncidentMasterModel();
                        _detail.incident.seq = dt.Rows[i]["seq"] == DBNull.Value ? 0 : (int)dt.Rows[i]["seq"];
                        _detail.incident.incident_type = dt.Rows[i]["incident_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["incident_type"];
                        _detail.incident.incident = dt.Rows[i]["incident"] == DBNull.Value ? "" : (string)dt.Rows[i]["incident"];
                        _incident.incident_items.Add(_detail);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _incident;
        }

        //private bool UpdateIncidentHeader
        private int GetIncidentDetailId(SqlConnection _conn, IncidentDetailModel _incidentDetail, SqlTransaction sqlTrans = null) {
            int return_incident_detail_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select [inc_detail_id] from [dbo].[tbDataIncidentDetail] where [incident_id] = @incident_id and [inc_master_id] = @inc_master_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@incident_id", SqlDbType.Int).Value = _incidentDetail.incident_id;
                    command.Parameters.Add("@inc_master_id", SqlDbType.Int).Value = _incidentDetail.incident.id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        return_incident_detail_id = dt.Rows[0]["inc_detail_id"] == DBNull.Value ? 0 : (int)dt.Rows[0]["inc_detail_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return return_incident_detail_id;
        }

        private int AddIncidentDetail(SqlConnection _conn, IncidentDetailModel _incidentDetail, SqlTransaction sqlTrans = null) {
            int return_incident_detail_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                string _sql = "";
                return_incident_detail_id = GetIncidentDetailId(_conn, _incidentDetail, sqlTrans);
                if (return_incident_detail_id == 0)
                {
                    sb = new StringBuilder();
                    sb.Append("insert into [dbo].[tbDataIncidentDetail]([incident_id],[inc_master_id],[tot_incident]) ");
                    sb.Append("values(@incident_id,@inc_master_id,@tot_incident); SELECT CAST(scope_identity() AS int);");
                    _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                        if (sqlTrans != null) { command.Transaction = sqlTrans; }
                        command.Parameters.Add("@incident_id", SqlDbType.Int).Value = _incidentDetail.incident_id;
                        command.Parameters.Add("@inc_master_id", SqlDbType.Int).Value = _incidentDetail.incident.id;
                        command.Parameters.Add("@tot_incident", SqlDbType.Int).Value = _incidentDetail.tot_incident;
                        return_incident_detail_id = SqlExtension.QueryScalar(command);
                    }
                }
                else {
                    sb = new StringBuilder();
                    sb.Append("update [dbo].[tbDataIncidentDetail] set [tot_incident] = @tot_incident where [inc_detail_id] = @inc_detail_id");
                    _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                        if (sqlTrans != null) { command.Transaction = sqlTrans; }
                        command.Parameters.Add("@tot_incident", SqlDbType.Int).Value = _incidentDetail.tot_incident;
                        command.Parameters.Add("@inc_detail_id", SqlDbType.Int).Value = _incidentDetail.inc_detail_id;
                        return_incident_detail_id = SqlExtension.QueryScalar(command);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return return_incident_detail_id;
        }

        private int AddIncidentHeader(SqlConnection _conn, IncidentModel _incident, SqlTransaction sqlTrans = null) {
            int return_incident_id = 0;
            try
            {
                return_incident_id = GetIncidentHeaderId(_conn, _incident, sqlTrans);
                StringBuilder sb = new StringBuilder();
                string _sql = "";
                if (return_incident_id == 0)
                {
                    sb = new StringBuilder();
                    sb.Append("insert into [dbo].[tbDataIncident]([plant_id],[entry_date],[entry_month],[entry_year],[region],[head_count],[workable_days],[lost_hours]");
                    sb.Append(",[num_days_without_oshas],[datetime],[user_id]) ");
                    sb.Append("values(@plant_id,CONVERT(datetime, '" + _incident.entry_year.ToString() + "-" +
                        _incident.entry_month.ToString() + "-1'),@entry_month,@entry_year,@region,@head_count,@workable_days,@lost_hours");
                    sb.Append(",@num_days_without_oshas,getdate(),@user_id); SELECT CAST(scope_identity() AS int);");

                    _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, _conn))
                    {
                        if (sqlTrans != null) { command.Transaction = sqlTrans; }
                        command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _incident.incident_id;
                        command.Parameters.Add("@entry_month", SqlDbType.Int).Value = _incident.entry_month;
                        command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _incident.entry_year;
                        command.Parameters.Add("@region", SqlDbType.NVarChar).Value = _incident.region;
                        command.Parameters.Add("@head_count", SqlDbType.Int).Value = _incident.head_count;
                        command.Parameters.Add("@workable_days", SqlDbType.Int).Value = _incident.workable_days;
                        command.Parameters.Add("@lost_hours", SqlDbType.Float).Value = _incident.lost_hours;
                        command.Parameters.Add("@num_days_without_oshas", SqlDbType.Int).Value = _incident.num_days_without_oshas;
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = _incident.user_id;
                        return_incident_id = SqlExtension.QueryScalar(command);
                    }
                }
                else {
                    sb = new StringBuilder();
                    sb.Append("update [dbo].[tbDataIncident] set [region] = @region,[head_count] = @head_count,[workable_days] = @workable_days,[lost_hours] = @lost_hours");
                    sb.Append(",[num_days_without_oshas] = @num_days_without_oshas,[datetime] = getdate(),[user_id] = @user_id where incident_id = @incident_id");
                    _sql = sb.ToString();

                    using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                        if (sqlTrans != null) { command.Transaction = sqlTrans; }
                        command.Parameters.Add("@region", SqlDbType.NVarChar).Value = _incident.region;
                        command.Parameters.Add("@head_count", SqlDbType.Int).Value = _incident.head_count;
                        command.Parameters.Add("@workable_days", SqlDbType.Int).Value = _incident.workable_days;
                        command.Parameters.Add("@lost_hours", SqlDbType.Float).Value = _incident.lost_hours;
                        command.Parameters.Add("@num_days_without_oshas", SqlDbType.Int).Value = _incident.num_days_without_oshas;
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = _incident.user_id;
                        command.Parameters.Add("@incident_id", SqlDbType.Int).Value = _incident.incident_id;
                        SqlExtension.ExcuteNonQuery(command);
                    }

                    return_incident_id = _incident.incident_id;
                }
            }
            catch (Exception ex) {
                throw ex;
            }
            return return_incident_id;
        }

        private int GetIncidentHeaderId(SqlConnection _conn, IncidentModel _incident, SqlTransaction sqlTrans = null) {
            int return_incident_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select [incident_id] from [dbo].[tbDataIncident] where [plant_id] = @plant_id and [entry_month] = @entry_month and [entry_year] = @entry_year");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }

                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _incident.incident_id;
                    command.Parameters.Add("@entry_month", SqlDbType.Int).Value = _incident.entry_month;
                    command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _incident.entry_year;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        return_incident_id = dt.Rows[0]["incident_id"] == DBNull.Value ? 0 : (int)dt.Rows[0]["incident_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return return_incident_id;
        }
    }
}
