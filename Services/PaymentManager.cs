using System;
using dotnetapp.Models;
using System.Collections.Generic;
using dotnetapp.Util;
using Microsoft.Data.SqlClient;

namespace dotnetapp.Services
{
    public class PaymentManager
    {
        DatabaseUtil util=new DatabaseUtil();
         public void AddPayment(Payment payment)
         {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="INSERT INTO Payment(BookingID,PaymentDate,Amount,PaymentStatus) VALUES (@BookingID,@PaymentDate,@Amount,@PaymentStatus)";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                    
                    cmd.Parameters.AddWithValue("@BookingID",payment.BookingID);
                    cmd.Parameters.AddWithValue("@PaymentDate",payment.PaymentDate);
                    cmd.Parameters.AddWithValue("@Amount",payment.Amount);
                    cmd.Parameters.AddWithValue("@PaymentStatus",payment.PaymentStatus);
                    
                    
                    

                    cmd.ExecuteNonQuery();
                    System.Console.WriteLine($"Payment added successfully. Total Amount :   ${payment.Amount:F2}");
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

         public void ViewAllPayments()
         {
             try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM Payment p INNER JOIN Booking b ON p.BookingID=b.BookingID";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            System.Console.WriteLine("No Payment is Present");
                            return;
                        }
                        System.Console.WriteLine("All Payments: ");
                        System.Console.WriteLine("--------------------------------------------");
                        System.Console.WriteLine("PaymentID       BookingID      PaymentDate       Amount        Status");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["PaymentID"])}   {Convert.ToInt32(reader["BookingID"])}  {Convert.ToDateTime(reader["PaymentDate"])}    {Convert.ToDecimal(reader["Amount"])}    {reader["Status"]}");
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

          public void UpdatePaymentStatus(int paymentId,string paymentStatus)
         {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="UPDATE TABLE Payment SET PaymentStatus=@PaymentStatus WHERE PaymentID=@PaymentID";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                    
                    cmd.Parameters.AddWithValue("@PaymentStatus",paymentStatus);
                    cmd.Parameters.AddWithValue("@PaymentID",paymentId);
                    
                    
                    
                    

                  int rows=  cmd.ExecuteNonQuery();
                  if(rows>0)
                  {

                    System.Console.WriteLine($"Payment updated successfully.");
                  }
                  else 
                  {
                    System.Console.WriteLine($"Invalid PaymentID!.");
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
