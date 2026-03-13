using DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using DataLayer.SqlLib;
using DataLayer.Utility;
using System.Linq;
using System.Text.RegularExpressions;

namespace DataLayer.Data
{
    public class User
    {
        private static string _EncryptKey = "AMPACET2020";
        public ResultMessage CreateUser(string dbConn,UserModel user) {
            ResultMessage result = new ResultMessage();
            try
            {
                
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select 1 result from [dbo].[tbUser] where [user_name] = @username;");
                    string _sql = sb.ToString();
                    //string _sql = string.Format(sb.ToString(), user.user_name.Trim().ToLower());

                    bool isExist = false;
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@username", SqlDbType.NVarChar).Value = user.user_name.Trim().ToLower();
                        DataTable dt = SqlExtension.QueryTable(command);

                        //using (SqlDataReader reader = command.ExecuteReader())
                        //{
                        //    while (reader.Read())
                        //    {
                        //        isExist = true;
                        //    }
                        //}

                        if (dt.Rows.Count > 0) {
                            isExist = true;
                        }
                    }

                    if (!isExist)
                    {
                        sb = new StringBuilder();
                        sb.Append("insert into [dbo].[tbUser]([user_name],[password],[mail],[first_name],[last_name]) ");
                        sb.Append("values(@user_name,@password,@mail,@first_name,@last_name); SELECT CAST(scope_identity() AS int) ");
                        _sql = sb.ToString();
                        using (SqlCommand command = new SqlCommand(_sql, connection)) {
                            command.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = user.user_name.Trim().ToLower();
                            //encrypt password
                            Encrypt enc = new Encrypt();
                            //string EncryptionKey = enc.GenerateEncryptionKey();
                            string EncryptPwd = enc.StringEncrypt(user.password, _EncryptKey);

                            command.Parameters.Add("@password", SqlDbType.NVarChar).Value = EncryptPwd;
                            command.Parameters.Add("@mail", SqlDbType.NVarChar).Value = user.mail;
                            command.Parameters.Add("@first_name", SqlDbType.NVarChar).Value = user.first_name;
                            command.Parameters.Add("@last_name", SqlDbType.NVarChar).Value = (string.IsNullOrEmpty(user.last_name)?"": user.last_name);
                            user.user_id = SqlExtension.QueryScalar(command);
                            result.result = true;
                            result._obj = user;
                        }
                        
                    }
                    else {
                        result.result = false;
                        result.message = string.Format("User : {0} is already existing", user.user_name);
                    }

                    connection.Close();

                }
                //return result;
            }
            catch (Exception ex) {
                //throw ex;
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage Login(string dbConn, UserModel user) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select user_id,first_name,last_name from [dbo].[tbUser] where [user_name] = @username and [password] = @password and [active] = 1;");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@username", SqlDbType.NVarChar).Value = user.user_name.Trim().ToLower();
                        //Decrypt password
                        Encrypt enc = new Encrypt();
                        //string EncryptionKey = enc.GenerateEncryptionKey();
                        string EncryptPwd = enc.StringEncrypt(user.password, _EncryptKey);
                        command.Parameters.Add("@password", SqlDbType.NVarChar).Value = EncryptPwd;
                        DataTable dt = SqlExtension.QueryTable(command);

