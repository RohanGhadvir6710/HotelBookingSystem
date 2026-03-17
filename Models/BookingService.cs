namespace dotnetapp.Models
{
    public class BookingService
    {
        public int BookingServiceID {get;set;}
        public int BookingID {get;set;}
        public int ServiceID {get;set;}
        public int Quantity {get;set;}

        public decimal TotalServicePrice {get;set;}

        
    }
}