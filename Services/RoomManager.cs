using dotnetapp.Models;
using System.Collections.Generic;
using dotnetapp.Util;
using Microsoft.Data.SqlClient;
using System;
using dotnetapp.Exceptions;
namespace dotnetapp.Services
{
    public class RoomManager
    {   
        DatabaseUtil util=new DatabaseUtil();
        public void ViewAllRooms()
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM Room";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            System.Console.WriteLine("No Rooms Available");
                            return;
                        }
                        System.Console.WriteLine("Available Rooms: ");
                        System.Console.WriteLine("-----------------------------------------------------------------------------------");
                        System.Console.WriteLine("RoomID     RoomNo    Type    Price/Night     Capacity     Status    ");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["RoomID"])} {reader["RoomNumber"]} {reader["RoomType"]} {Convert.ToDecimal(reader["PricePerNight"])} {Convert.ToInt32(reader["Capacity"])} {reader["AvailabilityStatus"]}");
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

        public void DeleteRoomById(int roomId)
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="DELETE FROM Room WHERE RoomID=@RoomID";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   cmd.Parameters.AddWithValue("@RoomID",roomId);

                    int rows=cmd.ExecuteNonQuery();

                    if(rows==0)
                    {
                        System.Console.WriteLine($"No Room with RoomID {roomId} found!");
                        return;
                    }

                    System.Console.WriteLine("Room deleted successfully.");

                }
            }
            catch(RoomNotFoundException ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }            
            catch(SqlException ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }
            catch(Exception ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
                
            }
        }

        public void SearchRoomByType(string roomType)
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM Room WHERE RoomType=@RoomType";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   cmd.Parameters.AddWithValue("@RoomType",roomType);

                    using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            System.Console.WriteLine($"No Rooms Available for RoomType {roomType}");
                            return;
                        }
                        System.Console.WriteLine("Available Rooms: ");
                        System.Console.WriteLine("-----------------------------------------------------------------------------------");
                        System.Console.WriteLine("RoomID     RoomNo    Type    Price/Night     Capacity     Status    ");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["RoomID"])} {reader["RoomNumber"]} {reader["RoomType"]} {Convert.ToDecimal(reader["PricePerNight"])} {Convert.ToInt32(reader["Capacity"])} {reader["AvailabilityStatus"]}");
                        }
                   }
                    
                }
            }
            catch(RoomNotFoundException ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }            
            catch(SqlException ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
            }
            catch(Exception ex)
            {
                System.Console.WriteLine($"Error : {ex.Message}");
                
            }
        }

        public void AddRoom(Room room)
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="INSERT INTO Room(RoomNumber,RoomType,PricePerNight,Capacity,AvailabilityStatus) VALUES (@RoomNumber,@RoomType,@PricePerNight,@Capacity,@AvailabilityStatus)";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                    
                    cmd.Parameters.AddWithValue("@RoomNumber",room.RoomNumber);
                    cmd.Parameters.AddWithValue("@RoomType",room.RoomType);
                    cmd.Parameters.AddWithValue("@PricePerNight",room.PricePerNight);
                    cmd.Parameters.AddWithValue("@Capacity",room.Capacity);
                    cmd.Parameters.AddWithValue("@AvailabilityStatus",room.AvailabilityStatus);

                    cmd.ExecuteNonQuery();
                    System.Console.WriteLine("Room added successfully.");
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
