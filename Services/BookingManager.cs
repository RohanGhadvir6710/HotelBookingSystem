using System;
using dotnetapp.Models;
using System.Collections.Generic;
using dotnetapp.Util;
using Microsoft.Data.SqlClient;

namespace dotnetapp.Services
{
    public class BookingManager
    {   
        DatabaseUtil util=new DatabaseUtil();
        public void ViewBookingsByDate(DateTime date)
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM Booking b INNER JOIN Customer c ON b.CustomerID=c.CustomerID INNER JOIN Room r ON b.RoomID=r.RoomID    WHERE CheckInDate=date OR CheckOutDate=date";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            System.Console.WriteLine("No Booking Service is Present");
                            return;
                        }
                        System.Console.WriteLine($"Bookings for Date: {date}");
                        System.Console.WriteLine("--------------------------------------------");
                        System.Console.WriteLine("BookingID      CustomerID       Room        CheckIn      CheckOut       Nights        Total");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["BookingID"])} {Convert.ToInt32(reader["CustomerID"])}  {Convert.ToInt32(reader["RoomID"])}    {Convert.ToDateTime(reader["CheckInDate"])}        {Convert.ToDateTime(reader["CheckOutDate"])}           {Convert.ToInt32(reader["NumberOfNights"])}         {Convert.ToDecimal(reader["TotalPrice"]):F2}");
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

        public void AddBooking(Booking booking)
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="INSERT INTO Booking(CustomerID,RoomID,BookingDate,CheckInDate,CheckOutDate,NumberOfNights,TotalPrice) VALUES (@CustomerID,@RoomID,@BookingDate,@CheckInDate,@CheckOutDate,@NumberOfNights,@TotalPrice)";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                    
                    cmd.Parameters.AddWithValue("@CustomerID",booking.CustomerID);
                    cmd.Parameters.AddWithValue("@RoomID",booking.RoomID);
                    cmd.Parameters.AddWithValue("@BookingDate",booking.BookingDate);
                    cmd.Parameters.AddWithValue("@CheckInDate",booking.CheckInDate);
                    cmd.Parameters.AddWithValue("@CheckOutDate",booking.CheckOutDate);
                    cmd.Parameters.AddWithValue("@NumberOfNights",booking.NumberOfNights);
                    cmd.Parameters.AddWithValue("@TotalPrice",booking.TotalPrice);
                    
                    
                    

                    cmd.ExecuteNonQuery();
                    System.Console.WriteLine($"Booking added successfully. Total nights: {booking.NumberOfNights}, Total Price: ${booking.TotalPrice:F2}");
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

        public void ViewAllBookings()
        {
             try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM Booking b INNER JOIN Customer c ON b.CustomerID=c.CustomerID INNER JOIN Room r ON b.RoomID=r.RoomID";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            System.Console.WriteLine("No Booking Service is Present");
                            return;
                        }
                        System.Console.WriteLine("All Hotel Bookings: ");
                        System.Console.WriteLine("--------------------------------------------");
                        System.Console.WriteLine("BookingID      CustomerID       Room        CheckIn      CheckOut       Nights        Total");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["BookingID"])} {Convert.ToInt32(reader["CustomerID"])}  {Convert.ToInt32(reader["RoomID"])}    {Convert.ToDateTime(reader["CheckInDate"])}        {Convert.ToDateTime(reader["CheckOutDate"])}           {Convert.ToInt32(reader["NumberOfNights"])}         {Convert.ToDecimal(reader["TotalPrice"]):F2}");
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
