using System;
using System.Collections.Generic;
using System.IO;
using dotnetapp.Models;
using System.Text.Json;
namespace dotnetapp
{
  public class JsonToCsvUsingStreams
  {
     public void Convert()
     {
        try
        {
          List<Customer> customers;

          using (FileStream fs=new FileStream("Customers.json",FileMode.Open,FileAccess.Read))
          using (StreamReader reader =new StreamReader(fs))
          {
            string json=reader.ReadToEnd();
            customers=JsonSerializer.Deserialize<List<Customer>>(json);
          }

          using (FileStream fs =new FileStream("Customers.csv",FileMode.Create,FileAccess.Write))
          using (StreamWriter writer=new StreamWriter(fs))
          {
            writer.WriteLine("CustomerID   Name   Email      MobileNumber");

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
  }  

}
