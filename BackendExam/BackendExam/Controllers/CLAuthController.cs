using BackendExam.Models;
using BackendExam.BAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BackendExam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CLAuthController : ControllerBase
    {
        BLAuthHandler objBLAuthHandler = new BLAuthHandler();

        #region LOGIN
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginModel objLoginModel)
        {
            if (objLoginModel == null ||
                string.IsNullOrWhiteSpace(objLoginModel.Email) ||
                string.IsNullOrWhiteSpace(objLoginModel.Password))
            {
                return BadRequest(new { Message = "Email and Password are required." });
            }

            var result = objBLAuthHandler.Login(objLoginModel);

            if (result is Response errorResponse && errorResponse.IsError)
            {
                return Unauthorized(errorResponse);
            }

            return Ok(result); 
        }
        #endregion


        #region CREATE USER (MANAGER ONLY)
        [HttpPost("create-user")]
        [Authorize(Roles = "MANAGER")]
        public IActionResult CreateUser([FromBody] ACD_User objUser)
        {
            if (objUser == null)
            {
                return BadRequest(new { Message = "Invalid user data." });
            }

            objUser.UserID = 0;

            Response response = objBLAuthHandler.InsertUpdate(objUser);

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


        #region GET ALL USERS (MANAGER)
        [HttpGet("getall")]
        [Authorize(Roles = "MANAGER")]
        public IActionResult GetAllUsers()
        {
            Response response = objBLAuthHandler.GetAll();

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