using BackendExam.DAL;
using BackendExam.Helpers;
using BackendExam.Models;
using System.Data;

namespace BackendExam.BAL
{
    public class BLAuthHandler
    {
        public readonly IConfiguration _config;
        DBAuthContext objDBUserContext = new DBAuthContext();
        Response objResponse = new Response();
        JWTHelper objJWTHelper = new JWTHelper();

        public object Login(LoginModel objLoginModel)
        {
            if (objLoginModel == null ||string.IsNullOrWhiteSpace(objLoginModel.Email) ||string.IsNullOrWhiteSpace(objLoginModel.Password))
            {
                objResponse.IsError = true;
                objResponse.Message = "Invalid login data.";
                return objResponse;
            }

            DataTable data = objDBUserContext.Login(objLoginModel.Email);

            if (data == null)
            {
                objResponse.IsError = true;
                objResponse.Message = "Database error occurred during login. Check server logs.";
                return objResponse;
            }

            if (data.Rows.Count == 0)
            {
                objResponse.IsError = true;
                objResponse.Message = "Invalid email or password.";
                return objResponse;
            }

            try
            {
                DataRow row = data.Rows[0];

                int userId = Convert.ToInt32(row["UserID"]);
                string email = row["Email"].ToString();
                string hashedPassword = row["Password"].ToString();
                string role = row["RoleName"].ToString();

                bool isValid = BCrypt.Net.BCrypt.Verify(
                    objLoginModel.Password,
                    hashedPassword
                );

                if (!isValid)
                {
                    objResponse.IsError = true;
                    objResponse.Message = "Invalid email or password.";
                    return objResponse;
                }

                string token = JWTHelper.GenerateJWTToken(
                    email,
                    userId,
                    role
                );

                return new
                {
                    token = token
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login Error: {ex.Message}");
                objResponse.IsError = true;
                objResponse.Message = $"Login processing error: {ex.Message}";
                return objResponse;
            }
        }

        public Response InsertUpdate(ACD_User objUser)
        {
            if (objUser == null)
            {
                objResponse.IsError = true;
                objResponse.Message = "Invalid user data.";
                return objResponse;
            }

            objUser.Password = BCrypt.Net.BCrypt.HashPassword(objUser.Password);


            bool success = objDBUserContext.InsertUpdate(objUser);

            if (success)
            {
                objResponse.IsError = false;
                objResponse.Message = "User saved successfully.";
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "Failed to save user.";
            }

            return objResponse;
        }

        public Response GetAll()
        {
            DataTable dt = objDBUserContext.GetData();

            if (dt != null && dt.Rows.Count > 0)
            {
                objResponse.IsError = false;
                objResponse.Message = "Users loaded successfully.";
                objResponse.Data = dt;
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "No user records found.";
                objResponse.Data = new DataTable();
            }

            return objResponse;
        }

        public Response GetByID(int userId)
        {
            DataTable dt = objDBUserContext.GetByID(userId);

            if (dt != null && dt.Rows.Count > 0)
            {
                objResponse.IsError = false;
                objResponse.Message = "User loaded successfully.";
                objResponse.Data = dt;
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "User not found.";
                objResponse.Data = new DataTable();
            }

            return objResponse;
        }

        public Response Delete(int userId)
        {
            bool success = objDBUserContext.Delete(userId);

            if (success)
            {
                objResponse.IsError = false;
                objResponse.Message = "User deleted successfully.";
            }
            else
            {
                objResponse.IsError = true;
                objResponse.Message = "Failed to delete user.";
            }

            return objResponse;
        }
    }
}

