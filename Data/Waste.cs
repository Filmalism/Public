using DataLayer.Models;
using DataLayer.SqlLib;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Text;

namespace DataLayer.Data
{
    public class Waste
    {
        // ================== Waste destination type =========================================================
        public ResultMessage AddWasteDestination(string dbConn, WasteDestinationTypeModel _wasteDest) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                if (!IsWasteDestinationExist(connection, _wasteDest, sqlTrans))
                {
                    _wasteDest.dest_id = InsertWasteDestination(connection, _wasteDest, sqlTrans);
                    result.result = true;
                    result._obj = _wasteDest;
                }
                else {
                    result.result = false;
                    result.message = "Waste destination type is already exist.";
                }

                sqlTrans.Commit();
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

        public ResultMessage UpdateWasteDestination(string dbConn, WasteDestinationTypeModel _wasteDest) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                if (!IsWasteDestinationExist(connection, _wasteDest, sqlTrans))
                {
                    UpdateWasteDestination(connection, _wasteDest, sqlTrans);
                    result.result = true;
                }
                else {
                    result.result = false;
                    result.message = "Waste destination type is already exist.";
                }
                sqlTrans.Commit();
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

        public ResultMessage DeleteWasteDestination(string dbConn, int _waste_dest) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                DeleteWasteDestination(connection, _waste_dest, sqlTrans);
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

        public ResultMessage DeleteWasteDestinationBatch(string dbConn, List<int> _waste_dest_list) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                foreach (int _waste_dest in _waste_dest_list) {
                    DeleteWasteDestination(connection, _waste_dest, sqlTrans);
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

        public ResultMessage SearchWasteDestination(string dbConn, SearchWasteModel _search) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try {
                result._obj = SearchWasteDestinationType(connection, _search);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage GetWasteDestinationType(string dbConn, int _waste_dest) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = GetWasteDestinationType(connection, _waste_dest);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage GetActiveWasteDestination(string dbConn) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = GetActiveWasteDestination(connection);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        private bool IsWasteDestinationExist(SqlConnection _conn, WasteDestinationTypeModel _wasteDest, SqlTransaction sqlTrans = null) {
            bool isExist = false;
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select 1 from [dbo].[tbWasteDestinationType] where destination = @destination");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) 
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@destination", SqlDbType.VarChar).Value = _wasteDest.destination;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        isExist = true;
                    }
                }
            }
            catch (Exception ex) {
                throw ex;
            }
            return isExist;
        }

        private int InsertWasteDestination(SqlConnection _conn, WasteDestinationTypeModel _wasteDest, SqlTransaction sqlTrans = null) {
            int waste_destination_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("insert into [dbo].[tbWasteDestinationType](destination,active) values(@destination,@active); SELECT CAST(scope_identity() AS int);");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) 
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@destination", SqlDbType.VarChar).Value = _wasteDest.destination;
                    command.Parameters.Add("@active", SqlDbType.Bit).Value = _wasteDest.active;
                    waste_destination_id = SqlExtension.QueryScalar(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return waste_destination_id;
        }

