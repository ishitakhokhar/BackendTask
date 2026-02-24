using BackendExam.Helpers;
using BackendExam.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace BackendExam.DAL
{
    public class DBTicketContext : ConnectionHelper
    {
      
        public bool Insert(TicketModel model)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (DbCommand dbCommand = sqlConnection.CreateCommand())
                    {
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        dbCommand.CommandText = "ACD_Ticket_Insert";

                        dbCommand.Parameters.Add(new SqlParameter("@Title", model.Title));
                        dbCommand.Parameters.Add(new SqlParameter("@Description", model.Description));
                        dbCommand.Parameters.Add(new SqlParameter("@Priority", model.Priority));
                        dbCommand.Parameters.Add(new SqlParameter("@CreatedBy", model.CreatedBy));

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

       
        public DataTable GetAll()
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (SqlCommand cmd = sqlConnection.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_Ticket_SelectAll";

                        using (SqlDataReader reader = cmd.ExecuteReader())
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

       
        public DataTable GetByCreatedUser(int userId)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (SqlCommand cmd = sqlConnection.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_Ticket_SelectByCreatedUser";
                        cmd.Parameters.Add(new SqlParameter("@UserID", userId));

                        using (SqlDataReader reader = cmd.ExecuteReader())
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

      
        public DataTable GetByAssignedUser(int userId)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (SqlCommand cmd = sqlConnection.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_Ticket_SelectByAssignedUser";
                        cmd.Parameters.Add(new SqlParameter("@UserID", userId));

                        using (SqlDataReader reader = cmd.ExecuteReader())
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
        public DataTable GetByID(int ticketId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "ACD_Ticket_SelectByID";
                    cmd.Parameters.AddWithValue("@TicketID", ticketId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
        }

        public bool Assign(int ticketId, int assignedUserId)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (DbCommand cmd = sqlConnection.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_Ticket_Assign";

                        cmd.Parameters.Add(new SqlParameter("@TicketID", ticketId));
                        cmd.Parameters.Add(new SqlParameter("@AssignedTo", assignedUserId));

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }


        public bool UpdateStatus(int ticketId, string newStatus)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_Ticket_UpdateStatus";

                        cmd.Parameters.AddWithValue("@TicketID", ticketId);
                        cmd.Parameters.AddWithValue("@Status", newStatus);

                        int rows = cmd.ExecuteNonQuery();

                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Update Status Error: " + ex.Message);
                throw;
            }
        }


        public bool Delete(int ticketId)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();

                    using (DbCommand cmd = sqlConnection.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_Ticket_Delete";

                        cmd.Parameters.Add(new SqlParameter("@TicketID", ticketId));

                        cmd.ExecuteNonQuery();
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