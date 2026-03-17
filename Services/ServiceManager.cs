using Microsoft.Data.SqlClient;
using dotnetapp.Models;
using dotnetapp.Util;
namespace dotnetapp.Services
{
    public class ServiceManager
    {
        DatabaseUtil util=new DatabaseUtil();
        public void AddService(Service service)
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="INSERT INTO Service(ServiceName,ServicePrice) VALUES (@ServiceName,@ServicePrice)";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    
                    cmd.Parameters.AddWithValue("@ServiceName",service.ServiceName);
                   // cmd.Parameters.AddWithValue("@ServicePrice",service.ServicePrice);
                   cmd.Parameters.Add("@ServicePrice", System.Data.SqlDbType.Decimal).Value = service.ServicePrice;
                    
                    connection.Open();

                    cmd.ExecuteNonQuery();
                    System.Console.WriteLine("Service added successfully.");
                }
            }catch(SqlException ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }
            catch(Exception ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }
        }

        public void ViewAllServices()
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM Service";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            System.Console.WriteLine("No Services Available");
                            return;
                        }
                        System.Console.WriteLine("Available Services: ");
                        System.Console.WriteLine("--------------------------------------------");
                        System.Console.WriteLine("ServiceID       Name      Price      ");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["ServiceID"])} {reader["ServiceName"]} {Convert.ToDecimal(reader["ServicePrice"])}");
                        }
                   }
                    
                }
            }catch(SqlException ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }
            catch(Exception ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }
        }
    }
}
