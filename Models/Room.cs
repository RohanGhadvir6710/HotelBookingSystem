namespace dotnetapp.Models
{
    public class Room
    {
        public int RoomID {get;set;}
        public string? RoomNumber {get;set;}
        public string? RoomType {get;set;}
        public string? AvailabilityStatus {get;set;}
        public decimal PricePerNight {get;set;}
        public int Capacity {get;set;}
    }
}