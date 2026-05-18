using System.Data.SqlClient;
using System.Data;
using System;
using BeautyParlourApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using BeautyParlourApp.Enums;

namespace BeautyParlourApp.DAL
{
    public class AppointmentDAL
    {

        public static List<AppointmentViewModel> GetAllAppointments(int flag)
        {
            List<AppointmentViewModel> list = new List<AppointmentViewModel>();

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),
        new SqlParameter("@Value1", DBNull.Value),
        new SqlParameter("@Value2", DBNull.Value)
            };

            DataTable dt = DBHelper.ExecuteQuery("sp_GetAppointment", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AppointmentViewModel
                {
                    AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                    CustomerName = row["CustomerName"].ToString(),
                    ServiceName = row["ServiceName"].ToString(),
                    StaffName = row["StaffName"]?.ToString(),
                    AppointmentDate = Convert.ToDateTime(row["AppointmentDate"]),
                    StatusName = row["StatusName"].ToString()
                });
            }

            return list;
        }

        public static List<AppointmentViewModel> GetPendingAppointments()
        {
            List<AppointmentViewModel> list = new List<AppointmentViewModel>();

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", 2),
        new SqlParameter("@Value1", DBNull.Value),
        new SqlParameter("@Value2", DBNull.Value)
            };

            DataTable dt = DBHelper.ExecuteQuery("sp_GetAppointment", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AppointmentViewModel
                {
                    AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                    CustomerName = row["CustomerName"].ToString(),
                    ServiceName = row["ServiceName"].ToString(),
                    StaffName = row["StaffName"]?.ToString(),
                    AppointmentDate = Convert.ToDateTime(row["AppointmentDate"]),
                    StatusName = row["StatusName"].ToString()
                });
            }

            return list;
        }


        public static Appointment GetAppointmentByAppointmentId(int flag,int appointmentId)
        {
            Appointment appointment = null;

            using (SqlConnection con = DBHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAppointment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", flag);
                cmd.Parameters.AddWithValue("@Value1", appointmentId.ToString());
                cmd.Parameters.AddWithValue("@Value2", DBNull.Value);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        appointment = new Appointment
                        {
                            AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                            AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                            ServiceId = Convert.ToInt32(reader["ServiceId"]),
                            StatusId = Convert.ToInt32(reader["StatusId"]),
                            CustomerId= Convert.ToInt32(reader["CustomerId"]),
                            StaffId= Convert.ToInt32(reader["StaffId"]),
                            //ServiceName = reader["ServiceName"].ToString(),
                            //StaffName = reader["StaffName"].ToString(),
                            //CustomerName = reader["CustomerName"].ToString(),
                            //StatusName = reader["StatusName"].ToString()
                        };
                    }
                }
            }

            return appointment;
        }

        public static int BookOrUpdateAppointment(int flag,Appointment appointment)
        {
            SqlParameter outputIdParam = new SqlParameter("@AppointmentId", SqlDbType.Int)
            {
                Direction = ParameterDirection.InputOutput,
                Value = appointment.AppointmentId > 0 ? appointment.AppointmentId : 0
            };


            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Flag", flag),
        outputIdParam, // Add this output param here
        new SqlParameter("@CustomerId", appointment.CustomerId),
        new SqlParameter("@StaffId", (object?)appointment.StaffId ?? DBNull.Value),
        new SqlParameter("@ServiceId", appointment.ServiceId),
        new SqlParameter("@AppointmentDate", appointment.AppointmentDate),
        new SqlParameter("@StatusId", appointment.StatusId)
            };

            int result = DBHelper.ExecuteNonQuery("sp_InsertOrUpdateAppointment", parameters);

            // Get the value returned by OUTPUT parameter
            return Convert.ToInt32(outputIdParam.Value);
        }

        //public static DataTable GetAppointmentsByCustomerId(int flag,int userId)
        //{
        //    SqlParameter[] parameters = new SqlParameter[]
        //    {
        //        new SqlParameter("@Flag", flag),
        //    new SqlParameter("@Value1", userId.ToString()),
        //    new SqlParameter("@Value2", DBNull.Value)
        //    };
        //    return DBHelper.ExecuteQuery("sp_GetAppointment", parameters);
        //}
        public static List<AppointmentViewModel> GetAppointmentsByCustomerId(int flag, int userId)
        {
            List<AppointmentViewModel> appointments = new List<AppointmentViewModel>();

            using (SqlConnection con = DBHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAppointment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", flag);
                cmd.Parameters.AddWithValue("@Value1", userId.ToString());
                cmd.Parameters.AddWithValue("@Value2", DBNull.Value);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        appointments.Add(new AppointmentViewModel
                        {
                            AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                            AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                            //ServiceId = Convert.ToInt32(reader["ServiceId"]),
                            ServiceName = reader["ServiceName"].ToString(),
                            //StaffId = Convert.ToInt32(reader["StaffId"]),
                            StaffName = reader["StaffName"].ToString(),
                            //CustomerId = Convert.ToInt32(reader["CustomerId"]),
                            CustomerName = reader["CustomerName"].ToString(),
                            //StatusId = Convert.ToInt32(reader["StatusId"]),
                            StatusName = reader["StatusName"].ToString()
                        });
                    }
                }
            }

            return appointments;
        }


        public static int UpdateAppointmentStatus(int flag,int appointmentId, int statusId)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@Flag", flag),
            new SqlParameter("@AppointmentId", appointmentId),
            new SqlParameter("@StatusId", statusId)
            };
            return DBHelper.ExecuteNonQuery("sp_InsertOrUpdateAppointment", parameters);
        }


        public static List<SelectListItem> GetAppointmentStatusList()
        {
            var allowed = new[] {
        BeautyParlourApp.Enums.AppointmentStatus.Confirmed,
        BeautyParlourApp.Enums.AppointmentStatus.Completed,
        BeautyParlourApp.Enums.AppointmentStatus.Cancelled
    };

            return allowed.Select(e => new SelectListItem
            {
                Value = ((int)e).ToString(),
                Text = e.ToString()
            }).ToList();
        }
    }
}
