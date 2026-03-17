using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using dotnetapp.Models;
namespace dotnetapp
{
  public class RoomFileHandler
  {
     public void AddRoomToFile()
     {
      try
      {
         string json=@"{
            ""RoomID"":201,
            ""RoomNumber"":""501"",
            ""RoomType"":""Deluxe"",
            ""PricePerNight"":3500.00,
            ""Capacity"":3,
            ""AvailabilityStatus"":""Available""
         }";

         Room room =JsonSerializer.Deserialize<Room>(json);

         string path="RoomData.txt";

         string roomData=$"{room.RoomID},{room.RoomNumber},{room.RoomType},{room.PricePerNight},{room.Capacity},{room.AvailabilityStatus}";

         using (StreamWriter writer=new StreamWriter(path,true))
         {
            writer.WriteLine(roomData);
         }

         System.Console.WriteLine("Room Added successfully.");
      }catch(Exception ex)
      {
         System.Console.WriteLine($"Error writing to file: {ex.Message}");
      }
     }

        public void SaveFileAndDirectoryInfoToFile()
     {
        try{
            string filePath="RoomData.txt";
            string reportpath="RoomInfoReport.txt";

            FileInfo fileInfo=new FileInfo(filePath);
            DirectoryInfo dirInfo=new DirectoryInfo(Directory.GetCurrentDirectory());

            using (StreamWriter writer =new StreamWriter(reportpath,false))
            {
               writer.WriteLine("====== Room File and Directory Report =======");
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
            }
        }catch(Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
     }
  }  

}
