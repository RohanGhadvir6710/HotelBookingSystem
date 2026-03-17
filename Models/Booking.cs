namespace dotnetapp.Models
{
    public class Booking
    {
        public int BookingID {get;set;}
        public int CustomerID {get;set;}
        public int RoomID {get;set;}

        public DateTime CheckInDate {get;set;}
        public DateTime CheckOutDate {get;set;}

        public int NumberOfNights {get;set;}

        public DateTime BookingDate {get;set;}

        public decimal TotalPrice {get;set;}
    }
}