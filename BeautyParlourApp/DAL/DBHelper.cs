using System.Data;
using System.Data.SqlClient;

namespace BeautyParlourApp.DAL
{
    public class DBHelper
    {
        private static string connStr = "Server=LAPTOP-BN9MIL2A\\SQLEXPRESS;Database=BeautyParlourDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }

        public static int ExecuteNonQuery(string commandText, SqlParameter[] parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(commandText, con)
            {
                CommandType = commandType
            };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            con.Open();
            return cmd.ExecuteNonQuery();
        }


        public static DataTable ExecuteQuery(string commandText, SqlParameter[] parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(commandText, con)
            {
                CommandType = commandType
            };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public static object ExecuteScalar(string commandText, SqlParameter[] parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(commandText, con)
            {
                CommandType = commandType
            };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            con.Open();
            return cmd.ExecuteScalar();
        }


    }
}
