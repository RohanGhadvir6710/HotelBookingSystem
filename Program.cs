using System;
using System.Runtime.ConstrainedExecution;
using dotnetapp.Models;
using dotnetapp.Services;

namespace dotnetapp
{
    public class Program
    {
        private static RoomManager roomManager = new RoomManager();
        private static CustomerManager customerManager=new CustomerManager();
        private static ServiceManager serviceManager=new ServiceManager();
        private static BookingManager bookingManager=new BookingManager();
        private static BookingServiceManager bookingServiceManager=new BookingServiceManager();
        private static PaymentManager paymentManager=new PaymentManager();
        public static void Main(string[] args)
        {
            Console.Clear();
            while (true)
            {   
                Console.ForegroundColor=ConsoleColor.Green;
                System.Console.WriteLine("====================================");
                System.Console.WriteLine("       HOTEL BOOKING MAIN MENU        ");
                System.Console.WriteLine("====================================");
                Console.ResetColor();
                System.Console.WriteLine("1. Manage Rooms");
                System.Console.WriteLine("2. Manage Services");
                System.Console.WriteLine("3. Manage Customers");
                System.Console.WriteLine("4. Manage Bookings");
                System.Console.WriteLine("5. Manage Payments");
                System.Console.WriteLine("6. Manage Booking Services");
                System.Console.WriteLine("7. Exit");
                System.Console.WriteLine("====================================");

                Console.Write("Enter your choice (1-7): ");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int choice))
                {
                    System.Console.WriteLine("Invalid Choice Entered! ");
                    return;
                }

