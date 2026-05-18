using BeautyParlourApp.Models;
using System.Data.SqlClient;
using System.Data;
using System;

namespace BeautyParlourApp.DAL
{
    public class UserDAL
    {

        public static int RegisterUser(Users user, int flag)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),
        new SqlParameter("@UserId", user.UserId),
        new SqlParameter("@Username", user.Username),
        new SqlParameter("@PasswordHash", user.PasswordHash),
        new SqlParameter("@Email", user.Email),
        new SqlParameter("@RoleId", user.RoleId),
        new SqlParameter("@RequestedRole", user.RequestedRole ?? (object)DBNull.Value),
        new SqlParameter("@IsApproved", user.IsApproved),
        new SqlParameter("@CreatedAt", user.CreatedAt)
            };

            return DBHelper.ExecuteNonQuery("sp_InsertOrUpdateUser", parameters);
        }
        public static int UpdateUser(Users user, int flag)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),
        new SqlParameter("@UserId", user.UserId),
        new SqlParameter("@Username", user.Username),
        new SqlParameter("@PasswordHash", user.PasswordHash),
        new SqlParameter("@Email", user.Email),
        new SqlParameter("@RoleId", user.RoleId),
        new SqlParameter("@RequestedRole", user.RequestedRole ?? (object)DBNull.Value),
        new SqlParameter("@IsApproved", user.IsApproved),
        new SqlParameter("@CreatedAt", DBNull.Value)
            };

            return DBHelper.ExecuteNonQuery("sp_InsertOrUpdateUser", parameters);
        }
        public static Users GetUserByEmail(int flag,string email)
        {
            //string query = "SELECT * FROM Users WHERE Username = @Username";
            SqlParameter[] parameters = new SqlParameter[]
{
    new SqlParameter("@Flag", flag),
    new SqlParameter("@Value", email ?? (object)DBNull.Value),
    new SqlParameter("@Value1", DBNull.Value),
    new SqlParameter("@Value2", DBNull.Value)
};

            DataTable dt = DBHelper.ExecuteQuery("sp_GetUsers", parameters);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new Users
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = row["Username"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                Email = row["Email"].ToString(),
                RoleId = Convert.ToInt32(row["RoleId"]),
                RequestedRole = row["RequestedRole"] == DBNull.Value ? null : row["RequestedRole"].ToString(),
                IsApproved = Convert.ToBoolean(row["IsApproved"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }
        public static Users AuthenticateUser(string username, string passwordHash)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@Username", username),
            new SqlParameter("@PasswordHash", passwordHash)
            };
            DataTable dt = DBHelper.ExecuteQuery("sp_AuthenticateUser", parameters);

            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new Users
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = row["Username"].ToString(),
                Email = row["Email"].ToString(),
                RoleId = Convert.ToInt32(row["RoleId"]),
                RequestedRole = row["RequestedRole"]?.ToString(),
                IsApproved = Convert.ToBoolean(row["IsApproved"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }
        public static List<Users> GetStaffList(int flag,string IsApproved)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),  // Use a flag that indicates 'get pending staff'
        new SqlParameter("@Value", IsApproved),
        new SqlParameter("@Value1", DBNull.Value),
        new SqlParameter("@Value2", DBNull.Value)
            };

            DataTable dt = DBHelper.ExecuteQuery("sp_GetUsers", parameters);
            List<Users> users = new List<Users>();

            foreach (DataRow row in dt.Rows)
            {
                users.Add(new Users
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    Username = row["Username"].ToString(),
                    PasswordHash = row["PasswordHash"].ToString(),
                    Email = row["Email"].ToString(),
                    RoleId = Convert.ToInt32(row["RoleId"]),
                    RequestedRole = row["RequestedRole"] == DBNull.Value ? null : row["RequestedRole"].ToString(),
                    IsApproved = Convert.ToBoolean(row["IsApproved"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                });
            }

            return users;
        }
        public static Users GetUserbyID(int flag, int userID)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),  // Use a flag that indicates 'get pending staff'
        new SqlParameter("@Value", userID.ToString()),
        new SqlParameter("@Value1", DBNull.Value),
        new SqlParameter("@Value2", DBNull.Value)
            };

            DataTable dt = DBHelper.ExecuteQuery("sp_GetUsers", parameters);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new Users
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = row["Username"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                Email = row["Email"].ToString(),
                RoleId = Convert.ToInt32(row["RoleId"]),
                RequestedRole = row["RequestedRole"] == DBNull.Value ? null : row["RequestedRole"].ToString(),
                IsApproved = Convert.ToBoolean(row["IsApproved"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }

    }
}