                        if (dt.Rows.Count > 0)
                        {
                            result.result = true;
                            user.user_id = (int)dt.Rows[0]["user_id"];
                            user.password = "";
                            user.first_name = (string)dt.Rows[0]["first_name"];
                            user.last_name = (string)dt.Rows[0]["last_name"];
                            result._obj = user;
                        }
                        else {
                            result.result = false;
                            result.message = "Username or password incorrect..!";
                        }

                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage UserRequestAccess(string dbConn, UserModel user) {
            ResultMessage result = new ResultMessage();
            try {
                user.user_name = user.user_name.ToLower().Trim();
                user.mail = user.user_name;
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select 1 result from [dbo].[tbUser] where [user_name] = @username;");
                    string _sql = sb.ToString();
                    //string _sql = string.Format(sb.ToString(), user.user_name.Trim().ToLower());

                    bool isExist = false;
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@username", SqlDbType.NVarChar).Value = user.user_name.Trim();
                        DataTable dt = SqlExtension.QueryTable(command);

                        if (dt.Rows.Count > 0)
                        {
                            isExist = true;
                        }
                    }


                    if (!isExist)
                    {
                        sb.Clear();
                        sb.Append("insert into [dbo].[tbUser]([user_name],[password],[mail],[first_name],[last_name],[active],[user_type],[admin_approved]) ");
                        sb.Append("values(@user_name,'NA',@mail,@first_name,@last_name,1,@user_type,0)");
                        _sql = sb.ToString();
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = user.user_name.Trim();
                            command.Parameters.Add("@mail", SqlDbType.NVarChar).Value = user.user_name.Trim();
                            command.Parameters.Add("@first_name", SqlDbType.NVarChar).Value = user.first_name.Trim();
                            command.Parameters.Add("@last_name", SqlDbType.NVarChar).Value = "";
                            command.Parameters.Add("@user_type", SqlDbType.NVarChar).Value = "AD";
                            SqlExtension.ExcuteNonQuery(command);
                            result.result = true;
                            result.message = "Please wait admin to grant your permission..!";
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage GenerateToken(string dbConn, UserModel user) {
            ResultMessage result = new ResultMessage();
            try{
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("delete from [dbo].[tbSessionLogin] where [user_id] = @user_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = user.user_id;
                        SqlExtension.ExcuteNonQuery(command);

                    }

                    string content = DateTime.Now.ToString("ddMMyyHHmmss");
                    content = content + user.user_id.ToString();

                    //encrypt password
                    Encrypt enc = new Encrypt();
                    //string EncryptionKey = enc.GenerateEncryptionKey();
                    string strToken = enc.StringEncrypt(content, _EncryptKey);

                    sb.Clear();
                    sb.Append("insert into [dbo].[tbSessionLogin]([user_id],[token]) values(@user_id,@token);SELECT CAST(scope_identity() AS int)");
                    _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = user.user_id;
                        command.Parameters.Add("@token", SqlDbType.NVarChar).Value = strToken;

                        user.session_id = SqlExtension.QueryScalar(command);
                        user.token = strToken;
                    }

                    connection.Close();
                    result.result = true;
                    result._obj = user;
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage IsHasToken(string dbConn, UserModel user) {
            ResultMessage result = new ResultMessage();
            try
            {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.Append("select [user_id],[user_name],[mail],[first_name],[last_name] from [dbo].[tbUser] where [user_name] = @user_name");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@user_name", SqlDbType.VarChar).Value = user.user_name.Trim();
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0) {
                            user.user_id = (int)dt.Rows[0]["user_id"];
                            user.mail = dt.Rows[0]["mail"] == DBNull.Value ? "" : (string)dt.Rows[0]["mail"];
                            user.first_name = dt.Rows[0]["first_name"] == DBNull.Value ? "" : (string)dt.Rows[0]["first_name"];
                            user.last_name = dt.Rows[0]["last_name"] == DBNull.Value ? "" : (string)dt.Rows[0]["last_name"];
                        }
                    }

                    sb.Clear();
                    sb.Append("select [session_id],[token] from [dbo].[tbSessionLogin] where [user_id] = @user_id");
                    _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection)) {
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = user.user_id;
                        DataTable dt = SqlExtension.QueryTable(command);
                        if (dt.Rows.Count > 0)
                        {
                            user.session_id = (int)dt.Rows[0]["session_id"];
                            user.token = (string)dt.Rows[0]["token"];
                            result.result = true;
                            result._obj = user;
                        }
                        else {
                            result.result = false;
                        }
                    }
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage IsUserGrantAuthorized(string dbConn, UserModel user) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn))
                {
                    connection.Open();
                    StringBuilder sb = new StringBuilder();
                    // Check has group authorized
                    // 
                    bool isHasGroup = false;
                    string groupRole = "";
                    List<string> listRegion = new List<string>();
                    StringBuilder sbGroupId = new StringBuilder();
                    foreach (string group_id in user.ad_group)
                    {
                        sbGroupId.Append("'" + group_id + "',");
                    }

                    string list_group_id = sbGroupId.ToString();

                    if (!string.IsNullOrEmpty(list_group_id)) {
                        list_group_id = list_group_id.Substring(0, list_group_id.Length - 1);
                        sb = new StringBuilder();
                        sb.Append("select * from [dbo].[tbGroup] where object_id in (" + list_group_id + ")");
                        using (SqlCommand command = new SqlCommand(sb.ToString(), connection))
                        {
                            DataTable dt = SqlExtension.QueryTable(command);
                            for (int i = 0; i < dt.Rows.Count; i++) {
                                isHasGroup = true;
                                string bRegion = dt.Rows[i]["base_region"] == DBNull.Value ? "" : (string)dt.Rows[i]["base_region"];
                                string bRole = dt.Rows[i]["object_role"] == DBNull.Value ? "" : (string)dt.Rows[i]["object_role"];

                                #region Check group and region right
                                if (listRegion.Where(e => e.Contains(bRegion)).Count() == 0)
                                {
                                    listRegion.Add(bRegion);
                                }

                                if (groupRole == "")
                                {
                                    groupRole = bRole;
                                }
                                else
                                {
                                    if (bRole == "ADMIN")
                                    {
                                        groupRole = bRole;
                                    }
                                    else
                                    {
                                        if (bRole == "MEMBER")
                                        {
                                            if (groupRole == "READER")
                                            {
                                                groupRole = bRole;
                                            }
                                        }
                                    }
                                }
                                #endregion
                            }

                        }
                    }
                        

                    if (isHasGroup) {
                        user.user_role = groupRole;
                        user.region = listRegion.ToArray();
                    }



                    if (isHasGroup)
                    {
                        sb = new StringBuilder();
                        sb.Append("select user_id,first_name,last_name,mail,admin_approved,object_id from [dbo].[tbUser] where user_name = @user_name and user_type = @user_type");
                        string _sql = sb.ToString();
                        using (SqlCommand command = new SqlCommand(_sql, connection))
                        {
                            command.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = user.user_name.Trim();
                            command.Parameters.Add("@user_type", SqlDbType.NVarChar).Value = "AD";
                            DataTable dt = SqlExtension.QueryTable(command);
                            if (dt.Rows.Count > 0)
                            {
                                
                                bool isApproved = dt.Rows[0]["admin_approved"] == DBNull.Value ? false : (bool)dt.Rows[0]["admin_approved"];
                                if (isApproved)
                                {
                                    result.result = true;
                                    user.user_id = (int)dt.Rows[0]["user_id"];
                                    user.password = "";
                                    user.first_name = (string)dt.Rows[0]["first_name"];
                                    user.last_name = (string)dt.Rows[0]["last_name"];
                                    user.mail = (dt.Rows[0]["mail"] == DBNull.Value ? "" : (string)dt.Rows[0]["mail"]);
                                    result._obj = user;
                                }
                                else
                                {
                                    result.result = false;
                                    result.message = "Please wait admin to grant your permission..!";
                                }
                                //if ()

                                string user_obj_id = dt.Rows[0]["object_id"] == DBNull.Value ? "" : (string)dt.Rows[0]["object_id"];

                                if (string.IsNullOrEmpty(user_obj_id)) {
                                    sb = new StringBuilder();
                                    sb.Append("update [dbo].[tbUser] set [object_id] = @object_id where user_name = @user_name");
                                    _sql = sb.ToString();
                                    using (SqlCommand commandUser = new SqlCommand(_sql, connection)) {
                                        commandUser.Parameters.Add("@object_id", SqlDbType.NVarChar).Value = user.obj_id.Trim();
                                        commandUser.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = user.user_name.Trim();
                                        SqlExtension.ExcuteNonQuery(commandUser);
                                    }
                                }


                            }
                            else
                            {
                                // Not found user add new user
                                sb = new StringBuilder();
                                sb.Append("insert into [dbo].[tbUser]([user_name],[password],[mail],[first_name],[last_name],[active],[user_type],[admin_approved],[object_id]) ");
                                sb.Append(" values(@user_name,'NA',@mail,@first_name,'',1,'AD',1,@object_id)");
                                _sql = sb.ToString();
                                using (SqlCommand commandUser = new SqlCommand(_sql, connection)) {
                                    commandUser.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = user.user_name.Trim();
                                    commandUser.Parameters.Add("@mail", SqlDbType.NVarChar).Value = user.mail.Trim();
                                    commandUser.Parameters.Add("@first_name", SqlDbType.NVarChar).Value = user.first_name.Trim();
                                    commandUser.Parameters.Add("@object_id", SqlDbType.NVarChar).Value = user.obj_id;
                                    SqlExtension.ExcuteNonQuery(commandUser);
                                }

                                result.result = true;
                                result._obj = user;
                            }
                        }
                    }
                    else {
                        result.result = false;
                        result.message = "Your account has not grant to access please contact AD admin..!";
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }

        public ResultMessage ClearUserToken(string dbConn, UserModel user) {
            ResultMessage result = new ResultMessage();
            try {
                using (SqlConnection connection = new SqlConnection(dbConn)) {
                    connection.Open();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("delete from [dbo].[tbSessionLogin] where user_id = @user_id");
                    string _sql = sb.ToString();
                    using (SqlCommand command = new SqlCommand(_sql, connection))
                    {
                        command.Parameters.Add("@user_id", SqlDbType.Int).Value = user.user_id;
                        SqlExtension.ExcuteNonQuery(command);
                        result.result = true;
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                result.result = false;
                result.message = ex.Message;
            }
            return result;
        }
    }
}