                switch (choice)
                {
                    case 1:
                        RoomManagementMenu();
                        break;
                    case 2:
                        ServiceManagementMenu();
                        break;
                    case 3:
                        CustomerManagementMenu();
                        break;
                    case 4:
                        BookingManagementMenu();
                        break;
                    case 5:
                        PaymentManagementMenu();
                        break;
                    case 6:
                        BookingServiceManagementMenu();
                        break;
                    case 7:
                        Console.ForegroundColor=ConsoleColor.Yellow;
                        System.Console.WriteLine("\nThank You For Using Hotel Booking System...");
                        Console.ResetColor();
                        return;
                    default:
                        System.Console.WriteLine("Invalid Choice Entered");
                        break;
                }
            }
        }

        public static void AddRoomFlow()
        {
            System.Console.Write("Enter Room Number: ");
            string? roomNumber = Console.ReadLine();


            System.Console.Write("Enter Room Type( Standard/Deluxe/Suite): ");
            string? type = Console.ReadLine();

            System.Console.Write("Enter Price Per Night: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            System.Console.Write("Enter Maximum Capacity: ");
            int capacity = int.Parse(Console.ReadLine()??"");

            System.Console.Write("Enter Availability Status ( Available/Occupied/Maintenance): ");
            string? availability = Console.ReadLine();

            Room room = new Room
            {
                RoomNumber = roomNumber,
                RoomType = type,
                PricePerNight = price,
                Capacity = capacity,
                AvailabilityStatus = availability
            };

            roomManager.AddRoom(room);
        }
        public static void SearchRoomByTypeFlow()
        {
            System.Console.Write("Enter Room Type to Search: ");
            string? roomType = Console.ReadLine();
            roomManager.SearchRoomByType(roomType??"");
        }

        public static void DeleteRoomByIDFlow()
        {
            System.Console.Write("Enter Room ID to Delete: ");
            string? IdInput = Console.ReadLine();

            if (!int.TryParse(IdInput, out int roomId))
            {
                System.Console.WriteLine("Invalid RoomId Entered! ");
                return;
            }

            roomManager.DeleteRoomById(roomId);
        }

       

        public static void RoomManagementMenu()
        {   
            Console.ForegroundColor=ConsoleColor.Blue;
            System.Console.WriteLine("---- ROOM MANAGEMENT MENU ----");
            Console.ResetColor();
            System.Console.WriteLine("1. Add New Room");
            System.Console.WriteLine("2. View All Rooms");
            System.Console.WriteLine("3. Search Room By Type");
            System.Console.WriteLine("4. Delete Rooom By ID");
            System.Console.WriteLine("5. Back to Main Menu");
            Console.Write("Enter your choice (1-5): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                System.Console.WriteLine("Invalid Choice Entered! ");
                return;
            }

            switch (choice)
            {
                case 1:
                AddRoomFlow();
                    break;
                case 2:
                    roomManager.ViewAllRooms();
                    break;
                case 3:
                SearchRoomByTypeFlow();
                    break;
                case 4:
                DeleteRoomByIDFlow();
                    break;
                case 5:
                System.Console.WriteLine("Returning Back to Main Menu...");
                    return;
                default:
                System.Console.WriteLine("Invalid Option Choosen");
                    break;
            }


        }
        public static void ServiceManagementMenu()
        {
            Console.ForegroundColor=ConsoleColor.Blue;
            System.Console.WriteLine("---- HOTEL SERVICES MENU ---");
            Console.ResetColor();
            System.Console.WriteLine("1. Add New Service");
            System.Console.WriteLine("2. View All Services");
            System.Console.WriteLine("3. Back to Main Menu");
            Console.Write("Enter your choice (1-3): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                System.Console.WriteLine("Invalid Choice Entered! ");
                return;
            }

            switch (choice)
            {
                case 1:
                    AddServiceFlow();
                    break;
                case 2:
                serviceManager.ViewAllServices();
                    break;
                case 3:
                    System.Console.WriteLine("Returning Back to Main Menu...");
                    return;
                default:
                System.Console.WriteLine("Invalid Option Choosen");
                    break;
            }
        }

        public static void AddServiceFlow()
        {
            System.Console.Write("Enter Service Name (Spa/Laundry/Restaurant/Gym): ");
            string? service=Console.ReadLine();

            System.Console.Write("Enter Service Price: ");
            Decimal price =Decimal.Parse(Console.ReadLine()??"");

            serviceManager.AddService(new Service {
                ServiceName=service,
                ServicePrice=price
            });
        } 

        public static void AddCustomerFlow()
        {
            System.Console.Write("Enter Customer Name: ");
            string? name=Console.ReadLine();

            System.Console.Write("Enter Email: ");
            string? email=Console.ReadLine();

            System.Console.Write("Enter Mobile Number: ");
            string? mobile=Console.ReadLine();

            customerManager.AddCustomer(new Customer
            {
                Name=name,
                Email=email,
                MobileNumber=mobile
            });
        }

        

        public static void CustomerManagementMenu()
        {       
            Console.ForegroundColor=ConsoleColor.Blue;
            System.Console.WriteLine("---- CUSTOMER MANAGEMENT MENU ---");
            Console.ResetColor();
            System.Console.WriteLine("1. Add New Customer");
            System.Console.WriteLine("2. View All Customers");
            System.Console.WriteLine("3. Back to Main Menu");
            Console.Write("Enter your choice (1-3): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                System.Console.WriteLine("Invalid Choice Entered! ");
                return;
            }

            switch (choice)
            {
                case 1:
                AddCustomerFlow();
                    break;
                case 2:
                customerManager.ViewAllCustomers();
                    break;
                case 3:
                    System.Console.WriteLine("Returning Back to Main Menu...");
                    return;

                default:
                System.Console.WriteLine("Invalid Option Choosen");
                    break;
            }

        }

         public static void AddBookingFlow()
        {
            System.Console.Write("Enter Customer ID: ");
            int customerID=int.Parse(Console.ReadLine()??"");
            
            System.Console.Write("Enter Room ID: ");
            int roomID=int.Parse(Console.ReadLine()??"");

            System.Console.Write("Enter Check-In Date (YYYY-MM-DD): ");
            string? checkInDateInput=Console.ReadLine();

            if(!DateTime.TryParse(checkInDateInput,out DateTime checkInDate))
            {
                System.Console.WriteLine("Invalid Date Entered!");
                return;
            }
            
            System.Console.Write("Enter Check-Out Date (YYYY-MM-DD): ");
            string? checkOutDateInput=Console.ReadLine();

            if(!DateTime.TryParse(checkOutDateInput,out DateTime checkOutDate))
            {
                System.Console.WriteLine("Invalid Date Entered!");
                return;
            }

            bookingManager.AddBooking(new Booking {
                CustomerID=customerID,
                RoomID =roomID,
                CheckInDate=checkInDate,
                CheckOutDate=checkOutDate
            });
        }

        public static void ViewAllBookingsByDateFlow()
        {
            System.Console.Write("Enter Date to View Bookings (YYYY-MM-DD): ");
            string? dateInput=Console.ReadLine();

            if(!DateTime.TryParse(dateInput,out DateTime date))
            {
                System.Console.WriteLine("Invalid Date Entered!");
                return;
            }
            bookingManager.ViewBookingsByDate(date);
        }

        public static void BookingManagementMenu()
        {
            Console.ForegroundColor=ConsoleColor.Blue;
            System.Console.WriteLine("---- BOOKING MANAGEMENT MENU ---");
            Console.ResetColor();
            System.Console.WriteLine("1. Create New Booking");
            System.Console.WriteLine("2. View All Bookings");
            System.Console.WriteLine("3. View All Bookings by Date");
            System.Console.WriteLine("4. Back to Main Menu");
            Console.Write("Enter your choice (1-4): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                System.Console.WriteLine("Invalid Choice Entered! ");
                return;
            }

            switch (choice)
            {
                case 1:
                AddBookingFlow();
                    break;

                case 2:
                    bookingManager.ViewAllBookings();
                    break;
                case 3:
                ViewAllBookingsByDateFlow();
                    break;
                
                case 4:
                System.Console.WriteLine("Returning Back to Main Menu...");
                    return;
                default:
                System.Console.WriteLine("Invalid Option Choosen");
                    break;
            }
        }

        public static void ProcesspaymentFlow()
        {
            System.Console.Write("Enter Booking ID: ");
            string? input1=Console.ReadLine();

            if(!int.TryParse(input1,out int bookingId))
            {
                System.Console.WriteLine("Inavlid Booking ID");
                return;
            }

            System.Console.Write("Enter Amount: ");
            Decimal price=Decimal.Parse(Console.ReadLine()??"");
            
            System.Console.Write("Enter Payment Status: ");
            string? paymentStatus=Console.ReadLine();

            paymentManager.AddPayment(new Payment{
                BookingID=bookingId,
                PaymentDate=DateTime.Now,
                Amount=price,
                PaymentStatus=paymentStatus
            });
        }

        public static void UpdatePaymentFlow()
        {
            System.Console.Write("Enter Payment ID to Update: ");
            string? input1=Console.ReadLine();

            if(!int.TryParse(input1,out int paymentId))
            {
                System.Console.WriteLine("Inavlid Booking ID");
                return;
            }

            System.Console.Write("Enter New Payment Status: ");
            string? paymentStatus=Console.ReadLine();

            paymentManager.UpdatePaymentStatus(paymentId,paymentStatus??"");
        }

        public static void PaymentManagementMenu()
        {
            Console.ForegroundColor=ConsoleColor.Blue;
            System.Console.WriteLine("---- PAYMENT MANAGEMENT MENU ---");
            Console.ResetColor();
            System.Console.WriteLine("1. Process Payment");
            System.Console.WriteLine("2. View All Payments");
            System.Console.WriteLine("3. Update payment Status");
            System.Console.WriteLine("4. Back to Main Menu");
            Console.Write("Enter your choice (1-4): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                System.Console.WriteLine("Invalid Choice Entered! ");
                return;
            }

            switch (choice)
            {
                case 1:
                ProcesspaymentFlow();
                    break;
                case 2:
                paymentManager.ViewAllPayments();
                    break;
                case 3:
                UpdatePaymentFlow();
                    break;
                case 4:
                    System.Console.WriteLine("Returning Back to Main Menu...");
                    return;
                default:
                System.Console.WriteLine("Invalid Option Choosen");
                    break;
            }
        }

        public static void AddBookingServiceFlow()
        {
            System.Console.Write("Enter Booking ID: ");
            string? input1=Console.ReadLine();

            if(!int.TryParse(input1,out int bookingId))
            {
                System.Console.WriteLine("Inavlid Booking ID");
                return;
            }

            System.Console.Write("Enter Service ID: ");
            string? input2=Console.ReadLine();

            if(!int.TryParse(input2,out int serviceId))
            {
                System.Console.WriteLine("Inavlid Service ID");
                return;
            }

            System.Console.Write("Enter Quantity: ");
            string? input3=Console.ReadLine();

            if(!int.TryParse(input3,out int quantity))
            {
                System.Console.WriteLine("Inavlid Quantity");
                return;
            }

            bookingServiceManager.AddBookingService(new BookingService
            {
                BookingID=bookingId,
                ServiceID=serviceId,
                Quantity=quantity
            });
            

        }
        public static void BookingServiceManagementMenu()
        {   
            Console.ForegroundColor=ConsoleColor.Blue;
            System.Console.WriteLine("---- BOOKING SERVICES MENU ---");
            Console.ResetColor();
            System.Console.WriteLine("1. Add Service to Booking");
            System.Console.WriteLine("2. View All Booking Services");
            System.Console.WriteLine("3. Back to Main Menu");
            Console.Write("Enter your choice (1-3): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                System.Console.WriteLine("Invalid Choice Entered! ");
                return;
            }

            switch (choice)
            {
                case 1:
                AddBookingServiceFlow();
                    break;
                case 2:
                bookingServiceManager.ViewAllBookingServices();
                    break;
                case 3:
                    System.Console.WriteLine("Returning Back to Main Menu...");
                    return;
                default:
                System.Console.WriteLine("Invalid Option Choosen");
                    break;
            }
        }
    }
}
