using BackendExam.Helpers;
using BackendExam.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace BackendExam.DAL
{
    public class DBCommentContext : ConnectionHelper
    {
        #region Insert Comment
        public bool Insert(CommentModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (DbCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_TicketComment_Insert";

                        cmd.Parameters.Add(new SqlParameter("@TicketID", model.TicketID));
                        cmd.Parameters.Add(new SqlParameter("@UserID", model.UserID));
                        cmd.Parameters.Add(new SqlParameter("@Comment", model.CommentText));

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
        #endregion


        #region Get By Ticket
        public DataTable GetByTicket(int ticketId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_TicketComment_SelectByTicketID";
                        cmd.Parameters.Add(new SqlParameter("@TicketID", ticketId));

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
        #endregion


        #region Get By ID
        public DataTable GetByID(int commentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_TicketComment_SelectByID";
                        cmd.Parameters.Add(new SqlParameter("@CommentID", commentId));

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
        #endregion


        #region Update
        public bool Update(int commentId, string text)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (DbCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_TicketComment_Update";

                        cmd.Parameters.Add(new SqlParameter("@CommentID", commentId));
                        cmd.Parameters.Add(new SqlParameter("@Comment", text));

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
        #endregion


        #region Delete
        public bool Delete(int commentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (DbCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "ACD_Comment_Delete";
                        cmd.Parameters.Add(new SqlParameter("@CommentID", commentId));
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
        #endregion
    }
}