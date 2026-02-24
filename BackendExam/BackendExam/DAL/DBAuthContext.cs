using BackendExam.Helpers;
using BackendExam.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace BackendExam.DAL
{
    public class DBAuthContext : ConnectionHelper
    {
        public bool InsertUpdate(ACD_User objUser)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (DbCommand dbCommand = sqlConnection.CreateCommand())
                    {
                        dbCommand.CommandType = CommandType.StoredProcedure;

                        if (objUser.UserID > 0)
                        {
                            dbCommand.CommandText = "ACD_User_Update";
                            dbCommand.Parameters.Add(new SqlParameter("@UserID", objUser.UserID));
                        }
                        else
                        {
                            dbCommand.CommandText = "ACD_User_Insert";
                        }

                        dbCommand.Parameters.Add(new SqlParameter("@UserName", objUser.UserName));
                        dbCommand.Parameters.Add(new SqlParameter("@Email", objUser.Email));
                        dbCommand.Parameters.Add(new SqlParameter("@Password", objUser.Password)); 
                        dbCommand.Parameters.Add(new SqlParameter("@RoleID", objUser.RoleID));

                        dbCommand.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public DataTable Login(string email)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (SqlCommand dbCommand = sqlConnection.CreateCommand())
                    {
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        dbCommand.CommandText = "ACD_User_Login";

                        dbCommand.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader reader = dbCommand.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login DB Error: {ex.Message}");
                return null;
            }
        }

        public DataTable GetData()
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (SqlCommand dbCommand = sqlConnection.CreateCommand())
                    {
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        dbCommand.CommandText = "ACD_User_SelectAll";

                        using (SqlDataReader reader = dbCommand.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            return dt;
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public DataTable GetByID(int userId)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (SqlCommand dbCommand = sqlConnection.CreateCommand())
                    {
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        dbCommand.CommandText = "ACD_User_SelectByID";

                        dbCommand.Parameters.Add(new SqlParameter("@UserID", userId));

                        using (SqlDataReader reader = dbCommand.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            return dt;
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public bool Delete(int userId)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (DbCommand dbCommand = sqlConnection.CreateCommand())
                    {
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        dbCommand.CommandText = "ACD_User_Delete";

                        dbCommand.Parameters.Add(new SqlParameter("@UserID", userId));

                        dbCommand.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}