using System;
using System.Collections.Generic;
using dotnetapp.Models;
using System.IO;
using System.Text.Json;
namespace dotnetapp
{
  public class CustomerFileHandler
  {
        public void AddCustomerToFile()
     {
        try{
          string json=File.ReadAllText("Customers.json");

          List<Customer> customers=JsonSerializer.Deserialize<List<Customer>>(json);

          using (StreamWriter writer=new StreamWriter("CustomerData.txt",false))
          {
            foreach(var c in customers)
            {
              writer.WriteLine($"{c.CustomerID}, {c.Name}, {c.Email}, {c.MobileNumber}");

            }
          }
        }catch(Exception ex)
        {
          System.Console.WriteLine(ex.Message);
        }
     }

     public void SaveFileAndDirectoryInfoToFile()
     {
        try{
            string filePath="CustomerData.txt";
            string reportpath="CustomerInfoReport.txt";

            FileInfo fileInfo=new FileInfo(filePath);
            DirectoryInfo dirInfo=new DirectoryInfo(Directory.GetCurrentDirectory());

            using (StreamWriter writer =new StreamWriter(reportpath,false))
            {
               writer.WriteLine("====== Customer File and Directory Report =======");
               writer.WriteLine($"File Name: {fileInfo.Name}");
               writer.WriteLine($"File Path: {fileInfo.FullName}");
               writer.WriteLine($"File Size: {fileInfo.Length} bytes");
               writer.WriteLine($"Created On: {fileInfo.CreationTime}");
               writer.WriteLine($"Last Modified: {fileInfo.LastWriteTime}");
               writer.WriteLine();

               writer.WriteLine("--- Directory Information ---");
               writer.WriteLine($"Directory Name: {dirInfo.Name}");
               writer.WriteLine($"Full Path: {dirInfo.FullName}");
               writer.WriteLine($"Created On: {dirInfo.CreationTime}");

               int fileCount=dirInfo.GetFiles().Length;
               int dirCount=dirInfo.GetDirectories().Length;
               
               writer.WriteLine($"Contains {fileCount} files and {dirCount} subdirectories.");
               writer.WriteLine();

               List<Customer> customers=new List<Customer>()
               {
                  new Customer
                  {
                     CustomerID=101,
                     Name="John Doe",
                     Email="john.doe@example.com",
                     MobileNumber="9876543210"
                  },
                  new Customer
                  {
                     CustomerID=102,
                     Name="Jane Smith",
                     Email="jane.smith@example.com",
                     MobileNumber="9876543210"
                  },
                  new Customer
                  {
                     CustomerID=103,
                     Name="David Johnson",
                     Email="david.johnson@example.com",
                     MobileNumber="9876543210"
                  },
               };

               string json=JsonSerializer.Serialize(customers,new JsonSerializerOptions
               {
                  WriteIndented=true
               });

               File.WriteAllText("Customer.json",json);
            }
        }catch(Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
     }
  }  

}
