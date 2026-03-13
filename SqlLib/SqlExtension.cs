using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer.SqlLib
{
    public static class SqlExtension
    {
        public static DataTable QueryTable(SqlCommand command) {
            DataTable dt = new DataTable();
            try
            {
                if (command.Connection.State == ConnectionState.Closed)
                {
                    command.Connection.Open();
                }

                using (SqlDataAdapter da = new SqlDataAdapter(command))
                {
                    da.Fill(dt);
                }
            }
            catch (Exception ex) {
                throw ex;
            }
            return dt;
        }

        public static int QueryScalar(SqlCommand command) {
            int returnId = 0;
            try
            {
                if (command.Connection.State == ConnectionState.Closed)
                {
                    command.Connection.Open();
                }

                returnId = (int)command.ExecuteScalar();
            }
            catch (Exception ex) {
                throw ex;
            }
            return returnId;
        }

        public static void ExcuteNonQuery(SqlCommand command) {
            try
            {
                if (command.Connection.State == ConnectionState.Closed)
                {
                    command.Connection.Open();
                }

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
