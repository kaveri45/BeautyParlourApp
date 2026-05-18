using System.Data.SqlClient;
using System.Data;
using System.Xml.Linq;
using BeautyParlourApp.Models;

namespace BeautyParlourApp.DAL
{
    public class ServiceDAL
    {
        public static int InsertOrUpdateService(int flag,Service service)
        {
            SqlParameter serviceIdParam = new SqlParameter("@ServiceId", SqlDbType.Int)
            {
                Direction = ParameterDirection.InputOutput,
                Value = service.ServiceId == 0 ? DBNull.Value : service.ServiceId
            };

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),
        serviceIdParam,
        new SqlParameter("@Name", service.Name),
        new SqlParameter("@Description", service.Description),
        new SqlParameter("@Price", service.Price),
        new SqlParameter("@DurationMinutes", service.DurationMinutes)
            };

            DBHelper.ExecuteNonQuery("sp_InsertOrUpdateService", parameters);

            return serviceIdParam.Value != DBNull.Value ? Convert.ToInt32(serviceIdParam.Value) : -1;


        }

        public static List<Service> GetServices(int flag,string? Value)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),
        new SqlParameter("@Value", Value),
        new SqlParameter("@Value1", DBNull.Value),
        new SqlParameter("@Value2", DBNull.Value)
            };

            DataTable dt = DBHelper.ExecuteQuery("sp_GetServices", parameters);
            List<Service> services = new List<Service>();

            foreach (DataRow row in dt.Rows)
            {
                services.Add(new Service
                {
                    ServiceId = Convert.ToInt32(row["ServiceId"]),
                    Name = row["Name"].ToString(),
                    Description = row["Description"] == DBNull.Value ? null : row["Description"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    DurationMinutes = Convert.ToInt32(row["DurationMinutes"])
                });
            }

            return services;
        }


        public static int DeleteService(int serviceId)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@ServiceId", serviceId)
            };

            object result = DBHelper.ExecuteScalar("sp_DeleteService", parameters);
            return result != null ? Convert.ToInt32(result) : -1;
        }


    }
}
