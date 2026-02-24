using BackendExam.Models;
using BackendExam.BAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BackendExam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CLTicketController : ControllerBase
    {
        BLTicketHandler objBLTicketHandler = new BLTicketHandler();

        #region CREATE TICKET (USER, MANAGER)
        [HttpPost]
        [Authorize(Roles = "USER,MANAGER")]
        public IActionResult CreateTicket([FromBody] TicketModel objTicket)
        {
            if (objTicket == null)
            {
                return BadRequest(new { Message = "Invalid ticket data." });
            }

            Response response = objBLTicketHandler.Insert(objTicket, User);

            if (!response.IsError)
            {
                return StatusCode(201, response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        #endregion


        #region GET TICKETS (ROLE BASED)
        [HttpGet]
        public IActionResult GetTickets()
        {
            Response response = objBLTicketHandler.GetAll(User);

            if (!response.IsError)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        #endregion


        #region ASSIGN TICKET (MANAGER, SUPPORT)
        [HttpPatch("{id}/assign")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public IActionResult AssignTicket(int id, [FromQuery] int assignedUserId)
        {
            if (id <= 0 || assignedUserId <= 0)
            {
                return BadRequest(new { Message = "Invalid ticket or user ID." });
            }

            Response response = objBLTicketHandler.Assign(id, assignedUserId);

            if (!response.IsError)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        #endregion


        #region UPDATE STATUS (MANAGER, SUPPORT)
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public IActionResult UpdateStatus(int id, [FromQuery] string newStatus)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(newStatus))
            {
                return BadRequest(new { Message = "Invalid status update data." });
            }

            Response response = objBLTicketHandler.UpdateStatus(id, newStatus);

            if (!response.IsError)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        #endregion


        #region DELETE TICKET (MANAGER)
        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public IActionResult DeleteTicket(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Invalid ticket ID." });
            }

            Response response = objBLTicketHandler.Delete(id);

            if (!response.IsError)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        #endregion
    }
}