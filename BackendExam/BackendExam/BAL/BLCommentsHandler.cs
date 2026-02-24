using BackendExam.DAL;
using BackendExam.Models;
using System.Data;
using System.Security.Claims;

namespace BackendExam.BAL
{
    public class BLCommentHandler
    {
        DBCommentContext objDBCommentContext = new DBCommentContext();
        Response objResponse = new Response();

        #region Add Comment
        public Response Insert(int ticketId, string text, ClaimsPrincipal user)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                objResponse.IsError = true;
                objResponse.Message = "Comment cannot be empty.";
                return objResponse;
            }

            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Console.WriteLine($"[AddComment] TicketID={ticketId}, UserIDClaim={userIdClaim}, CommentText={text}");

            CommentModel model = new CommentModel
            {
                TicketID = ticketId,
                UserID = Convert.ToInt32(userIdClaim),
                CommentText = text
            };

            Console.WriteLine($"[AddComment] Parsed UserID={model.UserID}");
            bool success = objDBCommentContext.Insert(model);

            objResponse.IsError = !success;
            objResponse.Message = success ?
                "Comment added successfully." :
                "Failed to add comment.";

            return objResponse;
        }
        #endregion


        #region Get Comments
        public Response GetByTicket(int ticketId)
        {
            DataTable dt = objDBCommentContext.GetByTicket(ticketId);

            if (dt != null && dt.Rows.Count > 0)
            {
                objResponse.IsError = false;
                objResponse.Data = dt;
                objResponse.Message = "Comments loaded successfully.";
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "No comments found.";
                objResponse.Data = new DataTable();
            }

            return objResponse;
        }
        #endregion


        #region Update Comment
        public Response Update(int commentId, string text, ClaimsPrincipal user)
        {
            DataTable dt = objDBCommentContext.GetByID(commentId);

            if (dt == null || dt.Rows.Count == 0)
            {
                objResponse.IsError = true;
                objResponse.Message = "Comment not found.";
                return objResponse;
            }

            int authorId = Convert.ToInt32(dt.Rows[0]["UserID"]);
            int currentUserId = Convert.ToInt32(user.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            string role = user.FindFirst(ClaimTypes.Role)?.Value;

            if (role != "MANAGER" && authorId != currentUserId)
            {
                objResponse.IsError = true;
                objResponse.Message = "Unauthorized to edit comment.";
                return objResponse;
            }

            bool success = objDBCommentContext.Update(commentId, text);

            objResponse.IsError = !success;
            objResponse.Message = success ?
                "Comment updated successfully." :
                "Failed to update comment.";

            return objResponse;
        }
        #endregion


        #region Delete Comment
        public Response Delete(int commentId, ClaimsPrincipal user)
        {
            DataTable dt = objDBCommentContext.GetByID(commentId);

            if (dt == null || dt.Rows.Count == 0)
            {
                objResponse.IsError = true;
                objResponse.Message = "Comment not found.";
                return objResponse;
            }

            int authorId = Convert.ToInt32(dt.Rows[0]["UserID"]);
            int currentUserId = Convert.ToInt32(user.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            string role = user.FindFirst(ClaimTypes.Role)?.Value;

            if (role != "MANAGER" && authorId != currentUserId)
            {
                objResponse.IsError = true;
                objResponse.Message = "Unauthorized to delete comment.";
                return objResponse;
            }

            bool success = objDBCommentContext.Delete(commentId);

            objResponse.IsError = !success;
            objResponse.Message = success ?
                "Comment deleted successfully." :
                "Failed to delete comment.";

            return objResponse;
        }
        #endregion
    }
}