        private void UpdateWasteDestination(SqlConnection _conn, WasteDestinationTypeModel _wasteDest, SqlTransaction sqlTrans = null) {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("update [dbo].[tbWasteDestinationType] set destination = @destination,active = @active where dest_id = @dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@destination", SqlDbType.VarChar).Value = _wasteDest.destination;
                    command.Parameters.Add("@active", SqlDbType.Bit).Value = _wasteDest.active;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteDest.dest_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void DeleteWasteDestination(SqlConnection _conn, int _wasteDest, SqlTransaction sqlTrans = null)
        {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [dbo].[tbWasteDestinationType] where dest_id = @dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteDest;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<WasteDestinationTypeModel> SearchWasteDestinationType(SqlConnection _conn, SearchWasteModel _search, SqlTransaction sqlTrans = null) {
            List<WasteDestinationTypeModel> _WasteDestinationTypeList = new List<WasteDestinationTypeModel>();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select dest_id,destination,active from [dbo].[tbWasteDestinationType] where destination like '%" + _search.search_text + "%' order by destination");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++) {
                        WasteDestinationTypeModel _dest = new WasteDestinationTypeModel();
                        _dest.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _dest.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _dest.active = dt.Rows[i]["active"] == DBNull.Value ? false : (bool)dt.Rows[i]["active"];
                        _WasteDestinationTypeList.Add(_dest);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _WasteDestinationTypeList;
        }

        private List<WasteDestinationTypeModel> GetActiveWasteDestination(SqlConnection _conn, SqlTransaction sqlTrans = null) {
            List<WasteDestinationTypeModel> _WasteDestinationTypeList = new List<WasteDestinationTypeModel>();
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select dest_id,destination,active from [dbo].[tbWasteDestinationType] where active = 1 order by destination");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        WasteDestinationTypeModel _dest = new WasteDestinationTypeModel();
                        _dest.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _dest.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _dest.active = dt.Rows[i]["active"] == DBNull.Value ? false : (bool)dt.Rows[i]["active"];
                        _WasteDestinationTypeList.Add(_dest);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _WasteDestinationTypeList;
        }

        private WasteDestinationTypeModel GetWasteDestinationType(SqlConnection _conn, int dest_type_id, SqlTransaction sqlTrans = null) {
            WasteDestinationTypeModel _wasteDestType = new WasteDestinationTypeModel();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select dest_id,destination,active from [dbo].[tbWasteDestinationType] where dest_id = @dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = dest_type_id;
                    DataTable dt = SqlExtension.QueryTable(command);

                    if (dt.Rows.Count > 0) {
                        _wasteDestType.dest_id = dt.Rows[0]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[0]["dest_id"];
                        _wasteDestType.destination = dt.Rows[0]["destination"] == DBNull.Value ? "" : (string)dt.Rows[0]["destination"];
                        _wasteDestType.active = dt.Rows[0]["active"] == DBNull.Value ? false : (bool)dt.Rows[0]["active"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _wasteDestType;
        }

        //=====================Waste Type ========================================================

        public ResultMessage AddWasteTypeByBatch(string dbConn, List<WasteTypeModel> _listWasteType)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                foreach (WasteTypeModel wt in _listWasteType) {
                    //WasteTypeModel _waste_type = wt;
                    if (!IsWasteTypeExistByWasteType(connection, wt, sqlTrans))
                    {

                        wt.waste_type_id = InsertWasteType(connection, wt, sqlTrans);

                    }
                    else {
                        wt.waste_type_id = GetWasteTypeId(connection, wt, sqlTrans);
                        UpdateWasteType(connection, wt, sqlTrans);
                    }
                }

                sqlTrans.Commit();
                result.result = true;
                result.message = "Waste destination type was save " + _listWasteType.Count + " rows.";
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

        public ResultMessage AddWasteType(string dbConn, WasteTypeModel _wasteType) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                if (!IsWasteTypeExist(connection, _wasteType, sqlTrans))
                {
                    _wasteType.waste_type_id = InsertWasteType(connection, _wasteType, sqlTrans);
                    result.result = true;
                    result._obj = _wasteType;
                }
                else {
                    result.result = false;
                    result.message = "Waste type is already exist.";
                }

                sqlTrans.Commit();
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

        public ResultMessage UpdateWasteType(string dbConn, WasteTypeModel _wasteType) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                if (!IsWasteTypeExist(connection, _wasteType, sqlTrans))
                {
                    UpdateWasteType(connection, _wasteType, sqlTrans);
                    result.result = true;
                }
                else
                {
                    result.result = false;
                    result.message = "Waste type is already exist.";
                }
                sqlTrans.Commit();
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

        public ResultMessage DeleteWasteType(string dbConn, int _waste_type) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                if (!IsWasteTypeUseInDataConsumption(connection, _waste_type, sqlTrans))
                {
                    DeleteWasteType(connection, _waste_type, sqlTrans);
                }
                else
                {
                    throw new Exception("Data waste type have using in waste data consumption.");
                }
                sqlTrans.Commit();
                result.result = true;
                result.message = "Data was deleted 1 record";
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

        public ResultMessage DeleteWasteTypeBatch(string dbConn, List<int> _waste_type_list) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                foreach (int _waste_type in _waste_type_list)
                {
                    if (!IsWasteTypeUseInDataConsumption(connection, _waste_type, sqlTrans))
                    {
                        DeleteWasteType(connection, _waste_type, sqlTrans);
                    }
                    else {
                        throw new Exception("Data waste type have using in waste data consumption."); 
                    }
                }
                sqlTrans.Commit();
                result.result = true;
                result.message = "Data was deleted " + _waste_type_list.Count + " record(s)";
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

        public ResultMessage SearchWasteType(string dbConn, SearchWasteModel _search) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = SearchWasteType(connection, _search);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage GetWasteType(string dbConn, int _waste_type) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = GetWasteType(connection, _waste_type);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage GetAllWasteType(string dbConn) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = GetAllWasteTypeList(connection);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage GetActiveWasteType(string dbConn) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = GetActiveWasteTypeList(connection);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        private bool IsWasteTypeUseInDataConsumption(SqlConnection _conn, int _wasteType_id, SqlTransaction sqlTrans = null) {
            bool isExist = false;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select 1 from [dbo].[tbWasteConsumption] where waste_type_id = @waste_type_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteType_id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        isExist = true;
                        //_wasteType.waste_type_id = dt.Rows[0]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[0]["waste_type_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isExist;
        }

        private bool IsWasteTypeExistByWasteType(SqlConnection _conn, WasteTypeModel _wasteType, SqlTransaction sqlTrans = null)
        {
            bool isExist = false;
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select waste_type_id from [dbo].[tbWasteType] where waste_type = @waste_type");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type", SqlDbType.VarChar).Value = _wasteType.waste_type;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        isExist = true;
                        //_wasteType.waste_type_id = dt.Rows[0]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[0]["waste_type_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isExist;
        }

        private bool IsWasteTypeExist(SqlConnection _conn, WasteTypeModel _wasteType, SqlTransaction sqlTrans = null) {
            bool isExist = false;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select 1 from [dbo].[tbWasteType] where waste_type = @waste_type and waste_type_id <> '" + _wasteType.waste_type_id + "'");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type", SqlDbType.VarChar).Value = _wasteType.waste_type;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        isExist = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isExist;
        }

        private int GetWasteTypeId(SqlConnection _conn, WasteTypeModel _wasteType, SqlTransaction sqlTrans = null) {
            int wasteTypeId = 0;
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select waste_type_id from [dbo].[tbWasteType] where waste_type = @waste_type");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type", SqlDbType.VarChar).Value = _wasteType.waste_type;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        wasteTypeId = (int)dt.Rows[0]["waste_type_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return wasteTypeId;
        }

        private int InsertWasteType(SqlConnection _conn, WasteTypeModel _wasteType, SqlTransaction sqlTrans = null) {
            int waste_type_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("insert into [dbo].[tbWasteType](waste_type,active) values(@waste_type,@active); SELECT CAST(scope_identity() AS int);");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type", SqlDbType.VarChar).Value = _wasteType.waste_type;
                    command.Parameters.Add("@active", SqlDbType.Bit).Value = _wasteType.active;
                    waste_type_id = SqlExtension.QueryScalar(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return waste_type_id;
        }

        private void UpdateWasteType(SqlConnection _conn, WasteTypeModel _wasteType, SqlTransaction sqlTrans = null) {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("update [dbo].[tbWasteType] set waste_type = @waste_type,active = @active where waste_type_id = @waste_type_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type", SqlDbType.VarChar).Value = _wasteType.waste_type;
                    command.Parameters.Add("@active", SqlDbType.Bit).Value = _wasteType.active;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteType.waste_type_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void DeleteWasteType(SqlConnection _conn, int _wasteType_id, SqlTransaction sqlTrans = null) 
        {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [dbo].[tbWasteType] where waste_type_id = @waste_type_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteType_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<WasteTypeModel> SearchWasteType(SqlConnection _conn, SearchWasteModel _search, SqlTransaction sqlTrans = null) 
        {
            List<WasteTypeModel> _wasteTypeList = new List<WasteTypeModel>();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_type_id,tb1.waste_type,tb1.active as type_active ");
                sb.Append("from[dbo].[tbWasteType] tb1  where 1=1 ");
                
                if (!string.IsNullOrEmpty(_search.search_text)) {
                    sb.Append(" and tb1.waste_type like '%" + _search.search_text + "%'");
                }

                sb.Append(" order by tb1.waste_type");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++) {
                        WasteTypeModel _waste = new WasteTypeModel();
                        _waste.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _waste.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _waste.active = dt.Rows[i]["type_active"] == DBNull.Value ? false : (bool)dt.Rows[i]["type_active"];
                        _wasteTypeList.Add(_waste);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _wasteTypeList;
        }

        private WasteTypeModel GetWasteType(SqlConnection _conn, int waste_type_id, SqlTransaction sqlTrans = null)
        {
            WasteTypeModel _wasteType = new WasteTypeModel();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_type_id,tb1.waste_type,tb1.active as type_active ");
                sb.Append("from [dbo].[tbWasteType] tb1 ");
                sb.Append(" where 1=1 ");
                sb.Append(" and  tb1.waste_type_id = @waste_type_id");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) 
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = waste_type_id;

                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        _wasteType.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _wasteType.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _wasteType.active = dt.Rows[i]["type_active"] == DBNull.Value ? false : (bool)dt.Rows[i]["type_active"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _wasteType;
        }

        private List<WasteTypeModel> GetActiveWasteTypeList(SqlConnection _conn, SqlTransaction sqlTrans = null) {
            List<WasteTypeModel> _wasteTypeList = new List<WasteTypeModel>();
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_type_id,tb1.waste_type,tb1.active as type_active ");
                sb.Append("from[dbo].[tbWasteType] tb1  where tb1.active = 1 ");
                sb.Append(" order by tb1.waste_type");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        WasteTypeModel _waste = new WasteTypeModel();
                        _waste.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _waste.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _waste.active = dt.Rows[i]["type_active"] == DBNull.Value ? false : (bool)dt.Rows[i]["type_active"];
                        _wasteTypeList.Add(_waste);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _wasteTypeList;
        }

        private List<WasteTypeModel> GetAllWasteTypeList(SqlConnection _conn, SqlTransaction sqlTrans = null)
        {
            List<WasteTypeModel> _wasteTypeList = new List<WasteTypeModel>();
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_type_id,tb1.waste_type,tb1.active as type_active ");
                sb.Append("from[dbo].[tbWasteType] tb1  where 1 = 1 ");
                sb.Append(" order by tb1.waste_type");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        WasteTypeModel _waste = new WasteTypeModel();
                        _waste.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _waste.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _waste.active = dt.Rows[i]["type_active"] == DBNull.Value ? false : (bool)dt.Rows[i]["type_active"];
                        _wasteTypeList.Add(_waste);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _wasteTypeList;
        }

        //================= Waste Consumption ==========================

        public ResultMessage AddWasteConsumption(string dbConn, WasteConsumeModel _wasteConsume) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                if (!IsWasteConsumptionExist(connection, _wasteConsume, sqlTrans))
                {
                    _wasteConsume.waste_consume_id = InsertWasteConsumption(connection, _wasteConsume, sqlTrans);
                    result.result = true;
                    result._obj = _wasteConsume;
                }
                else
                {
                    result.result = false;
                    result.message = "Waste consume is already exist.";
                }

                sqlTrans.Commit();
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

        public ResultMessage AddWasteConsumptionByBatch(string dbConn, List<WasteConsumeModel> _listWasteConsume) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                foreach (WasteConsumeModel wc in _listWasteConsume) {
                    if (!IsWasteConsumptionExist(connection, wc, sqlTrans))
                    {
                        wc.waste_consume_id = InsertWasteConsumption(connection, wc, sqlTrans);
                    }
                    else {
                        wc.waste_consume_id = GetWasteConsumptionId(connection, wc, sqlTrans);
                        UpdateWasteConsumption(connection, wc, sqlTrans);
                    }
                }

                sqlTrans.Commit();
                result.result = true;
                result.message = "Waste consumption was save " + _listWasteConsume.Count + " rows.";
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

        public ResultMessage UpdateWasteConsumption(string dbConn, WasteConsumeModel _wasteConsume) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                UpdateWasteConsumption(connection, _wasteConsume, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        public ResultMessage DeleteWasteConsumption(string dbConn, int _wasteConsume_id) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                DeleteWasteConsumption(connection, _wasteConsume_id, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        public ResultMessage DeleteWasteConsumptionByBatch(string dbConn, List<int> _list_wasteConsume_id) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                foreach (int _waste_id in _list_wasteConsume_id) {
                    DeleteWasteConsumption(connection, _waste_id, sqlTrans);
                }
                result.result = true;
                result.message = "Delete success with (" + _list_wasteConsume_id.Count.ToString() + ") records.";
                sqlTrans.Commit();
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

        public ResultMessage SearchWasteConsumption(string dbConn, int _plant_id, int entry_year = 0, int entry_month = 0) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                result._obj = GetWasteConsumptionByPlant(connection, _plant_id, entry_year, entry_month, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        public ResultMessage GetWasteConsumptionById(string dbConn, int _waste_cons_id) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                result._obj = GetWasteConsumptionById(connection, _waste_cons_id, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        private bool IsWasteConsumptionExist(SqlConnection _conn, WasteConsumeModel _wasteConsume, SqlTransaction sqlTrans = null) {
            bool isExist = false;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select 1 from [dbo].[tbWasteConsumption] where plant_id = @plant_id and entry_month = @entry_month and entry_year = @entry_year and waste_type_id = @waste_type_id and dest_id = @dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteConsume.plant.plant_id;
                    command.Parameters.Add("@entry_month", SqlDbType.Int).Value = _wasteConsume.entry_month;
                    command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _wasteConsume.entry_year;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteConsume.waste_type.waste_type_id;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteConsume.waste_destination.dest_id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        isExist = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isExist;
        }

        private int GetWasteConsumptionId(SqlConnection _conn, WasteConsumeModel _wasteConsume, SqlTransaction sqlTrans = null) {
            int _waste_consumption_id = 0;
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select waste_cons_id from [dbo].[tbWasteConsumption] where plant_id = @plant_id and entry_month = @entry_month and entry_year = @entry_year and waste_type_id = @waste_type_id and dest_id = @dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteConsume.plant.plant_id;
                    command.Parameters.Add("@entry_month", SqlDbType.Int).Value = _wasteConsume.entry_month;
                    command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _wasteConsume.entry_year;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteConsume.waste_type.waste_type_id;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteConsume.waste_destination.dest_id;
                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        _waste_consumption_id = (int)dt.Rows[0]["waste_cons_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _waste_consumption_id;
        }

        private int InsertWasteConsumption(SqlConnection _conn, WasteConsumeModel _wasteConsume, SqlTransaction sqlTrans = null) 
        {
            int waste_consumption_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("insert into [dbo].[tbWasteConsumption](plant_id,entry_month,entry_year,waste_type_id,waste_value,unit_waste,user_name,user_date,dest_id) ");
                sb.Append("values(@plant_id,@entry_month,@entry_year,@waste_type_id,@waste_value,@unit_waste,@user_name,getdate(),@dest_id); SELECT CAST(scope_identity() AS int);");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteConsume.plant.plant_id;
                    command.Parameters.Add("@entry_month", SqlDbType.Int).Value = _wasteConsume.entry_month;
                    command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _wasteConsume.entry_year;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteConsume.waste_type.waste_type_id;
                    command.Parameters.Add("@waste_value", SqlDbType.Float).Value = _wasteConsume.waste_value;
                    command.Parameters.Add("@unit_waste", SqlDbType.VarChar).Value = _wasteConsume.waste_unit;
                    command.Parameters.Add("@user_name", SqlDbType.VarChar).Value = _wasteConsume.user_name;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteConsume.waste_destination.dest_id;
                    waste_consumption_id = SqlExtension.QueryScalar(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return waste_consumption_id;
        }

        private void UpdateWasteConsumption(SqlConnection _conn, WasteConsumeModel _wasteConsume, SqlTransaction sqlTrans = null)
        {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("update [dbo].[tbWasteConsumption] set waste_value = @waste_value,unit_waste = @unit_waste,user_name = @user_name,user_date = getdate(),dest_id = @dest_id where waste_cons_id = @waste_cons_id;");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) 
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_value", SqlDbType.Float).Value = _wasteConsume.waste_value;
                    command.Parameters.Add("@unit_waste", SqlDbType.VarChar).Value = _wasteConsume.waste_unit;
                    command.Parameters.Add("@user_name", SqlDbType.VarChar).Value = _wasteConsume.user_name;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteConsume.waste_destination.dest_id;
                    command.Parameters.Add("@waste_cons_id", SqlDbType.Int).Value = _wasteConsume.waste_consume_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void DeleteWasteConsumption(SqlConnection _conn, int _wasteCons_id, SqlTransaction sqlTrans = null) {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [dbo].[tbWasteConsumption] where waste_cons_id = @waste_cons_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_cons_id", SqlDbType.Int).Value = _wasteCons_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void DeleteWasteConsumptionByPlant(SqlConnection _conn, int _plant_id, int entry_year = 0, int entry_month = 0, SqlTransaction sqlTrans = null) {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [dbo].[tbWasteConsumption] where plant_id = @plant_id ");
                if (entry_year > 0) {
                    sb.Append(" and entry_year = '" + entry_year + "'");
                }
                if (entry_month > 0) {
                    sb.Append(" and entry_month = '" + entry_month + "'");
                }

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _plant_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<WasteConsumeModel> GetWasteConsumptionByPlant(SqlConnection _conn, int _plant_id, int entry_year = 0, int entry_month = 0, SqlTransaction sqlTrans = null) {
            List<WasteConsumeModel> _listWasteConsumption = new List<WasteConsumeModel>();
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_cons_id,tb1.plant_id,tb4.name as plant_name,tb4.region,tb1.entry_month,tb1.entry_year,tb1.waste_type_id,tb1.waste_value,tb1.unit_waste ");
                sb.Append(",tb2.waste_type,tb1.dest_id,tb3.destination ");
                sb.Append(" from[dbo].[tbWasteConsumption] tb1 ");
                sb.Append(" left join[dbo].[tbWasteType] tb2 on tb2.waste_type_id = tb1.waste_type_id ");
                sb.Append(" left join[dbo].[tbWasteDestinationType] tb3 on tb3.dest_id = tb1.dest_id ");
                sb.Append(" left join[dbo].[tbPlant] tb4 on tb4.plant_id = tb1.plant_id ");
                sb.Append(" where 1 = 1 ");

                if (_plant_id > 0) {
                    sb.Append(" and tb1.plant_id = '" + _plant_id.ToString() + "'");
                }

                if (entry_year > 0) {
                    sb.Append(" and tb1.entry_year = '" + entry_year.ToString() + "'");
                }
                if (entry_month > 0) {
                    sb.Append(" and tb1.entry_month = '" + entry_month.ToString() + "'");
                }
                sb.Append(" order by tb1.plant_id,tb1.entry_year,tb1.entry_month,tb2.waste_type");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++) {
                        WasteConsumeModel _wasteConsume = new WasteConsumeModel();
                        _wasteConsume.waste_consume_id = dt.Rows[i]["waste_cons_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_cons_id"];
                        _wasteConsume.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                        _wasteConsume.entry_month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                        _wasteConsume.plant = new PlantModel();
                        _wasteConsume.plant.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _wasteConsume.plant.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _wasteConsume.plant.name = dt.Rows[i]["plant_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant_name"];
                        _wasteConsume.waste_type = new WasteTypeModel();
                        _wasteConsume.waste_type.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _wasteConsume.waste_type.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _wasteConsume.waste_unit = dt.Rows[i]["unit_waste"] == DBNull.Value ? "" : (string)dt.Rows[i]["unit_waste"];
                        _wasteConsume.waste_value = dt.Rows[i]["waste_value"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value"];
                        _wasteConsume.waste_destination = new WasteDestinationTypeModel();
                        _wasteConsume.waste_destination.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _wasteConsume.waste_destination.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _wasteConsume.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _wasteConsume.plant_region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _listWasteConsumption.Add(_wasteConsume);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listWasteConsumption;
        }

        private WasteConsumeModel GetWasteConsumptionById(SqlConnection _conn, int _waste_consume_id, SqlTransaction sqlTrans = null)
        {
            WasteConsumeModel _waste_consume = new WasteConsumeModel();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_cons_id,tb1.plant_id,tb4.name as plant_name,tb4.region,tb1.entry_month,tb1.entry_year,tb1.waste_type_id,tb1.waste_value,tb1.unit_waste ");
                sb.Append(",tb2.waste_type,tb1.dest_id,tb3.destination ");
                sb.Append(" from[dbo].[tbWasteConsumption] tb1 ");
                sb.Append(" left join[dbo].[tbWasteType] tb2 on tb2.waste_type_id = tb1.waste_type_id ");
                sb.Append(" left join[dbo].[tbWasteDestinationType] tb3 on tb3.dest_id = tb1.dest_id ");
                sb.Append(" left join[dbo].[tbPlant] tb4 on tb4.plant_id = tb1.plant_id ");
                sb.Append(" where tb1.waste_cons_id = @waste_cons_id ");
                sb.Append(" order by tb1.plant_id,tb1.entry_year,tb1.entry_month,tb2.waste_type");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_cons_id", SqlDbType.Int).Value = _waste_consume_id;

                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        _waste_consume.waste_consume_id = dt.Rows[i]["waste_cons_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_cons_id"];
                        _waste_consume.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                        _waste_consume.entry_month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                        _waste_consume.plant = new PlantModel();
                        _waste_consume.plant.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _waste_consume.plant.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _waste_consume.plant.name = dt.Rows[i]["plant_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant_name"];
                        _waste_consume.waste_type = new WasteTypeModel();
                        _waste_consume.waste_type.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _waste_consume.waste_type.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _waste_consume.waste_unit = dt.Rows[i]["unit_waste"] == DBNull.Value ? "" : (string)dt.Rows[i]["unit_waste"];
                        _waste_consume.waste_value = dt.Rows[i]["waste_value"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value"];
                        _waste_consume.waste_destination = new WasteDestinationTypeModel();
                        _waste_consume.waste_destination.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _waste_consume.waste_destination.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _waste_consume;
        }

        private List<WasteDataSheetModel> GetWasteDataSheet(List<WasteConsumeModel> _listWasteConsume) {
            List<WasteDataSheetModel> _listWasteDataSheet = new List<WasteDataSheetModel>();
            try
            {
                var result_group_row = from c in _listWasteConsume
                                       group c by
                                       new
                                       {
                                           c.plant,
                                           c.entry_year,
                                           c.entry_month
                                       } into gcw
                                       select new WasteConsumeModel()
                                       {
                                           plant = gcw.Key.plant,
                                           entry_year = gcw.Key.entry_year,
                                           entry_month = gcw.Key.entry_month
                                       };

                foreach (var g in result_group_row) {
                    List<WasteConsumeModel> _waste = _listWasteConsume.Where(e => e.plant.plant_id == g.plant.plant_id && e.entry_year == g.entry_year && e.entry_month == g.entry_month).OrderBy(e => e.waste_type.waste_type).ToList();
                    WasteDataSheetModel _dsHead = new WasteDataSheetModel();
                    _dsHead.plant = g.plant;
                    _dsHead.entry_month = g.entry_month;
                    _dsHead.entry_year = g.entry_year;
                    _dsHead.waste_detail = new Dictionary<string, WasteTypeDataSheetModel>();
                    foreach (WasteConsumeModel _wasteCons in _waste) {
                        string _wastType = _wasteCons.waste_type.waste_type;
                        WasteTypeDataSheetModel _dsDetail = new WasteTypeDataSheetModel();
                        _dsDetail.waste_type = _wasteCons.waste_type.waste_type;
                        _dsDetail.waste_unit = _wasteCons.waste_unit;
                        _dsDetail.waste_value = _wasteCons.waste_value;
                        //_dsDetail.destination = _wasteCons.waste_type.waste_destination.destination;
                        _dsHead.waste_detail.Add(_wastType, _dsDetail);
                    }
                }
                
            }
            catch (Exception ex) {
                throw ex;
            }
            return _listWasteDataSheet;
        }

        //=============== Waste Plant destination ========================
        public ResultMessage AddPlantWasteDestinationByBatch(string dbConn, List<WastePlantDestination> _listWasteDestination) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                foreach (WastePlantDestination wt in _listWasteDestination)
                {

                    if (!IsPlantWasteDestinationExist(connection, wt, sqlTrans))
                    {
                        wt.plant_dest_id = InsertPlantDestination(connection, wt, sqlTrans);
                    }
                    else {
                        UpdatePlantDestination(connection, wt, sqlTrans);
                    }
                }

                sqlTrans.Commit();
                result.result = true;
                result.message = "Plant waste destination type was save " + _listWasteDestination.Count + " rows.";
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

        public ResultMessage AddPlantWasteDestination(string dbConn, WastePlantDestination _plantWasteDestination) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                if (!IsPlantWasteDestinationExist(connection, _plantWasteDestination, sqlTrans))
                {
                    _plantWasteDestination.plant_dest_id = InsertPlantDestination(connection, _plantWasteDestination, sqlTrans);
                    result.result = true;
                    result._obj = _plantWasteDestination;
                }
                else {
                    result.result = false;
                    result.message = "Plant waste destination is already exist.";
                }

                sqlTrans.Commit();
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

        public ResultMessage UpdatePlantWasteDestination(string dbConn, WastePlantDestination _plantWasteDestination) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                UpdatePlantDestination(connection, _plantWasteDestination, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        public ResultMessage DeletePlantWasteDestination(string dbConn, int _plant_waste_destination_id) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                DeletePlantDestination(connection, _plant_waste_destination_id, sqlTrans);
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

        public ResultMessage DeletePlantWasteDestinationByBatch(string dbConn, List<int> _list_plant_waste_dest)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                foreach (int _id in _list_plant_waste_dest) {
                    DeletePlantDestination(connection, _id, sqlTrans);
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

        public ResultMessage SearchPlantWasteDestination(string dbConn, SearchWasteModel _search) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = SearchWastePlantDestinaion(connection, _search);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage GetPlantWasteDestination(string dbConn, int _plant_waste_destination_id)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = GetWastePlantDestination(connection, _plant_waste_destination_id);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        private bool IsPlantWasteDestinationExist(SqlConnection _conn, WastePlantDestination _wasteDestination, SqlTransaction sqlTrans = null) {
            bool isExist = false;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select 1 from [dbo].[tbWastePlantDestination] where plant_id = @plant_id and waste_type_id = @waste_type_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteDestination.plant.plant_id;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteDestination.waste_type.waste_type_id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        isExist = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isExist;
        }

        private int GetPlantWasteDestinationId(SqlConnection _conn, WastePlantDestination _wasteDestination, SqlTransaction sqlTrans = null) {
            int plant_dest_id = 0;
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select waste_plant_dest_id from [dbo].[tbWastePlantDestination] where plant_id = @plant_id and waste_type_id = @waste_type_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteDestination.plant.plant_id;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteDestination.waste_type.waste_type_id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        plant_dest_id = (int)dt.Rows[0]["waste_plant_dest_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return plant_dest_id;
        }

        private int InsertPlantDestination(SqlConnection _conn, WastePlantDestination _wasteDestination, SqlTransaction sqlTrans = null)
        {
            int plat_destination_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("insert into [dbo].[tbWastePlantDestination](plant_id,waste_type_id,dest_id,active) values(@plant_id,@waste_type_id,@dest_id,@active); SELECT CAST(scope_identity() AS int);");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteDestination.plant.plant_id;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _wasteDestination.waste_type.waste_type_id;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteDestination.destination.dest_id;
                    command.Parameters.Add("@active", SqlDbType.Bit).Value = _wasteDestination.active;
                    plat_destination_id = SqlExtension.QueryScalar(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return plat_destination_id;
        }

        private void UpdatePlantDestination(SqlConnection _conn, WastePlantDestination _wasteDestination, SqlTransaction sqlTrans = null) {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("update [dbo].[tbWastePlantDestination] set dest_id = @dest_id,active = @active where waste_plant_dest_id = @waste_plant_dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteDestination.destination.dest_id;
                    command.Parameters.Add("@active", SqlDbType.Bit).Value = _wasteDestination.active;
                    command.Parameters.Add("@waste_plant_dest_id", SqlDbType.Int).Value = _wasteDestination.plant_dest_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void DeletePlantDestination(SqlConnection _conn, int _wasteDestination_id, SqlTransaction sqlTrans = null) {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [dbo].[tbWastePlantDestination] where waste_plant_dest_id = @waste_plant_dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_plant_dest_id", SqlDbType.Int).Value = _wasteDestination_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<WastePlantDestination> SearchWastePlantDestinaion(SqlConnection _conn, SearchWasteModel _search, SqlTransaction sqlTrans = null) {
            List<WastePlantDestination> _listWastePlantDestination = new List<WastePlantDestination>();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_plant_dest_id,tb1.plant_id,tb4.name,tb4.region,tb1.waste_type_id,tb2.waste_type,tb1.dest_id,tb3.destination,tb1.active ");
                sb.Append("from [dbo].[tbWastePlantDestination] tb1 ");
                sb.Append("left join [dbo].[tbWasteType] tb2 on tb2.waste_type_id = tb1.waste_type_id ");
                sb.Append("left join [dbo].[tbWasteDestinationType] tb3 on tb3.dest_id = tb1.dest_id ");
                sb.Append("left join [dbo].[tbPlant] tb4 on tb4.plant_id = tb1.plant_id where 1=1 ");

                if (_search.plant_id > 0) {
                    sb.Append(" and tb1.plant_id = '" + _search.plant_id + "' ");
                }

                if (_search.waste_type_id > 0) {
                    sb.Append(" and tb1.waste_type_id = '" + _search.waste_type_id + "' ");
                }

                sb.Append(" order by tb4.name,tb2.waste_type");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn)) 
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        WastePlantDestination _plantDest = new WastePlantDestination();
                        _plantDest.plant_dest_id = dt.Rows[i]["waste_plant_dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_plant_dest_id"];
                        _plantDest.plant = new PlantModel();
                        _plantDest.plant.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _plantDest.plant.name = dt.Rows[i]["name"] == DBNull.Value ? "" : (string)dt.Rows[i]["name"];
                        _plantDest.plant.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _plantDest.waste_type = new WasteTypeModel();
                        _plantDest.waste_type.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _plantDest.waste_type.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _plantDest.destination = new WasteDestinationTypeModel();
                        _plantDest.destination.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _plantDest.destination.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _plantDest.active = dt.Rows[i]["active"] == DBNull.Value ? false : (bool)dt.Rows[i]["active"];
                        _listWastePlantDestination.Add(_plantDest);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listWastePlantDestination;
        }

        private WastePlantDestination GetWastePlantDestination(SqlConnection _conn, int _plant_dest_id, SqlTransaction sqlTrans = null)
        {
            WastePlantDestination _plant_destination = new WastePlantDestination();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_plant_dest_id,tb1.plant_id,tb4.name,tb4.region,tb1.waste_type_id,tb2.waste_type,tb1.dest_id,tb3.destination,tb1.active ");
                sb.Append("from [dbo].[tbWastePlantDestination] tb1 ");
                sb.Append("left join [dbo].[tbWasteType] tb2 on tb2.waste_type_id = tb1.waste_type_id ");
                sb.Append("left join [dbo].[tbWasteDestinationType] tb3 on tb3.dest_id = tb1.dest_id ");
                sb.Append("left join [dbo].[tbPlant] tb4 on tb4.plant_id = tb1.plant_id where 1=1 ");
                sb.Append(" and tb1.waste_plant_dest_id = @waste_plant_dest_id ");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_plant_dest_id", SqlDbType.Int).Value = _plant_dest_id;
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        _plant_destination.plant_dest_id = dt.Rows[i]["waste_plant_dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_plant_dest_id"];
                        _plant_destination.plant = new PlantModel();
                        _plant_destination.plant.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _plant_destination.plant.name = dt.Rows[i]["name"] == DBNull.Value ? "" : (string)dt.Rows[i]["name"];
                        _plant_destination.plant.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _plant_destination.waste_type = new WasteTypeModel();
                        _plant_destination.waste_type.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _plant_destination.waste_type.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _plant_destination.destination = new WasteDestinationTypeModel();
                        _plant_destination.destination.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _plant_destination.destination.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _plant_destination.active = dt.Rows[i]["active"] == DBNull.Value ? false : (bool)dt.Rows[i]["active"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _plant_destination;
        }

        private WastePlantDestination GetWastePlantDestByPlantWaste(SqlConnection _conn, int _plant_id, int _waste_type_id, SqlTransaction sqlTrans = null) 
        {
            WastePlantDestination _plant_destination = new WastePlantDestination();
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_plant_dest_id,tb1.plant_id,tb4.name,tb4.region,tb1.waste_type_id,tb2.waste_type,tb1.dest_id,tb3.destination,tb1.active ");
                sb.Append("from [dbo].[tbWastePlantDestination] tb1 ");
                sb.Append("left join [dbo].[tbWasteType] tb2 on tb2.waste_type_id = tb1.waste_type_id ");
                sb.Append("left join [dbo].[tbWasteDestinationType] tb3 on tb3.dest_id = tb1.dest_id ");
                sb.Append("left join [dbo].[tbPlant] tb4 on tb4.plant_id = tb1.plant_id where 1=1 ");
                sb.Append(" and tb1.plant_id = @plant_id and tb1.waste_type_id = @waste_type_id ");

                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _plant_id;
                    command.Parameters.Add("@waste_type_id", SqlDbType.Int).Value = _waste_type_id;
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        _plant_destination.plant_dest_id = dt.Rows[i]["waste_plant_dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_plant_dest_id"];
                        _plant_destination.plant = new PlantModel();
                        _plant_destination.plant.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _plant_destination.plant.name = dt.Rows[i]["name"] == DBNull.Value ? "" : (string)dt.Rows[i]["name"];
                        _plant_destination.plant.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _plant_destination.waste_type = new WasteTypeModel();
                        _plant_destination.waste_type.waste_type_id = dt.Rows[i]["waste_type_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_type_id"];
                        _plant_destination.waste_type.waste_type = dt.Rows[i]["waste_type"] == DBNull.Value ? "" : (string)dt.Rows[i]["waste_type"];
                        _plant_destination.destination = new WasteDestinationTypeModel();
                        _plant_destination.destination.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _plant_destination.destination.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _plant_destination.active = dt.Rows[i]["active"] == DBNull.Value ? false : (bool)dt.Rows[i]["active"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _plant_destination;
        }

        // =============== Waste Target =======================//

        public ResultMessage AddWasteTarget(string dbConn, WasteTargetModel _wasteTarget) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try {
                if (!IsWasteTargetExist(connection, _wasteTarget, sqlTrans))
                {
                    _wasteTarget.waste_target_id = InsertWasteTarget(connection, _wasteTarget, sqlTrans);
                    result.result = true;
                    result._obj = _wasteTarget;
                }
                else
                {
                    result.result = false;
                    result.message = "Waste target is already exist.";
                }

                sqlTrans.Commit();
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

        public ResultMessage AddWasteTargetByBatch(string dbConn, List<WasteTargetModel> _listWasteTarget)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                foreach (WasteTargetModel wc in _listWasteTarget)
                {
                    if (!IsWasteTargetExist(connection, wc, sqlTrans))
                    {
                        wc.waste_target_id = InsertWasteTarget(connection, wc, sqlTrans);
                    }
                    else
                    {
                        wc.waste_target_id = GetWasteTargetId(connection, wc, sqlTrans);
                        UpdateWasteTarget(connection, wc, sqlTrans);
                    }
                }

                sqlTrans.Commit();
                result.result = true;
                result.message = "Waste target was save " + _listWasteTarget.Count + " rows.";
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

        public ResultMessage UpdateWasteTarget(string dbConn, WasteTargetModel _wasteTarget)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                UpdateWasteTarget(connection, _wasteTarget, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        public ResultMessage DeleteWasteTarget(string dbConn, int _wasteTarget_id)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                DeleteWasteTarget(connection, _wasteTarget_id, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        public ResultMessage DeleteWasteTargetByBatch(string dbConn, List<int> _list_wasteTarget_id)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                foreach (int _waste_id in _list_wasteTarget_id)
                {
                    DeleteWasteTarget(connection, _waste_id, sqlTrans);
                }
                result.result = true;
                result.message = "Delete success.";
                sqlTrans.Commit();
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

        public ResultMessage SearchWasteTarget(string dbConn, int _plant_id, int entry_year = 0)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                result._obj = SearchWasteTarget(connection, _plant_id, entry_year, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        public ResultMessage GetWasteTargetById(string dbConn, int _waste_target_id)
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            SqlTransaction sqlTrans = connection.BeginTransaction();
            try
            {
                result._obj = GetWasteTargetById(connection, _waste_target_id, sqlTrans);
                result.result = true;
                sqlTrans.Commit();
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

        private bool IsWasteTargetExist(SqlConnection _conn, WasteTargetModel _wasteTarget, SqlTransaction sqlTrans = null) {
            bool isExist = false;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select 1 from [dbo].[tbWasteTarget] where plant_id = @plant_id and entry_year = @entry_year and dest_id = @dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteTarget.plant_id;
                    command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _wasteTarget.entry_year;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteTarget.dest_id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        isExist = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isExist;
        }

        private int GetWasteTargetId(SqlConnection _conn, WasteTargetModel _wasteTarget, SqlTransaction sqlTrans = null) {
            int waste_target_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select waste_target_id from [dbo].[tbWasteTarget] where plant_id = @plant_id and entry_year = @entry_year and dest_id = @dest_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteTarget.plant_id;
                    command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _wasteTarget.entry_year;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteTarget.dest_id;

                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        waste_target_id = (int)dt.Rows[0]["waste_target_id"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return waste_target_id;
        }

        private int InsertWasteTarget(SqlConnection _conn, WasteTargetModel _wasteTarget, SqlTransaction sqlTrans = null) {
            int waste_target_id = 0;
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("insert into [dbo].[tbWasteTarget]([plant_id],[entry_year],[dest_id],[waste_value],[unit_waste],[user_name],[user_date]) ");
                sb.Append(" values(@plant_id,@entry_year,@dest_id,@waste_value,@unit_waste,@user_name,getdate()); SELECT CAST(scope_identity() AS int);");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@plant_id", SqlDbType.Int).Value = _wasteTarget.plant_id;
                    command.Parameters.Add("@entry_year", SqlDbType.Int).Value = _wasteTarget.entry_year;
                    command.Parameters.Add("@dest_id", SqlDbType.Int).Value = _wasteTarget.dest_id;
                    command.Parameters.Add("@waste_value", SqlDbType.Float).Value = _wasteTarget.waste_value;
                    command.Parameters.Add("@unit_waste", SqlDbType.VarChar).Value = _wasteTarget.waste_unit;
                    command.Parameters.Add("@user_name", SqlDbType.VarChar).Value = _wasteTarget.user_name;

                    waste_target_id = SqlExtension.QueryScalar(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return waste_target_id;
        }

        private void UpdateWasteTarget(SqlConnection _conn, WasteTargetModel _wasteTarget, SqlTransaction sqlTrans = null) {
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("update [dbo].[tbWasteTarget] set [waste_value] = @waste_value,[unit_waste] = @unit_waste,[user_name] = @user_name,[user_date] = getdate() where waste_target_id = @waste_target_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_value", SqlDbType.Float).Value = _wasteTarget.waste_value;
                    command.Parameters.Add("@unit_waste", SqlDbType.VarChar).Value = _wasteTarget.waste_unit;
                    command.Parameters.Add("@user_name", SqlDbType.VarChar).Value = _wasteTarget.user_name;
                    command.Parameters.Add("@waste_target_id", SqlDbType.Int).Value = _wasteTarget.waste_target_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void DeleteWasteTarget(SqlConnection _conn, int _waste_target_id, SqlTransaction sqlTrans = null) {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("delete from [dbo].[tbWasteTarget] where waste_target_id = @waste_target_id");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_target_id", SqlDbType.Int).Value = _waste_target_id;

                    SqlExtension.ExcuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<WasteTargetModel> SearchWasteTarget(SqlConnection _conn, int _plant_id, int entry_year = 0, SqlTransaction sqlTrans = null)
        {
            List<WasteTargetModel> _listWasteTarget = new List<WasteTargetModel>();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_target_id,tb1.plant_id,tb2.name as plant,tb2.region,tb1.entry_year,tb1.dest_id,tb3.destination,tb1.waste_value,tb1.unit_waste,tb1.user_name,tb1.user_date ");
                sb.Append(" from [dbo].[tbWasteTarget] tb1 ");
                sb.Append(" left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id  ");
                sb.Append(" left join [dbo].[tbWasteDestinationType] tb3 on tb3.dest_id = tb1.dest_id where 1=1 ");

                if (_plant_id > 0)
                {
                    sb.Append(" and tb1.plant_id = '" + _plant_id.ToString() + "'");
                }

                if (entry_year > 0)
                {
                    sb.Append(" and tb1.entry_year = '" + entry_year.ToString() + "'");
                }

                sb.Append(" order by tb2.name,tb1.entry_year,tb3.destination");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        WasteTargetModel _target = new WasteTargetModel();
                        _target.waste_target_id = dt.Rows[i]["waste_target_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_target_id"];
                        _target.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _target.plant = dt.Rows[i]["plant"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant"];
                        _target.plant_region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _target.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                        _target.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _target.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _target.waste_value = dt.Rows[i]["waste_value"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value"];
                        _target.waste_unit = dt.Rows[i]["unit_waste"] == DBNull.Value ? "" : (string)dt.Rows[i]["unit_waste"];
                        _target.user_name = dt.Rows[i]["user_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["user_name"];
                        //_target.user_date = dt.Rows[i]["user_date"] == DBNull.Value ? null : (DateTime)dt.Rows[i]["user_date"];
                        _listWasteTarget.Add(_target);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listWasteTarget;
        }

        private WasteTargetModel GetWasteTargetById(SqlConnection _conn, int _waste_target_id, SqlTransaction sqlTrans = null) {
            WasteTargetModel _waste_target = new WasteTargetModel();
            try {
                StringBuilder sb = new StringBuilder();
                sb.Append("select tb1.waste_target_id,tb1.plant_id,tb2.name as plant,tb2.region,tb1.entry_year,tb1.dest_id,tb3.destination,tb1.waste_value,tb1.unit_waste,tb1.user_name,tb1.user_date ");
                sb.Append(" from [dbo].[tbWasteTarget] tb1 ");
                sb.Append(" left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id  ");
                sb.Append(" left join [dbo].[tbWasteDestinationType] tb3 on tb3.dest_id = tb1.dest_id where tb1.waste_target_id = @waste_target_id ");
                sb.Append(" order by tb2.name,tb1.entry_year,tb3.destination");
                string _sql = sb.ToString();
                using (SqlCommand command = new SqlCommand(_sql, _conn))
                {
                    if (sqlTrans != null) { command.Transaction = sqlTrans; }
                    command.Parameters.Add("@waste_target_id", SqlDbType.Int).Value = _waste_target_id;
                    DataTable dt = SqlExtension.QueryTable(command);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        _waste_target.waste_target_id = dt.Rows[i]["waste_target_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["waste_target_id"];
                        _waste_target.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _waste_target.plant = dt.Rows[i]["plant"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant"];
                        _waste_target.plant_region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _waste_target.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                        _waste_target.dest_id = dt.Rows[i]["dest_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["dest_id"];
                        _waste_target.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _waste_target.waste_value = dt.Rows[i]["waste_value"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value"];
                        _waste_target.waste_unit = dt.Rows[i]["unit_waste"] == DBNull.Value ? "" : (string)dt.Rows[i]["unit_waste"];
                        _waste_target.user_name = dt.Rows[i]["user_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["user_name"];

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _waste_target;
        }

        //====== Waste Report =========
        public ResultMessage ReportingGenerateByDestination(string dbConn, int year, string region = "GLOBAL", string metric = "METRIC") {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try {
                result._obj = ReportingGenerateByDestination(connection, year, region, metric);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage ReportingGetDestinationCompareTotal(string dbConn, int year, string region = "GLOBAL")
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = ReportingDestinationCompareTotal(connection, year, region);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        public ResultMessage ReportingGetDestinationCompareProd(string dbConn, int year, string region = "GLOBAL")
        {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try
            {
                result._obj = ReportingDestinationCompareProd(connection, year, region);
                result.result = true;
            }
            catch (Exception ex)
            {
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

        private List<WasteGenerateModel> ReportingDestinationCompareProd(SqlConnection _conn, int year, string region = "GLOBAL") {
            List<WasteGenerateModel> _listDestVsTotal = new List<WasteGenerateModel>();
            try {
                List<WasteGenerateModel> _listQty = ReportingGenerateByDestination(_conn, year, region);

                double sum_region_salable = 0;
                double sum_region_disposol = 0;
                double sum_region_landfill = 0;
                double sum_region_recycle = 0;
                double sum_region_recoverable = 0;
                double sum_region_total = 0;
                double sum_region_efluent = 0;

                double sum_global_salable = 0;
                double sum_global_disposol = 0;
                double sum_global_landfill = 0;
                double sum_global_recycle = 0;
                double sum_global_recoverable = 0;
                double sum_global_total = 0;
                double sum_global_efluent = 0;

                double plant_sale_target = 0;


                string _prev_region = "";
                string _prev_plant = "";

                foreach (WasteGenerateModel _mdl in _listQty.Where(e => e.destination == "Production").ToList()) {
                    if (_prev_region != _mdl.region)
                    {
                        sum_region_salable = 0;
                        sum_region_total = 0;
                    }

                    List<WasteTargetModel> _listTarget = GetTargetPlantYearAndSalable(_conn, year, _mdl.plant);
                    double _totTarget = 0;
                    double _sum_tot_by_plant = 0;
                    foreach (WasteTargetModel _tgt in _listTarget)
                    {
                        _totTarget = _totTarget + _tgt.waste_value;

                        if (_tgt.destination == "Disposal")
                        {
                            sum_region_disposol = sum_region_disposol + _tgt.waste_value;
                            sum_global_disposol = sum_global_disposol + _tgt.waste_value;
                            sum_region_total = sum_region_total + _tgt.waste_value;
                            sum_global_total = sum_global_total + _tgt.waste_value;
                            _sum_tot_by_plant = _sum_tot_by_plant + _tgt.waste_value;
                        }
                        else if (_tgt.destination == "Landfill")
                        {
                            sum_region_landfill = sum_region_landfill + _tgt.waste_value;
                            sum_global_landfill = sum_global_landfill + _tgt.waste_value;
                            sum_region_total = sum_region_total + _tgt.waste_value;
                            sum_global_total = sum_global_total + _tgt.waste_value;
                            _sum_tot_by_plant = _sum_tot_by_plant + _tgt.waste_value;
                        }
                        else if (_tgt.destination == "Recycle")
                        {
                            sum_region_recycle = sum_region_recycle + _tgt.waste_value;
                            sum_global_recycle = sum_global_recycle + _tgt.waste_value;
                            sum_region_total = sum_region_total + _tgt.waste_value;
                            sum_global_total = sum_global_total + _tgt.waste_value;
                            _sum_tot_by_plant = _sum_tot_by_plant + _tgt.waste_value;
                        }
                        else if (_tgt.destination == "Recoverable")
                        {
                            sum_region_recoverable = sum_region_recoverable + _tgt.waste_value;
                            sum_global_recoverable = sum_global_recoverable + _tgt.waste_value;
                            sum_region_total = sum_region_total + _tgt.waste_value;
                            sum_global_total = sum_global_total + _tgt.waste_value;
                            _sum_tot_by_plant = _sum_tot_by_plant + _tgt.waste_value;
                        }
                        else if (_tgt.destination == "Effluent")
                        { 
                            sum_region_efluent = sum_region_efluent + _tgt.waste_value;
                            sum_global_efluent = sum_global_efluent + _tgt.waste_value;
                        }
                    }

                    if (_listTarget.Count > 0)
                    {
                        plant_sale_target = _listTarget[0].salable_target;
                        sum_region_salable = sum_region_salable + plant_sale_target;
                        sum_global_salable = sum_global_salable + plant_sale_target;
                    }

                    _prev_region = _mdl.region;

                    List<WasteGenerateModel> _wasteList = _listQty.Where(e => e.region == _mdl.region && e.plant == _mdl.plant && (e.destination == "Disposal" || e.destination == "Landfill" 
                                                                || e.destination == "Recycle" || e.destination == "Effluent" || e.destination == "Total Generated" || e.destination == "Recoverable")).ToList<WasteGenerateModel>();

                    if (_wasteList != null)
                    {
                        foreach (WasteGenerateModel _waste in _wasteList) {
                            WasteGenerateModel _newLine = new WasteGenerateModel();
                            _newLine.year_generate = _waste.year_generate;
                            _newLine.region = _waste.region;
                            _newLine.plant = _waste.plant;
                            _newLine.destination = _waste.destination;
                            _newLine.jan = (_waste.jan / _mdl.jan) * 100;
                            _newLine.feb = (_waste.feb / _mdl.feb) * 100;
                            _newLine.mar = (_waste.mar / _mdl.mar) * 100;
                            _newLine.apr = (_waste.apr / _mdl.apr) * 100;
                            _newLine.may = (_waste.may / _mdl.may) * 100;
                            _newLine.jun = (_waste.jun / _mdl.jun) * 100;
                            _newLine.jul = (_waste.jul / _mdl.jul) * 100;
                            _newLine.aug = (_waste.aug / _mdl.aug) * 100;
                            _newLine.sep = (_waste.sep / _mdl.sep) * 100;
                            _newLine.oct = (_waste.oct / _mdl.oct) * 100;
                            _newLine.nov = (_waste.nov / _mdl.nov) * 100;
                            _newLine.dec = (_waste.dec / _mdl.dec) * 100;
                            _newLine.total = (_waste.total / _mdl.total) * 100;


                            if (_waste.plant.Length >= 5)
                            {
                                if (_waste.plant.Substring(0, 5) == "Total")
                                {
                                    if (_waste.plant != "Total Global")
                                    {
                                        // Region
                                        if (_waste.destination == "Disposal")
                                        {
                                            _newLine.target_total = (sum_region_disposol / sum_region_salable) * 100;
                                        }
                                        else if (_waste.destination == "Landfill")
                                        {
                                            _newLine.target_total = (sum_region_landfill / sum_region_salable) * 100;
                                        }
                                        else if (_waste.destination == "Recycle")
                                        {
                                            _newLine.target_total = (sum_region_recycle / sum_region_salable) * 100;
                                        }
                                        else if (_waste.destination == "Recoverable")
                                        {
                                            _newLine.target_total = (sum_region_recoverable / sum_region_salable) * 100;
                                        }
                                        else if (_waste.destination == "Total Generated")
                                        {
                                            _newLine.target_total = (sum_region_total / sum_region_salable) * 100;
                                        }
                                        else if (_waste.destination == "Effluent") 
                                        {
                                            _newLine.target_total = (sum_region_efluent / sum_region_salable) * 100;
                                        }
                                    }
                                    else
                                    {
                                        // Global
                                        if (_waste.destination == "Disposal")
                                        {
                                            _newLine.target_total = (sum_global_disposol / sum_global_salable) * 100;
                                        }
                                        else if (_waste.destination == "Landfill")
                                        {
                                            _newLine.target_total = (sum_global_landfill / sum_global_salable) * 100;
                                        }
                                        else if (_waste.destination == "Recycle")
                                        {
                                            _newLine.target_total = (sum_global_recycle / sum_global_salable) * 100;
                                        }
                                        else if (_waste.destination == "Recoverable")
                                        {
                                            _newLine.target_total = (sum_global_recoverable / sum_global_salable) * 100;
                                        }
                                        else if (_waste.destination == "Total Generated")
                                        {
                                            _newLine.target_total = (sum_global_total / sum_global_salable) * 100;
                                        }
                                        else if (_waste.destination == "Effluent")
                                        {
                                            _newLine.target_total = (sum_global_efluent / sum_global_salable) * 100;
                                        }
                                    }
                                }
                                else
                                {
                                    // Plant
                                    if (_waste.destination == "Total Generated")
                                    {
                                        _newLine.target_total = (_sum_tot_by_plant / plant_sale_target) * 100;
                                    }
                                    else {
                                        WasteTargetModel _mdlTarget = _listTarget.Where(e => e.destination == _waste.destination).FirstOrDefault();
                                        if (_mdlTarget != null)
                                        {
                                            _newLine.target_total = (_mdlTarget.waste_value / plant_sale_target) * 100;
                                        }
                                    }
                                
                                }
                            }
                            else
                            {
                                // Plant
                                if (_waste.destination == "Total Generated")
                                {
                                    _newLine.target_total = (_sum_tot_by_plant / plant_sale_target) * 100;
                                }
                                else
                                {
                                    WasteTargetModel _mdlTarget = _listTarget.Where(e => e.destination == _waste.destination).FirstOrDefault();
                                    if (_mdlTarget != null)
                                    {
                                        _newLine.target_total = (_mdlTarget.waste_value / plant_sale_target) * 100;
                                    }
                                }
                            }

                            _listDestVsTotal.Add(_newLine);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listDestVsTotal;
        }

        private List<WasteGenerateModel> ReportingDestinationCompareTotal(SqlConnection _conn, int year, string region = "GLOBAL") {
            List<WasteGenerateModel> _listDestVsTotal = new List<WasteGenerateModel>();
            try {
                List<WasteGenerateModel> _listQty = ReportingGenerateByDestination(_conn, year, region);

                double sum_region_disposol = 0;
                double sum_region_landfill = 0;
                double sum_region_recycle = 0;
                double sum_region_recoverable = 0;

                double sum_global_disposol = 0;
                double sum_global_landfill = 0;
                double sum_global_recycle = 0;
                double sum_global_recoverable = 0;

                string _prev_region = "";

                foreach (WasteGenerateModel _mdl in _listQty.Where(e => e.destination == "Total Generated").ToList()) {

                    if (_prev_region != _mdl.region) {
                        sum_region_disposol = 0;
                        sum_region_landfill = 0;
                        sum_region_recycle = 0;
                        sum_region_recoverable = 0;
                    }

                    List<WasteTargetModel> _listTarget = GetTargetPlantYear(_conn, year, _mdl.plant);
                    double _totTarget = 0;
                    foreach (WasteTargetModel _tgt in _listTarget) {
                        _totTarget = _totTarget + _tgt.waste_value;

                        if (_tgt.destination == "Disposal")
                        {
                            sum_region_disposol = sum_region_disposol + _tgt.waste_value;
                            sum_global_disposol = sum_global_disposol + _tgt.waste_value;
                        }
                        else if (_tgt.destination == "Landfill")
                        {
                            sum_region_landfill = sum_region_landfill + _tgt.waste_value;
                            sum_global_landfill = sum_global_landfill + _tgt.waste_value;
                        }
                        else if (_tgt.destination == "Recycle") {
                            sum_region_recycle = sum_region_recycle + _tgt.waste_value;
                            sum_global_recycle = sum_global_recycle + _tgt.waste_value;
                        }
                        else if (_tgt.destination == "Recoverable")
                        {
                            sum_region_recoverable = sum_region_recoverable + _tgt.waste_value;
                            sum_global_recoverable = sum_global_recoverable + _tgt.waste_value;
                        }

                    }

                    _prev_region = _mdl.region;

                    List<WasteGenerateModel> _wasteList = _listQty.Where(e => e.region == _mdl.region && e.plant == _mdl.plant && (e.destination == "Disposal" || e.destination == "Landfill" || e.destination == "Recycle" || e.destination == "Recoverable")).ToList<WasteGenerateModel>();
                    if (_wasteList != null) {
                        foreach (WasteGenerateModel _waste in _wasteList)
                        {
                            WasteGenerateModel _newLine = new WasteGenerateModel();
                            _newLine.year_generate = _waste.year_generate;
                            _newLine.region = _waste.region;
                            _newLine.plant = _waste.plant;
                            _newLine.destination = _waste.destination;
                            _newLine.jan = (_waste.jan / _mdl.jan) * 100;
                            _newLine.feb = (_waste.feb / _mdl.feb) * 100;
                            _newLine.mar = (_waste.mar / _mdl.mar) * 100;
                            _newLine.apr = (_waste.apr / _mdl.apr) * 100;
                            _newLine.may = (_waste.may / _mdl.may) * 100;
                            _newLine.jun = (_waste.jun / _mdl.jun) * 100;
                            _newLine.jul = (_waste.jul / _mdl.jul) * 100;
                            _newLine.aug = (_waste.aug / _mdl.aug) * 100;
                            _newLine.sep = (_waste.sep / _mdl.sep) * 100;
                            _newLine.oct = (_waste.oct / _mdl.oct) * 100;
                            _newLine.nov = (_waste.nov / _mdl.nov) * 100;
                            _newLine.dec = (_waste.dec / _mdl.dec) * 100;
                            _newLine.total = (_waste.total / _mdl.total) * 100;


                            if (_waste.plant.Length >= 5)
                            {
                                if (_waste.plant.Substring(0, 5) == "Total")
                                {
                                    if (_waste.plant != "Total Global")
                                    {
                                        if (_waste.destination == "Disposal")
                                        {
                                            _newLine.target_total = (sum_region_disposol / (sum_region_disposol + sum_region_landfill + sum_region_recycle + sum_region_recoverable)) * 100;
                                        }
                                        else if (_waste.destination == "Landfill")
                                        {
                                            _newLine.target_total = (sum_region_landfill / (sum_region_disposol + sum_region_landfill + sum_region_recycle + sum_region_recoverable)) * 100;
                                        }
                                        else if (_waste.destination == "Recycle")
                                        {
                                            _newLine.target_total = (sum_region_recycle / (sum_region_disposol + sum_region_landfill + sum_region_recycle + sum_region_recoverable)) * 100;
                                        }
                                        else if (_waste.destination == "Recoverable")
                                        {
                                            _newLine.target_total = (sum_region_recoverable / (sum_region_disposol + sum_region_landfill + sum_region_recycle + sum_region_recoverable)) * 100;
                                        }
                                    }
                                    else
                                    {
                                        if (_waste.destination == "Disposal")
                                        {
                                            _newLine.target_total = (sum_global_disposol / (sum_global_disposol + sum_global_landfill + sum_global_recycle + sum_global_recoverable)) * 100;
                                        }
                                        else if (_waste.destination == "Landfill")
                                        {
                                            _newLine.target_total = (sum_global_landfill / (sum_global_disposol + sum_global_landfill + sum_global_recycle + sum_global_recoverable)) * 100;
                                        }
                                        else if (_waste.destination == "Recycle")
                                        {
                                            _newLine.target_total = (sum_global_recycle / (sum_global_disposol + sum_global_landfill + sum_global_recycle + sum_global_recoverable)) * 100;
                                        }
                                        else if (_waste.destination == "Recoverable")
                                        {
                                            _newLine.target_total = (sum_global_recoverable / (sum_global_disposol + sum_global_landfill + sum_global_recycle + sum_global_recoverable)) * 100;
                                        }
                                    }
                                }
                                else
                                {
                                    WasteTargetModel _mdlTarget = _listTarget.Where(e => e.destination == _waste.destination).FirstOrDefault();
                                    if (_mdlTarget != null)
                                    {
                                        _newLine.target_total = (_mdlTarget.waste_value / _totTarget) * 100;
                                    }
                                }
                            }
                            else {
                                WasteTargetModel _mdlTarget = _listTarget.Where(e => e.destination == _waste.destination).FirstOrDefault();
                                if (_mdlTarget != null)
                                {
                                    _newLine.target_total = (_mdlTarget.waste_value / _totTarget) * 100;
                                }
                            }
                            
                            _listDestVsTotal.Add(_newLine);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listDestVsTotal;
        }

        private List<WasteTargetModel> GetTargetPlantYearAndSalable(SqlConnection _conn, int year, string plant) {
            List<WasteTargetModel> _listTarget = new List<WasteTargetModel>();
            try {
                string _strSql = @"select tb1.plant_id,tb3.name as plant_name,tb3.region,tb1.entry_year,tb2.destination,tb1.waste_value,tb1.unit_waste
                                        ,case upper(tb1.unit_waste) when 'KG' then
	                                                                            tb1.waste_value * 2.204
                                                                             else
	                                                                            tb1.waste_value
                                                                             end waste_value_pound
                                        ,case upper(tb1.unit_waste) when 'POUNDS' then
	                                                                            tb1.waste_value/2.204
                                                                            else
	                                                                            tb1.waste_value
                                                                            end waste_value_kg
									    ,tb4.issue_qty,tb4.issue_qty_unit
									    ,case upper(tb4.issue_qty_unit) when 'KG' then
	                                                                            tb4.issue_qty * 2.204
                                                                             else
	                                                                            tb4.issue_qty
                                                                             end target_qty_pound
									    ,case upper(tb4.issue_qty_unit) when 'POUNDS' then
	                                                                            tb4.issue_qty/2.204
                                                                            else
	                                                                            tb4.issue_qty
                                                                            end target_qty_kg
                                         from [dbo].[tbWasteTarget] tb1
                                        left join [dbo].[tbWasteDestinationType] tb2 on tb2.dest_id = tb1.dest_id 
                                        left join [dbo].[tbPlant] tb3 on tb3.plant_id = tb1.plant_id
									    left join [dbo].[tbTarget] tb4 on tb1.plant_id = tb4.plant_id and tb1.entry_year = tb4.target_year
                                        where 1=1 and tb1.entry_year = '" + year.ToString() + "' and tb3.name = '" + plant + "' and tb2.destination in ('Disposal','Landfill','Recycle','Total Generated','Effluent','Recoverable');";
                using (SqlCommand command = new SqlCommand(_strSql, _conn))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        WasteTargetModel _tgt = new WasteTargetModel();
                        _tgt.plant = dt.Rows[i]["plant_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant_name"];
                        _tgt.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _tgt.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _tgt.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                        _tgt.plant_region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _tgt.waste_value = dt.Rows[i]["waste_value_kg"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value_kg"];
                        _tgt.salable_target = dt.Rows[i]["target_qty_kg"] == DBNull.Value ? 0 : (double)dt.Rows[i]["target_qty_kg"];
                        _listTarget.Add(_tgt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listTarget;
        }


        private List<WasteTargetModel> GetTargetPlantYear(SqlConnection _conn, int year, string plant) {
            List<WasteTargetModel> _listTarget = new List<WasteTargetModel>();
            try
            {
                string _strSql = @"select tb1.plant_id,tb3.name as plant_name,tb3.region,tb1.entry_year,tb2.destination,tb1.waste_value,tb1.unit_waste
                                    ,case upper(tb1.unit_waste) when 'KG' then
	                                                                        tb1.waste_value * 2.204
                                                                         else
	                                                                        tb1.waste_value
                                                                         end waste_value_pound
                                    ,case upper(tb1.unit_waste) when 'POUNDS' then
	                                                                        tb1.waste_value/2.204
                                                                        else
	                                                                        tb1.waste_value
                                                                        end waste_value_kg
                                     from [dbo].[tbWasteTarget] tb1
                                    left join [dbo].[tbWasteDestinationType] tb2 on tb2.dest_id = tb1.dest_id 
                                    left join [dbo].[tbPlant] tb3 on tb3.plant_id = tb1.plant_id
                                    where 1=1 and tb1.entry_year = '" + year.ToString() + "' and tb3.name = '" + plant + "' and tb2.destination in ('Disposal','Landfill','Recycle','Recoverable');";
                using (SqlCommand command = new SqlCommand(_strSql, _conn))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++) {
                        WasteTargetModel _tgt = new WasteTargetModel();
                        _tgt.plant = dt.Rows[i]["plant_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant_name"];
                        _tgt.plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        _tgt.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        _tgt.entry_year = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                        _tgt.plant_region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                        _tgt.waste_value = dt.Rows[i]["waste_value_kg"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value_kg"];
                        _listTarget.Add(_tgt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listTarget;
        }




        private List<WasteGenerateModel> ReportingGenerateByDestination(SqlConnection _conn, int year, string region = "GLOBAL",string metric = "METRIC") {
            List<WasteGenerateModel> _listGenerateByDest = new List<WasteGenerateModel>();
            try {
                string _sql = @"select tb1.plant_id,tb2.name as plant_name,tb2.region,tb1.entry_month,tb1.entry_year,tb1.waste_type_id
                                    ,tb3.waste_type,tb1.unit_waste,tb1.dest_id,tb4.destination,tb1.waste_value
                                    ,case upper(tb1.unit_waste) when 'KG' then
	                                    tb1.waste_value * 2.204
                                     else
	                                    tb1.waste_value
                                     end waste_value_pound
                                    ,case upper(tb1.unit_waste) when 'POUNDS' then
	                                    tb1.waste_value/2.204
                                    else
	                                    tb1.waste_value
                                    end waste_value_kg
                                    from [dbo].[tbWasteConsumption] tb1
                                    left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id
                                    left join [dbo].[tbWasteType] tb3 on tb3.waste_type_id = tb1.waste_type_id
                                    left join [dbo].[tbWasteDestinationType] tb4 on tb4.dest_id = tb1.dest_id
                                    where 1=1 and tb1.entry_year = '" + year.ToString() + "' ";

                if (region != "GLOBAL") {
                    _sql = _sql + " and tb2.region = '" + region + "' ";
                }

                _sql = _sql + " order by tb1.entry_year,tb2.region,tb2.name,tb4.destination,tb1.entry_month";

                string _prv_destination = "";
                int _prv_plant_id = 0;
                double _sum_jan = 0,_sum_feb = 0,_sum_mar = 0,_sum_apr = 0,_sum_may = 0,_sum_jun = 0,_sum_jul = 0,_sum_aug = 0,_sum_sep = 0,_sum_oct = 0,_sum_nov = 0, _sum_dec = 0;
                string _prv_region = "";
                //double[] _region_recycle = new double[12];
                //double[] _region_landfil = new double[12];
                //double[] _region_disposol = new double[12];
                //double[] _region_effluent = new double[12];
                //double[] _region_tot_gen = new double[12];
                //double[] _region_prod = new double[12];

                //for (int k = 0; k < 12; k++) {
                //    _region_recycle[k] = 0;
                //    _region_landfil[k] = 0;
                //    _region_disposol[k] = 0;
                //    _region_effluent[k] = 0;
                //    _region_tot_gen[k] = 0;
                //    _region_prod[k] = 0;
                //}

                List<WasteGenerateModel> _listTotalRegion = new List<WasteGenerateModel>();

                List<WasteGenerateModel> _listTotalGlobal = new List<WasteGenerateModel>();


                WasteGenerateModel _generate = null;
                using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++) {
                        string _destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                        int _plant_id = dt.Rows[i]["plant_id"] == DBNull.Value ? 0 : (int)dt.Rows[i]["plant_id"];
                        string _region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];

                        //Fixed issue on TDX#2659466 Telfoed not show
                        // Cause from next plant has the same destination waste then add to compare plant as well
                        //BY Wudhinun S. 25-Mar-2024
                        if ((_prv_destination != _destination) || (_prv_plant_id != _plant_id)) {
                        
                            //if ((_prv_destination != _destination){
                                if (_generate != null) {
                                _listGenerateByDest.Add(_generate);
                                // Do summary by region
                                AddSummaryLineRegion(_generate, ref _listTotalRegion);
                                AddSummaryLineRegion(_generate, ref _listTotalGlobal,"GLOBAL");

                                if (_prv_plant_id != _plant_id) {
                                    //=== Add Total Generate Line
                                    WasteGenerateModel _total = new WasteGenerateModel();
                                    _total.region = _generate.region;
                                    _total.year_generate = year;
                                    _total.plant = _generate.plant;
                                    _total.unit = metric;
                                    _total.destination = "Total Generated";
                                    _total.jan = _sum_jan;
                                    _total.feb = _sum_feb;
                                    _total.mar = _sum_mar;
                                    _total.apr = _sum_apr;
                                    _total.may = _sum_may;
                                    _total.jun = _sum_jun;
                                    _total.jul = _sum_jul;
                                    _total.aug = _sum_aug;
                                    _total.sep = _sum_sep;
                                    _total.oct = _sum_oct;
                                    _total.nov = _sum_nov;
                                    _total.dec = _sum_dec;
                                    _total.total = _sum_jan + _sum_feb + _sum_mar + _sum_apr + _sum_may + _sum_jun + _sum_jul + _sum_aug + _sum_sep + _sum_oct + _sum_nov + _sum_dec;
                                    _listGenerateByDest.Add(_total);

                                    // Do summary by region
                                    AddSummaryLineRegion(_total, ref _listTotalRegion);
                                    AddSummaryLineRegion(_total, ref _listTotalGlobal, "GLOBAL");

                                    //Reset sum number
                                    _sum_jan = 0;
                                    _sum_feb = 0;
                                    _sum_mar = 0;
                                    _sum_apr = 0;
                                    _sum_may = 0;
                                    _sum_jun = 0;
                                    _sum_jul = 0;
                                    _sum_aug = 0;
                                    _sum_sep = 0;
                                    _sum_oct = 0;
                                    _sum_nov = 0;
                                    _sum_dec = 0;

                                    //==== Add production line
                                    WasteGenerateModel _salable = GetSalableUnit(_conn, _prv_plant_id, year, metric);
                                    _salable.region = _generate.region;
                                    _salable.year_generate = year;
                                    _salable.plant = _generate.plant;
                                    _salable.unit = metric;
                                    _salable.destination = "Production";
                                    _listGenerateByDest.Add(_salable);
                                    // Do summary by region
                                    AddSummaryLineRegion(_salable, ref _listTotalRegion);
                                    AddSummaryLineRegion(_salable, ref _listTotalGlobal, "GLOBAL");
                                }
                            }
                            _generate = new WasteGenerateModel();
                            _generate.year_generate = dt.Rows[i]["entry_year"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_year"];
                            _generate.region = dt.Rows[i]["region"] == DBNull.Value ? "" : (string)dt.Rows[i]["region"];
                            _generate.plant = dt.Rows[i]["plant_name"] == DBNull.Value ? "" : (string)dt.Rows[i]["plant_name"];
                            _generate.destination = dt.Rows[i]["destination"] == DBNull.Value ? "" : (string)dt.Rows[i]["destination"];
                            _generate.unit = metric;

                            if (_prv_region != _region) {
                                foreach (WasteGenerateModel _totRegion in _listTotalRegion) {
                                    _listGenerateByDest.Add(_totRegion);
                                }
                                _listTotalRegion = new List<WasteGenerateModel>();
                            }
                        }

                        int _month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                        double _waste_value = 0;
                        if (metric == "METRIC")
                        {
                            _waste_value = dt.Rows[i]["waste_value_kg"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value_kg"];
                        }
                        else
                        {
                            _waste_value = dt.Rows[i]["waste_value_pound"] == DBNull.Value ? 0 : (double)dt.Rows[i]["waste_value_pound"];
                        }

                        switch (_month) {
                            case 1:
                                _generate.jan = _generate.jan + _waste_value;
                                if (_generate.destination != "Effluent") {
                                    _sum_jan = _sum_jan + _waste_value;
                                }
                                break;
                            case 2:
                                _generate.feb = _generate.feb + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_feb = _sum_feb + _waste_value;
                                }
                                break;
                            case 3:
                                _generate.mar = _generate.mar + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_mar = _sum_mar + _waste_value;
                                }
                                break;
                            case 4:
                                _generate.apr = _generate.apr + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_apr = _sum_apr + _waste_value;
                                }
                                break;
                            case 5:
                                _generate.may = _generate.may + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_may = _sum_may + _waste_value;
                                }
                                break;
                            case 6:
                                _generate.jun = _generate.jun + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_jun = _sum_jun + _waste_value;
                                }
                                break;
                            case 7:
                                _generate.jul = _generate.jul + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_jul = _sum_jul + _waste_value;
                                }
                                break;
                            case 8:
                                _generate.aug = _generate.aug + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_aug = _sum_aug + _waste_value;
                                }
                                break;
                            case 9:
                                _generate.sep = _generate.sep + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_sep = _sum_sep + _waste_value;
                                }
                                break;
                            case 10:
                                _generate.oct = _generate.oct + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_oct = _sum_oct + _waste_value;
                                }
                                break;
                            case 11:
                                _generate.nov = _generate.nov + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_nov = _sum_nov + _waste_value;
                                }
                                break;
                            case 12:
                                _generate.dec = _generate.dec + _waste_value;
                                if (_generate.destination != "Effluent")
                                {
                                    _sum_dec = _sum_dec + _waste_value;
                                }
                                break;
                        }

                        _prv_destination = _destination;
                        _prv_plant_id = _plant_id;
                        _prv_region = _region;

                        _generate.total = _generate.total + _waste_value;

                    }

                    if (_generate != null)
                    {
                        _listGenerateByDest.Add(_generate);

                        //=== Add Total Generate Line
                        WasteGenerateModel _total = new WasteGenerateModel();
                        _total.region = _generate.region;
                        _total.year_generate = year;
                        _total.plant = _generate.plant;
                        _total.unit = metric;
                        _total.destination = "Total Generated";
                        _total.jan = _sum_jan;
                        _total.feb = _sum_feb;
                        _total.mar = _sum_mar;
                        _total.apr = _sum_apr;
                        _total.may = _sum_may;
                        _total.jun = _sum_jun;
                        _total.jul = _sum_jul;
                        _total.aug = _sum_aug;
                        _total.sep = _sum_sep;
                        _total.oct = _sum_oct;
                        _total.nov = _sum_nov;
                        _total.dec = _sum_dec;
                        _total.total = _sum_jan + _sum_feb + _sum_mar + _sum_apr + _sum_may + _sum_jun + _sum_jul + _sum_aug + _sum_sep + _sum_oct + _sum_nov + _sum_dec;
                        _listGenerateByDest.Add(_total);
                        // Do summary by region
                        AddSummaryLineRegion(_total, ref _listTotalRegion);
                        AddSummaryLineRegion(_total, ref _listTotalGlobal, "GLOBAL");

                        //==== Add production line
                        WasteGenerateModel _salable = GetSalableUnit(_conn, _prv_plant_id, year, metric);
                        _salable.region = _generate.region;
                        _salable.year_generate = year;
                        _salable.plant = _generate.plant;
                        _salable.unit = metric;
                        _salable.destination = "Production";
                        _listGenerateByDest.Add(_salable);
                        // Do summary by region
                        AddSummaryLineRegion(_salable, ref _listTotalRegion);
                        AddSummaryLineRegion(_salable, ref _listTotalGlobal, "GLOBAL");

                        foreach (WasteGenerateModel _totRegion in _listTotalRegion)
                        {
                            _listGenerateByDest.Add(_totRegion);
                        }

                        foreach (WasteGenerateModel _totGlo in _listTotalGlobal)
                        {
                            _listGenerateByDest.Add(_totGlo);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _listGenerateByDest;
        }

        private void AddSummaryLineRegion(WasteGenerateModel _genLine, ref List<WasteGenerateModel> _listTotal,string region = "") {
            try {
                WasteGenerateModel _existLine = null;
                //if (region == "GLOBAL") {
                //    _genLine.region = "GLOBAL";
                //}
                foreach (WasteGenerateModel _wg in _listTotal) {
                    if (_wg.destination == _genLine.destination) {
                        _wg.jan = _wg.jan + _genLine.jan;
                        _wg.feb = _wg.feb + _genLine.feb;
                        _wg.mar = _wg.mar + _genLine.mar;
                        _wg.apr = _wg.apr + _genLine.apr;
                        _wg.may = _wg.may + _genLine.may;
                        _wg.jun = _wg.jun + _genLine.jun;
                        _wg.jul = _wg.jul + _genLine.jul;
                        _wg.aug = _wg.aug + _genLine.aug;
                        _wg.sep = _wg.sep + _genLine.sep;
                        _wg.oct = _wg.oct + _genLine.oct;
                        _wg.nov = _wg.nov + _genLine.nov;
                        _wg.dec = _wg.dec + _genLine.dec;
                        _wg.total = _wg.total + _genLine.total;
                        _existLine = _wg;
                    }
                }

                if (_existLine == null) {
                    _existLine = new WasteGenerateModel();
                    _existLine.destination = _genLine.destination;
                    _existLine.year_generate = _genLine.year_generate;
                    _existLine.region = _genLine.region;
                    if (region == "GLOBAL")
                    {
                        _existLine.region = "GLOBAL";
                        _existLine.plant = "Total Global";
                    }
                    else {
                        _existLine.plant = "Total " + _genLine.region;
                    }
                    
                    _existLine.jan = _genLine.jan;
                    _existLine.feb = _genLine.feb;
                    _existLine.mar = _genLine.mar;
                    _existLine.apr = _genLine.apr;
                    _existLine.may = _genLine.may;
                    _existLine.jun = _genLine.jun;
                    _existLine.jul = _genLine.jul;
                    _existLine.aug = _genLine.aug;
                    _existLine.sep = _genLine.sep;
                    _existLine.oct = _genLine.oct;
                    _existLine.nov = _genLine.nov;
                    _existLine.dec = _genLine.dec;
                    _existLine.total = _genLine.total;
                    _listTotal.Add(_existLine);
                }

                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private WasteGenerateModel GetSalableUnit(SqlConnection _conn,int plant_id, int year, string metric) {
            WasteGenerateModel _wasteSalable = new WasteGenerateModel();
            try {
                string _sql = @"select entry_month,salable,unit_salable
                                ,case upper(unit_salable) when 'KG' then 
                                    salable * 2.204 
                                 else
                                    salable 
                                 end salable_pound
                                ,case upper(unit_salable) when 'POUNDS' then 
                                    salable / 2.204 
                                 else 
                                    salable 
                                 end salable_kg from [dbo].[tbDataConsumption]
                                 where plant_id = '" + plant_id.ToString() + "' and entry_year = " + year.ToString() + " order by entry_month";

                using (SqlCommand command = new SqlCommand(_sql, _conn)) {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int _month = dt.Rows[i]["entry_month"] == DBNull.Value ? 0 : (int)dt.Rows[i]["entry_month"];
                        double _waste_value = 0;
                        if (metric == "METRIC")
                        {
                            _waste_value = dt.Rows[i]["salable_kg"] == DBNull.Value ? 0 : (double)dt.Rows[i]["salable_kg"];
                        }
                        else
                        {
                            _waste_value = dt.Rows[i]["salable_pound"] == DBNull.Value ? 0 : (double)dt.Rows[i]["salable_pound"];
                        }

                        switch (_month)
                        {
                            case 1:
                                _wasteSalable.jan = _waste_value;
                                break;
                            case 2:
                                _wasteSalable.feb = _waste_value;
                                break;
                            case 3:
                                _wasteSalable.mar = _waste_value;
                                break;
                            case 4:
                                _wasteSalable.apr = _waste_value;
                                break;
                            case 5:
                                _wasteSalable.may = _waste_value;
                                break;
                            case 6:
                                _wasteSalable.jun = _waste_value;
                                break;
                            case 7:
                                _wasteSalable.jul = _waste_value;
                                break;
                            case 8:
                                _wasteSalable.aug = _waste_value;
                                break;
                            case 9:
                                _wasteSalable.sep = _waste_value;
                                break;
                            case 10:
                                _wasteSalable.oct = _waste_value;
                                break;
                            case 11:
                                _wasteSalable.nov = _waste_value;
                                break;
                            case 12:
                                _wasteSalable.dec = _waste_value;
                                break;
                        }

                        _wasteSalable.total = _wasteSalable.total + _waste_value;

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _wasteSalable;
        }

        //Waste dashboard
        public ResultMessage GetDashboardEfluentByProduct(string dbConn, int _current_year,string _plantId) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try {

                DashboardWasteModel dshbrdModel = new DashboardWasteModel();

                dshbrdModel.current_year = _current_year;
                dshbrdModel.previous_year = _current_year - 1;

                int _previous_year = _current_year - 1;
                double _tot_waste_previous_year = 0;
                double _tot_sale_previous_year = 0;

                string _query_plant = "";

                if (!string.IsNullOrEmpty(_plantId))
                {
                    string[] plant_list = _plantId.Split(',');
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
                        plant_query = " and tb1.plant_id in (" + plant_query + ") ";
                        _query_plant = plant_query;
                        //sb.Append(" and pt.plant_id in (" + plant_query + ") ");
                    }
                }



                //Get everage previous year
                string _sql = @"select sum(tb1.waste_value) as tot_waste 
                                from[dbo].[tbWasteConsumption] tb1
                                left join[dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id
                                left join[dbo].[tbWasteType] tb3 on tb3.waste_type_id = tb1.waste_type_id
                                left join[dbo].[tbWasteDestinationType] tb4 on tb4.dest_id = tb1.dest_id
                                where 1=1 and tb1.entry_year = " + _previous_year.ToString() + " and tb4.destination = 'Effluent' " + _query_plant;

                
                
                using (SqlCommand command = new SqlCommand(_sql, connection)) {
                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0) {
                        try
                        {
                            _tot_waste_previous_year = (double)dt.Rows[0]["tot_waste"];
                        }
                        catch (Exception ex) { _tot_waste_previous_year = 0;  }
                       
                    }
                }


                string _query_plant2 = "";

                if (!string.IsNullOrEmpty(_plantId))
                {
                    string[] plant_list = _plantId.Split(',');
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
                        plant_query = " and plant_id in (" + plant_query + ") ";
                        _query_plant2 = plant_query;
                        //sb.Append(" and pt.plant_id in (" + plant_query + ") ");
                    }
                }

                _sql = @"select sum(t1.salable_kg) as salable_kg from 
                            (
                            select salable
	                            ,case upper(unit_salable) when 'POUNDS' then
		                            salable / 2.204
	                            else
		                            salable
	                            end salable_kg
	                            ,case upper(unit_salable) when 'KG' then
		                            salable * 2.204
	                            else
		                            salable
	                            end salable_pound
                            from [dbo].[tbDataConsumption] where entry_year = " + _previous_year.ToString() + _query_plant2 + " )t1";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        try
                        {
                            _tot_sale_previous_year = (double)dt.Rows[0]["salable_kg"];
                        }
                        catch (Exception ex) { _tot_sale_previous_year = 0; }
                        
                    }
                }

                dshbrdModel.avg_pv_year =  _tot_waste_previous_year / _tot_sale_previous_year;

                double[] _monthly_waste = new double[12] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                double[] _monthly_salable = new double[12] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                

                _sql = @"select tb1.entry_month,sum(tb1.waste_value) as waste_value
                            from [dbo].[tbWasteConsumption] tb1
                            left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id
                            left join [dbo].[tbWasteType] tb3 on tb3.waste_type_id = tb1.waste_type_id
                            left join [dbo].[tbWasteDestinationType] tb4 on tb4.dest_id = tb1.dest_id
                            where 1=1 and tb1.entry_year = " + _current_year.ToString() + @" and tb4.destination = 'Effluent' " + _query_plant + " group by tb1.entry_month";
                using (SqlCommand command = new SqlCommand(_sql, connection)) 
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++) { 
                        int _m = (int)dt.Rows[i]["entry_month"];
                        try
                        {
                            _monthly_waste[_m - 1] = (double)dt.Rows[i]["waste_value"];
                        }
                        catch (Exception ex) { _monthly_waste[_m - 1] = 0; }
                        
                    }
                }

                _sql = @"select t1.entry_month,sum(t1.salable_kg) as salable_kg from 
                            (
                            select entry_month,salable
	                            ,case upper(unit_salable) when 'POUNDS' then
		                            salable / 2.204
	                            else
		                            salable
	                            end salable_kg
	                            ,case upper(unit_salable) when 'KG' then
		                            salable * 2.204
	                            else
		                            salable
	                            end salable_pound
                            from [dbo].[tbDataConsumption] where entry_year = " + _current_year.ToString() + _query_plant2 + @"
                            )t1  group by  t1.entry_month  ";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int _m = (int)dt.Rows[i]["entry_month"];
                        try
                        {
                            _monthly_salable[_m - 1] = (double)dt.Rows[i]["salable_kg"];
                        }
                        catch (Exception ex) { _monthly_salable[_m - 1] = 0; }
                        
                    }
                }

                double _tot_waste_current_year = 0;
                double _tot_sale_current_year = 0;

                for (int i = 1; i <= 12; i++) {
                    _tot_waste_current_year = _tot_waste_current_year + _monthly_waste[i - 1];
                    _tot_sale_current_year = _tot_sale_current_year + _monthly_salable[i - 1];

                    if (i == 1)
                    {
                        dshbrdModel.jan_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 2) {
                        dshbrdModel.feb_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 3)
                    {
                        dshbrdModel.mar_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 4)
                    {
                        dshbrdModel.apr_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 5)
                    {
                        dshbrdModel.may_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 6)
                    {
                        dshbrdModel.jun_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 7)
                    {
                        dshbrdModel.jul_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 8)
                    {
                        dshbrdModel.aug_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 9)
                    {
                        dshbrdModel.sep_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 10)
                    {
                        dshbrdModel.oct_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 11)
                    {
                        dshbrdModel.nov_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 12)
                    {
                        dshbrdModel.dec_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                }

                dshbrdModel.avg_cur_year = _tot_waste_current_year / _tot_sale_current_year;

                dshbrdModel.avg_pv_year = Math.Round(dshbrdModel.avg_pv_year, 4);
                dshbrdModel.avg_cur_year = Math.Round(dshbrdModel.avg_cur_year, 4);
                dshbrdModel.jan_avg = Math.Round(dshbrdModel.jan_avg, 4);
                dshbrdModel.feb_avg = Math.Round(dshbrdModel.feb_avg, 4);
                dshbrdModel.mar_avg = Math.Round(dshbrdModel.mar_avg, 4);
                dshbrdModel.apr_avg = Math.Round(dshbrdModel.apr_avg, 4);
                dshbrdModel.may_avg = Math.Round(dshbrdModel.may_avg, 4);
                dshbrdModel.jun_avg = Math.Round(dshbrdModel.jun_avg, 4);
                dshbrdModel.jul_avg = Math.Round(dshbrdModel.jul_avg, 4);
                dshbrdModel.aug_avg = Math.Round(dshbrdModel.aug_avg, 4);
                dshbrdModel.sep_avg = Math.Round(dshbrdModel.sep_avg, 4);
                dshbrdModel.oct_avg = Math.Round(dshbrdModel.oct_avg, 4);
                dshbrdModel.nov_avg = Math.Round(dshbrdModel.nov_avg, 4);
                dshbrdModel.dec_avg = Math.Round(dshbrdModel.dec_avg, 4);

                if (dshbrdModel.jan_avg is double.NaN) {
                    dshbrdModel.jan_avg = 0;
                }

                if (dshbrdModel.feb_avg is double.NaN)
                {
                    dshbrdModel.feb_avg = 0;
                }

                if (dshbrdModel.mar_avg is double.NaN)
                {
                    dshbrdModel.mar_avg = 0;
                }

                if (dshbrdModel.apr_avg is double.NaN)
                {
                    dshbrdModel.apr_avg = 0;
                }

                if (dshbrdModel.may_avg is double.NaN)
                {
                    dshbrdModel.may_avg = 0;
                }

                if (dshbrdModel.jun_avg is double.NaN)
                {
                    dshbrdModel.jun_avg = 0;
                }

                if (dshbrdModel.jul_avg is double.NaN)
                {
                    dshbrdModel.jul_avg = 0;
                }

                if (dshbrdModel.aug_avg is double.NaN)
                {
                    dshbrdModel.aug_avg = 0;
                }

                if (dshbrdModel.sep_avg is double.NaN)
                {
                    dshbrdModel.sep_avg = 0;
                }

                if (dshbrdModel.oct_avg is double.NaN)
                {
                    dshbrdModel.oct_avg = 0;
                }

                if (dshbrdModel.nov_avg is double.NaN)
                {
                    dshbrdModel.nov_avg = 0;
                }

                if (dshbrdModel.dec_avg is double.NaN)
                {
                    dshbrdModel.dec_avg = 0;
                }

                result.result = true;
                result._obj = dshbrdModel;

            }
            catch (Exception ex)
            {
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

        public ResultMessage GetDashboardWasteByProduct(string dbConn, int _current_year, string _plantId) {
            ResultMessage result = new ResultMessage();
            SqlConnection connection = new SqlConnection(dbConn);
            connection.Open();
            try {
                DashboardWasteModel dshbrdModel = new DashboardWasteModel();

                dshbrdModel.previous_year = _current_year - 1;
                dshbrdModel.current_year = _current_year;

                int _previous_year = _current_year - 1;
                double _tot_waste_previous_year = 0;
                double _tot_sale_previous_year = 0;

                string _query_plant = "";

                if (!string.IsNullOrEmpty(_plantId))
                {
                    string[] plant_list = _plantId.Split(',');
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
                        plant_query = " and tb1.plant_id in (" + plant_query + ") ";
                        _query_plant = plant_query;
                        //sb.Append(" and pt.plant_id in (" + plant_query + ") ");
                    }
                }



                //Get everage previous year
                string _sql = @"select sum(tb1.waste_value) as tot_waste 
                                from[dbo].[tbWasteConsumption] tb1
                                left join[dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id
                                left join[dbo].[tbWasteType] tb3 on tb3.waste_type_id = tb1.waste_type_id
                                left join[dbo].[tbWasteDestinationType] tb4 on tb4.dest_id = tb1.dest_id
                                where 1=1 and tb1.entry_year = " + _previous_year.ToString() + " and tb4.destination <> 'Effluent' " + _query_plant;



                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        try
                        {
                            _tot_waste_previous_year = (double)dt.Rows[0]["tot_waste"];
                        }
                        catch (Exception ex) {
                            _tot_waste_previous_year = 0;
                        }
                        
                    }
                }


                string _query_plant2 = "";

                if (!string.IsNullOrEmpty(_plantId))
                {
                    string[] plant_list = _plantId.Split(',');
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
                        plant_query = " and plant_id in (" + plant_query + ") ";
                        _query_plant2 = plant_query;
                        //sb.Append(" and pt.plant_id in (" + plant_query + ") ");
                    }
                }

                _sql = @"select sum(t1.salable_kg) as salable_kg from 
                            (
                            select salable
	                            ,case upper(unit_salable) when 'POUNDS' then
		                            salable / 2.204
	                            else
		                            salable
	                            end salable_kg
	                            ,case upper(unit_salable) when 'KG' then
		                            salable * 2.204
	                            else
		                            salable
	                            end salable_pound
                            from [dbo].[tbDataConsumption] where entry_year = " + _previous_year.ToString() + _query_plant2 + " )t1";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        try
                        {
                            _tot_sale_previous_year = (double)dt.Rows[0]["salable_kg"];
                        }
                        catch (Exception ex) {
                            _tot_sale_previous_year = 0;
                        }
                        
                    }
                }

                dshbrdModel.avg_pv_year = _tot_waste_previous_year / _tot_sale_previous_year;

                double[] _monthly_waste = new double[12] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                double[] _monthly_salable = new double[12] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };


                _sql = @"select tb1.entry_month,sum(tb1.waste_value) as waste_value
                            from [dbo].[tbWasteConsumption] tb1
                            left join [dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id
                            left join [dbo].[tbWasteType] tb3 on tb3.waste_type_id = tb1.waste_type_id
                            left join [dbo].[tbWasteDestinationType] tb4 on tb4.dest_id = tb1.dest_id
                            where 1=1 and tb1.entry_year = " + _current_year.ToString() + @" and tb4.destination <> 'Effluent' " + _query_plant + " group by tb1.entry_month";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int _m = (int)dt.Rows[i]["entry_month"];
                        try
                        {
                            _monthly_waste[_m - 1] = (double)dt.Rows[i]["waste_value"];
                        }
                        catch (Exception ex) {
                            _monthly_waste[_m - 1] = 0;
                        }
                        
                    }
                }

                _sql = @"select t1.entry_month,sum(t1.salable_kg) as salable_kg from 
                            (
                            select entry_month,salable
	                            ,case upper(unit_salable) when 'POUNDS' then
		                            salable / 2.204
	                            else
		                            salable
	                            end salable_kg
	                            ,case upper(unit_salable) when 'KG' then
		                            salable * 2.204
	                            else
		                            salable
	                            end salable_pound
                            from [dbo].[tbDataConsumption] where entry_year = " + _current_year.ToString() + _query_plant2 + @"
                            )t1  group by  t1.entry_month  ";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int _m = (int)dt.Rows[i]["entry_month"];
                        try
                        {
                            _monthly_salable[_m - 1] = (double)dt.Rows[i]["salable_kg"];
                        }
                        catch (Exception ex) {
                            _monthly_salable[_m - 1] = 0;
                        }
                        
                    }
                }

                double _tot_waste_current_year = 0;
                double _tot_sale_current_year = 0;

                for (int i = 1; i <= 12; i++)
                {
                    _tot_waste_current_year = _tot_waste_current_year + _monthly_waste[i - 1];
                    _tot_sale_current_year = _tot_sale_current_year + _monthly_salable[i - 1];

                    if (i == 1)
                    {
                        dshbrdModel.jan_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 2)
                    {
                        dshbrdModel.feb_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 3)
                    {
                        dshbrdModel.mar_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 4)
                    {
                        dshbrdModel.apr_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 5)
                    {
                        dshbrdModel.may_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 6)
                    {
                        dshbrdModel.jun_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 7)
                    {
                        dshbrdModel.jul_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 8)
                    {
                        dshbrdModel.aug_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 9)
                    {
                        dshbrdModel.sep_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 10)
                    {
                        dshbrdModel.oct_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 11)
                    {
                        dshbrdModel.nov_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                    else if (i == 12)
                    {
                        dshbrdModel.dec_avg = _monthly_waste[i - 1] / _monthly_salable[i - 1];
                    }
                }

                dshbrdModel.avg_cur_year = _tot_waste_current_year / _tot_sale_current_year;

                

                if (dshbrdModel.jan_avg is double.NaN)
                {
                    dshbrdModel.jan_avg = 0;
                }

                if (dshbrdModel.feb_avg is double.NaN)
                {
                    dshbrdModel.feb_avg = 0;
                }

                if (dshbrdModel.mar_avg is double.NaN)
                {
                    dshbrdModel.mar_avg = 0;
                }

                if (dshbrdModel.apr_avg is double.NaN)
                {
                    dshbrdModel.apr_avg = 0;
                }

                if (dshbrdModel.may_avg is double.NaN)
                {
                    dshbrdModel.may_avg = 0;
                }

                if (dshbrdModel.jun_avg is double.NaN)
                {
                    dshbrdModel.jun_avg = 0;
                }

                if (dshbrdModel.jul_avg is double.NaN)
                {
                    dshbrdModel.jul_avg = 0;
                }

                if (dshbrdModel.aug_avg is double.NaN)
                {
                    dshbrdModel.aug_avg = 0;
                }

                if (dshbrdModel.sep_avg is double.NaN)
                {
                    dshbrdModel.sep_avg = 0;
                }

                if (dshbrdModel.oct_avg is double.NaN)
                {
                    dshbrdModel.oct_avg = 0;
                }

                if (dshbrdModel.nov_avg is double.NaN)
                {
                    dshbrdModel.nov_avg = 0;
                }

                if (dshbrdModel.dec_avg is double.NaN)
                {
                    dshbrdModel.dec_avg = 0;
                }


                //Calculate target line
                double _tot_waste_target_year = 0;
                _sql = @"select sum(tb1.waste_value) as waste_value 
                                from [dbo].[tbWasteTarget] tb1
                                left join[dbo].[tbPlant] tb2 on tb2.plant_id = tb1.plant_id
                                left join[dbo].[tbWasteDestinationType] tb4 on tb4.dest_id = tb1.dest_id
                                where 1=1 and tb1.entry_year = " + _current_year.ToString() + " and tb4.destination <> 'Effluent' " + _query_plant;

                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        try
                        {
                            _tot_waste_target_year = (double)dt.Rows[0]["waste_value"];
                        }
                        catch (Exception ex) {
                            _tot_waste_target_year = 0;
                        }
                    }
                }

                double _tot_sale_target_year = 0;
                _sql = @"select sum(t1.isuue_qty_kg) as issue_sale from 
		                (
		                select issue_qty
	                        ,case upper(issue_qty_unit) when 'POUNDS' then
		                        issue_qty / 2.204
	                        else
		                        issue_qty
	                        end isuue_qty_kg
	                        ,case upper(issue_qty_unit) when 'KG' then
		                        issue_qty * 2.204
	                        else
		                        issue_qty
	                        end isuue_qty_pound
                        from [dbo].[tbTarget] where target_year = " + _current_year.ToString() + _query_plant2 + @")t1";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    if (dt.Rows.Count > 0)
                    {
                        try
                        {
                            _tot_sale_target_year = (double)dt.Rows[0]["issue_sale"];
                        }
                        catch (Exception ex)
                        {
                            _tot_sale_target_year = 0;
                        }
                        
                    }
                }

                dshbrdModel.target_line = _tot_waste_target_year / _tot_sale_target_year;


                dshbrdModel.avg_cur_year = dshbrdModel.avg_cur_year * 100;
                dshbrdModel.avg_pv_year = dshbrdModel.avg_pv_year * 100;
                dshbrdModel.jan_avg = dshbrdModel.jan_avg * 100;
                dshbrdModel.feb_avg = dshbrdModel.feb_avg * 100;
                dshbrdModel.mar_avg = dshbrdModel.mar_avg * 100;
                dshbrdModel.apr_avg = dshbrdModel.apr_avg * 100;
                dshbrdModel.may_avg = dshbrdModel.may_avg * 100;
                dshbrdModel.jun_avg = dshbrdModel.jun_avg * 100;
                dshbrdModel.jul_avg = dshbrdModel.jul_avg * 100;
                dshbrdModel.aug_avg = dshbrdModel.aug_avg * 100;
                dshbrdModel.sep_avg = dshbrdModel.sep_avg * 100;
                dshbrdModel.oct_avg = dshbrdModel.oct_avg * 100;
                dshbrdModel.nov_avg = dshbrdModel.nov_avg * 100;
                dshbrdModel.dec_avg = dshbrdModel.dec_avg * 100;
                dshbrdModel.target_line = dshbrdModel.target_line * 100;


                dshbrdModel.avg_pv_year = Math.Round(dshbrdModel.avg_pv_year, 4);
                dshbrdModel.avg_cur_year = Math.Round(dshbrdModel.avg_cur_year, 4);
                dshbrdModel.jan_avg = Math.Round(dshbrdModel.jan_avg, 4);
                dshbrdModel.feb_avg = Math.Round(dshbrdModel.feb_avg, 4);
                dshbrdModel.mar_avg = Math.Round(dshbrdModel.mar_avg, 4);
                dshbrdModel.apr_avg = Math.Round(dshbrdModel.apr_avg, 4);
                dshbrdModel.may_avg = Math.Round(dshbrdModel.may_avg, 4);
                dshbrdModel.jun_avg = Math.Round(dshbrdModel.jun_avg, 4);
                dshbrdModel.jul_avg = Math.Round(dshbrdModel.jul_avg, 4);
                dshbrdModel.aug_avg = Math.Round(dshbrdModel.aug_avg, 4);
                dshbrdModel.sep_avg = Math.Round(dshbrdModel.sep_avg, 4);
                dshbrdModel.oct_avg = Math.Round(dshbrdModel.oct_avg, 4);
                dshbrdModel.nov_avg = Math.Round(dshbrdModel.nov_avg, 4);
                dshbrdModel.dec_avg = Math.Round(dshbrdModel.dec_avg, 4);
                dshbrdModel.target_line = Math.Round(dshbrdModel.target_line, 4);

                //Get waste detail

                double tot_disposal = 0;
                double tot_landfill = 0;
                double tot_recycle = 0;
                dshbrdModel.waste_detail = new List<DashboardWasteDetailModel>();
                _sql = @"select sum(tb1.waste_value) as waste_value,tb3.destination,tb2.waste_type
		                from [dbo].[tbWasteConsumption] tb1
		                left join [dbo].[tbWasteType] tb2 on tb2.waste_type_id = tb1.waste_type_id
		                left join [dbo].[tbWasteDestinationType] tb3 on  tb3.dest_id = tb1.dest_id
		                where tb1.entry_year = " + _current_year.ToString() + _query_plant + @" and tb3.destination <> 'Effluent' 
		                group by tb2.waste_type,tb3.destination order by tb2.waste_type,tb3.destination";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    string _waste_type = "";
                    DashboardWasteDetailModel _detail = null;
                    for (int i = 0; i < dt.Rows.Count; i++) {
                        if (_waste_type != (string)dt.Rows[i]["waste_type"]) {

                            if (!(_detail is null)) {
                                _detail.Total = Math.Round(_detail.Disposal + _detail.Landfill + _detail.Recycle,4);
                                dshbrdModel.waste_detail.Add(_detail); 
                            }

                            _waste_type = (string)dt.Rows[i]["waste_type"];
                            _detail = new DashboardWasteDetailModel();
                            _detail.WasteType = _waste_type;

                        }

                        if ((string)dt.Rows[i]["destination"] == "Disposal")
                        {
                            _detail.Disposal = Math.Round(((double)dt.Rows[i]["waste_value"] / _tot_sale_current_year) * 100, 4);
                            tot_disposal = tot_disposal + _detail.Disposal;
                        }
                        else if ((string)dt.Rows[i]["destination"] == "Landfill") {
                            _detail.Landfill = Math.Round(((double)dt.Rows[i]["waste_value"] / _tot_sale_current_year) * 100, 4);
                            tot_landfill = tot_landfill + _detail.Landfill;
                        }
                        else if ((string)dt.Rows[i]["destination"] == "Recycle")
                        {
                            _detail.Recycle = Math.Round(((double)dt.Rows[i]["waste_value"] / _tot_sale_current_year) * 100, 4);
                            tot_recycle = tot_recycle + _detail.Recycle;
                        }

                        if (i == dt.Rows.Count - 1) {
                            dshbrdModel.waste_detail.Add(_detail);
                        }
                    }
                }

                DashboardWasteDetailModel _total_detail = new DashboardWasteDetailModel();
                _total_detail.WasteType = "TOTAL";
                _total_detail.Disposal = tot_disposal;
                _total_detail.Landfill = tot_landfill;
                _total_detail.Recycle = tot_recycle;
                _total_detail.Total = Math.Round(_total_detail.Disposal + _total_detail.Landfill + _total_detail.Recycle,4);
                dshbrdModel.waste_total = _total_detail;

                //Get waste target detail
                DashboardWasteDetailModel _target_detail = new DashboardWasteDetailModel();
                _target_detail.WasteType = "TARGET";
                _sql = @"select sum(tb1.waste_value) as waste_value,tb2.destination
		                    from [dbo].[tbWasteTarget] tb1
		                    left join [dbo].[tbWasteDestinationType] tb2 on  tb2.dest_id = tb1.dest_id
		                    where tb1.entry_year = " + _current_year.ToString() + _query_plant + @"
		                    group by tb2.destination order by tb2.destination";
                using (SqlCommand command = new SqlCommand(_sql, connection))
                {
                    DataTable dt = SqlExtension.QueryTable(command);
                    for (int i = 0; i < dt.Rows.Count; i++) {
                        if ((string)dt.Rows[i]["destination"] == "Disposal")
                        {
                            _target_detail.Disposal = Math.Round(((double)dt.Rows[i]["waste_value"] / _tot_sale_target_year) * 100, 4);
                        }
                        else if ((string)dt.Rows[i]["destination"] == "Landfill")
                        {
                            _target_detail.Landfill = Math.Round(((double)dt.Rows[i]["waste_value"] / _tot_sale_target_year) * 100, 4);
                        }
                        else if ((string)dt.Rows[i]["destination"] == "Recycle")
                        {
                            _target_detail.Recycle = Math.Round(((double)dt.Rows[i]["waste_value"] / _tot_sale_target_year) * 100, 4);
                        }
                    }
                }

                _target_detail.Total = Math.Round(_target_detail.Disposal + _target_detail.Landfill + _target_detail.Recycle,4);
                dshbrdModel.waste_target = _target_detail;


                result.result = true;
                result._obj = dshbrdModel;
            }
            catch (Exception ex)
            {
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

    }


}
