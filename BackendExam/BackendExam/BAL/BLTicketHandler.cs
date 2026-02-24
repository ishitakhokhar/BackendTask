using BackendExam.DAL;
using BackendExam.Models;
using System.Data;
using System.Security.Claims;

namespace BackendExam.BAL
{
    public class BLTicketHandler
    {
        DBTicketContext objDBTicketContext = new DBTicketContext();
        DBAuthContext objDBUserContext = new DBAuthContext();
        Response objResponse = new Response();

        #region Create Ticket
        public Response Insert(TicketModel objTicket, ClaimsPrincipal user)
        {
            if (objTicket == null ||
                string.IsNullOrWhiteSpace(objTicket.Title) ||
                objTicket.Title.Length < 5 ||
                string.IsNullOrWhiteSpace(objTicket.Description) ||
                objTicket.Description.Length < 10)
            {
                objResponse.IsError = true;
                objResponse.Message = "Invalid ticket data.";
                return objResponse;
            }

           
            if (string.IsNullOrWhiteSpace(objTicket.Priority) ||
                (objTicket.Priority != "LOW" &&
                 objTicket.Priority != "MEDIUM" &&
                 objTicket.Priority != "HIGH"))
            {
                objResponse.IsError = true;
                objResponse.Message = "Invalid priority value. Allowed: LOW, MEDIUM, HIGH.";
                return objResponse;
            }

            
            objTicket.CreatedBy = Convert.ToInt32(
                user.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            
            objTicket.Status = "OPEN";

            bool success = objDBTicketContext.Insert(objTicket);

            if (success)
            {
                objResponse.IsError = false;
                objResponse.Message = "Ticket created successfully.";
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "Failed to create ticket.";
            }

            return objResponse;
        }
        #endregion


        #region Get Tickets (Role Based)
        public Response GetAll(ClaimsPrincipal user)
        {
            string role = user.FindFirst(ClaimTypes.Role)?.Value;
            int userId = Convert.ToInt32(
                user.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            DataTable dt = null;

            if (role == "MANAGER")
                dt = objDBTicketContext.GetAll();
            else if (role == "SUPPORT")
                dt = objDBTicketContext.GetByAssignedUser(userId);
            else if (role == "USER")
                dt = objDBTicketContext.GetByCreatedUser(userId);

            if (dt != null && dt.Rows.Count > 0)
            {
                objResponse.IsError = false;
                objResponse.Message = "Tickets loaded successfully.";
                objResponse.Data = dt;
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "No tickets found.";
                objResponse.Data = new DataTable();
            }

            return objResponse;
        }
        #endregion


        #region Assign Ticket
        public Response Assign(int ticketId, int assignedUserId)
        {
            DataTable userData = objDBUserContext.GetByID(assignedUserId);

            if (userData == null || userData.Rows.Count == 0)
            {
                objResponse.IsError = true;
                objResponse.Message = "Assigned user not found.";
                return objResponse;
            }

            string role = userData.Rows[0]["RoleName"].ToString();

            if (role == "USER")
            {
                objResponse.IsError = true;
                objResponse.Message = "Cannot assign ticket to USER role.";
                return objResponse;
            }

            bool success = objDBTicketContext.Assign(ticketId, assignedUserId);

            if (success)
            {
                objResponse.IsError = false;
                objResponse.Message = "Ticket assigned successfully.";
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "Failed to assign ticket.";
            }

            return objResponse;
        }
        #endregion


        public Response UpdateStatus(int ticketId, string newStatus)
        {
            string[] flow = { "OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED" };

            DataTable dt = objDBTicketContext.GetByID(ticketId);

            if (dt == null || dt.Rows.Count == 0)
            {
                objResponse.IsError = true;
                objResponse.Message = "Ticket not found.";
                return objResponse;
            }

            string currentStatus = dt.Rows[0]["status"].ToString();

            int currentIndex = Array.IndexOf(flow, currentStatus);
            int newIndex = Array.IndexOf(flow, newStatus);

            if (newIndex != currentIndex + 1)
            {
                objResponse.IsError = true;
                objResponse.Message = "Invalid status transition.";
                return objResponse;
            }

            bool success = objDBTicketContext.UpdateStatus(ticketId, newStatus);

            if (success)
            {
                objResponse.IsError = false;
                objResponse.Message = "Status updated successfully.";
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "Failed to update status.";
            }

            return objResponse;
        }


        #region Delete Ticket
        public Response Delete(int ticketId)
        {
            bool success = objDBTicketContext.Delete(ticketId);

            if (success)
            {
                objResponse.IsError = false;
                objResponse.Message = "Ticket deleted successfully.";
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "Failed to delete ticket.";
            }

            return objResponse;
        }
        #endregion
    }
}