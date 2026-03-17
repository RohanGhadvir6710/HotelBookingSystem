using dotnetapp.Exceptions;
using dotnetapp.Models;
using dotnetapp.Util;
using Microsoft.Data.SqlClient;
namespace dotnetapp.Services
{
    public class CustomerManager
    { 
        DatabaseUtil util=new DatabaseUtil();
        public void AddCustomer(Customer customer)
        {
           try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="INSERT INTO Customer(Name,Email,MobileNumber) VALUES (@Name,@Email,@MobileNumber)";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                    
                    cmd.Parameters.AddWithValue("@Name",customer.Name);
                    cmd.Parameters.AddWithValue("@Email",customer.Email);
                    cmd.Parameters.AddWithValue("@MobileNumber",customer.MobileNumber);
                    
                    

                    cmd.ExecuteNonQuery();
                    System.Console.WriteLine("Customer added successfully.");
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

        public void ViewAllCustomers()
        {
            try
            {
                using (SqlConnection connection =new SqlConnection(util.ConnectionString))
                {
                    string query ="SELECT * FROM Customer";
                    SqlCommand cmd=new SqlCommand(query,connection);
                    connection.Open();
                   
                   using(SqlDataReader reader=cmd.ExecuteReader())
                   {
                        if(!reader.HasRows)
                        {
                            throw new CustomerNotFoundException("No Customer is Present!");
                           
                        }
                        System.Console.WriteLine("Registered Customers: ");
                        System.Console.WriteLine("--------------------------------------------");
                        System.Console.WriteLine("CustomerID       Name      Email                         Mobile Number");
                        while(reader.Read())
                        {                              
                        System.Console.WriteLine($"{Convert.ToInt32(reader["CustomerID"])} {reader["Name"]} {reader["Email"]}           {reader["MobileNumber"]}");
                        }
                   }
                    
                }
            }catch(CustomerNotFoundException ex)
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
    }
    
}
