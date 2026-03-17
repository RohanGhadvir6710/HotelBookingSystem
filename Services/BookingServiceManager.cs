using dotnetapp.Models;
using dotnetapp.Util;
using Microsoft.Data.SqlClient;

namespace dotnetapp.Services
{
    public class BookingServiceManager
    {
         DatabaseUtil util=new DatabaseUtil();
        public void AddBookingService(BookingService bookingService)
        {
             try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="INSERT INTO BookingService(BookingID,ServiceID,Quantity,TotalServicePrice) VALUES (@BookingID,@ServiceID,@Quantity,@TotalServicePrice)";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                    cmd.Parameters.AddWithValue("@BookingID",bookingService.BookingID);
                    cmd.Parameters.AddWithValue("@ServiceID",bookingService.ServiceID);
                    cmd.Parameters.AddWithValue("@Quantity",bookingService.Quantity);
                    cmd.Parameters.AddWithValue("@TotalServicePrice",bookingService.TotalServicePrice);
                    
                    
                    

                    cmd.ExecuteNonQuery();
                    System.Console.WriteLine($"Booking service added successfully. Total Service Price : ${bookingService.TotalServicePrice:F2}");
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

        public void ViewAllBookingServices()
        {
             try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM BookingService bs INNER JOIN Service s ON bs.ServiceID=s.ServiceID INNER JOIN Booking b ON bs.BookingID=b.BookingID";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            System.Console.WriteLine("No Booking Service is Present");
                            return;
                        }
                        System.Console.WriteLine("All Booking Services: ");
                        System.Console.WriteLine("--------------------------------------------");
                        System.Console.WriteLine("BookingServiceID       BookingID      ServiceID       Quantity        TotalServicePrice");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["BookingServiceID"])} {Convert.ToInt32(reader["BookingID"])}  {Convert.ToInt32(reader["ServiceID"])}    {Convert.ToInt32(reader["Quantity"])}    {Convert.ToDecimal(reader["TotalServicePrice"])}");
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
