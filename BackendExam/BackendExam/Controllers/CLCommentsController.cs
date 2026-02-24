using BackendExam.Models;
using BackendExam.BAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BackendExam.Controllers
{
    [ApiController]
    [Authorize]
    public class CLCommentController : ControllerBase
    {
        BLCommentHandler objBLCommentHandler = new BLCommentHandler();

        #region Add Comment
        [HttpPost("tickets/{id}/comments")]
        public IActionResult AddComment(int id, [FromBody] string text)
        {
            Response response = objBLCommentHandler.Insert(id, text, User);
            return response.IsError ? BadRequest(response) : StatusCode(201, response);
        }
        #endregion


        #region Get Comments
        [HttpGet("tickets/{id}/comments")]
        public IActionResult GetComments(int id)
        {
            Response response = objBLCommentHandler.GetByTicket(id);
            return response.IsError ? BadRequest(response) : Ok(response);
        }
        #endregion


        #region Edit Comment
        [HttpPatch("comments/{id}")]
        public IActionResult EditComment(int id, [FromBody] string text)
        {
            Response response = objBLCommentHandler.Update(id, text, User);
            return response.IsError ? BadRequest(response) : Ok(response);
        }
        #endregion


        #region Delete Comment
        [HttpDelete("comments/{id}")]
        public IActionResult DeleteComment(int id)
        {
            Response response = objBLCommentHandler.Delete(id, User);
            return response.IsError ? BadRequest(response) : Ok(response);
        }
        #endregion
    }
}