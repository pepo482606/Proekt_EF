using HotelApp.Data;
using HotelApp.Data.Models;
using HotelApp.Services.Services;
using System;
using System.Linq;

namespace HotelApp
{
    internal class Program
    {
        static void Main(string[] args)

        {
            using var context = new AppDbContext();
            var hotelService = new HotelService(context);
            var roomService = new RoomService(context);
            var guestService = new GuestService(context);
            var reservationService = new ReservationService(context);
            var userService = new UserService(context);

            User currentUser = null;

            while (currentUser == null)
            {
                Console.Clear();
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Username: ");
                    var username = Console.ReadLine();
                    Console.Write("Password: ");
                    var password = Console.ReadLine();

                    currentUser = userService.Login(username, password);

                    if (currentUser == null)
                    {
                        Console.WriteLine("Invalid login!");
                        Console.ReadLine();
                    }
                }
                else if (choice == "2")
                {
                    Console.Write("Username: ");
                    var username = Console.ReadLine();
                    Console.Write("Password: ");
                    var password = Console.ReadLine();

                    try
                    {
                        userService.Register(new User
                        {
                            username = username,
                            password = password,
                            role = "user"
                        });

                        Console.WriteLine("Registered!");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Console.WriteLine("Press Enter...");
                    Console.ReadLine();
                }
            }
            Console.WriteLine($"Logged in as: {currentUser.username} ({currentUser.role})");
            Console.WriteLine("Press Enter..."); Console.ReadLine(); 
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("===== HOTEL MANAGEMENT =====");
                Console.WriteLine("1. Hotels");
                Console.WriteLine("2. Rooms");
                Console.WriteLine("3. Guests");
                Console.WriteLine("4. Reservations");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ManageHotels(hotelService); break;
                    case "2": ManageRooms(roomService, hotelService); break;
                    case "3": ManageGuests(guestService, currentUser); break;
                    case "4": ManageReservations(reservationService, guestService, roomService, currentUser); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Invalid option! Press Enter..."); Console.ReadLine(); break;
                }
            }
        }

        // ================= HOTELS =================
        static void ManageHotels(HotelService hotelService)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== HOTELS MENU ===");
                Console.WriteLine("1. List all hotels");
                Console.WriteLine("2. Add hotel");
                Console.WriteLine("3. Update hotel");
                Console.WriteLine("4. Delete hotel");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var hotels = hotelService.GetAllHotels();
                        Console.WriteLine("\nHotels:");
                        foreach (var h in hotels)
                            Console.WriteLine($"{h.hotel_id}: {h.name}, {h.city}, {h.stars} stars");
                        Console.WriteLine("Press Enter..."); Console.ReadLine();
                        break;

                    case "2":
                        Console.Write("Name: "); string name = Console.ReadLine();
                        Console.Write("City: "); string city = Console.ReadLine();
                        Console.Write("Stars (1-5): "); int stars = int.Parse(Console.ReadLine());
                        hotelService.AddHotel(new Hotel { name = name, city = city, stars = stars });
                        Console.WriteLine("Hotel added! Press Enter..."); Console.ReadLine();
                        break;

                    case "3":
                        Console.Write("Hotel ID to update: "); int updateId = int.Parse(Console.ReadLine());
                        var hotelToUpdate = hotelService.GetHotelById(updateId);
                        if (hotelToUpdate != null)
                        {
                            Console.Write($"Name ({hotelToUpdate.name}): "); var newName = Console.ReadLine(); if (!string.IsNullOrEmpty(newName)) hotelToUpdate.name = newName;
                            Console.Write($"City ({hotelToUpdate.city}): "); var newCity = Console.ReadLine(); if (!string.IsNullOrEmpty(newCity)) hotelToUpdate.city = newCity;
                            Console.Write($"Stars ({hotelToUpdate.stars}): "); var newStars = Console.ReadLine(); if (int.TryParse(newStars, out int s)) hotelToUpdate.stars = s;
                            hotelService.UpdateHotel(hotelToUpdate);
                            Console.WriteLine("Hotel updated! Press Enter..."); Console.ReadLine();
                        }
                        else Console.WriteLine("Hotel not found! Press Enter..."); Console.ReadLine();
                        break;

                    case "4":
                        Console.Write("Hotel ID to delete: "); int delId = int.Parse(Console.ReadLine());
                        hotelService.DeleteHotel(delId);
                        Console.WriteLine("Hotel deleted! Press Enter..."); Console.ReadLine();
                        break;

                    case "0": back = true; break;
                    default: Console.WriteLine("Invalid option! Press Enter..."); Console.ReadLine(); break;
                }
            }
        }

        // ================= ROOMS =================
        static void ManageRooms(RoomService roomService, HotelService hotelService)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== ROOMS MENU ===");
                Console.WriteLine("1. List all rooms");
                Console.WriteLine("2. Add room");
                Console.WriteLine("3. Update room");
                Console.WriteLine("4. Delete room");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var rooms = roomService.GetAllRooms();
                        Console.WriteLine("\nRooms:");
                        foreach (var r in rooms)
                        {
                            var hotel = hotelService.GetHotelById(r.hotel_id);
                            Console.WriteLine($"{r.room_id}: {r.room_number}, {r.type}, {r.price_per_night:C}, Hotel: {hotel?.name}");
                        }
                        Console.WriteLine("Press Enter..."); Console.ReadLine();
                        break;

                    case "2":
                        Console.Write("Room number: "); int rn = int.Parse(Console.ReadLine());
                        Console.Write("Type (single/double/studio/apartment): "); string type = Console.ReadLine();
                        Console.Write("Price per night: "); decimal price = decimal.Parse(Console.ReadLine());
                        Console.Write("Hotel ID: "); int hid = int.Parse(Console.ReadLine());
                        roomService.AddRoom(new Room { room_number = rn, type = type, price_per_night = price, hotel_id = hid });
                        Console.WriteLine("Room added! Press Enter..."); Console.ReadLine();
                        break;

                    case "3":
                        Console.Write("Room ID to update: "); int rid = int.Parse(Console.ReadLine());
                        var roomToUpdate = roomService.GetRoomById(rid);
                        if (roomToUpdate != null)
                        {
                            Console.Write($"Room number ({roomToUpdate.room_number}): "); var newRn = Console.ReadLine(); if (int.TryParse(newRn, out int nrn)) roomToUpdate.room_number = nrn;
                            Console.Write($"Type ({roomToUpdate.type}): "); var newType = Console.ReadLine(); if (!string.IsNullOrEmpty(newType)) roomToUpdate.type = newType;
                            Console.Write($"Price ({roomToUpdate.price_per_night}): "); var newPrice = Console.ReadLine(); if (decimal.TryParse(newPrice, out decimal np)) roomToUpdate.price_per_night = np;
                            Console.Write($"Hotel ID ({roomToUpdate.hotel_id}): "); var newHid = Console.ReadLine(); if (int.TryParse(newHid, out int nhid)) roomToUpdate.hotel_id = nhid;
                            roomService.UpdateRoom(roomToUpdate);
                            Console.WriteLine("Room updated! Press Enter..."); Console.ReadLine();
                        }
                        else Console.WriteLine("Room not found! Press Enter..."); Console.ReadLine();
                        break;

                    case "4":
                        Console.Write("Room ID to delete: "); int drid = int.Parse(Console.ReadLine());
                        roomService.DeleteRoom(drid);
                        Console.WriteLine("Room deleted! Press Enter..."); Console.ReadLine();
                        break;

                    case "0": back = true; break;
                    default: Console.WriteLine("Invalid option! Press Enter..."); Console.ReadLine(); break;
                }
            }
        }

        // ================= GUESTS =================
        static void ManageGuests(GuestService guestService, User currentUser)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== GUESTS MENU ===");
                Console.WriteLine("1. List all guests");
                Console.WriteLine("2. Add guest");
                Console.WriteLine("3. Update guest");
                Console.WriteLine("4. Delete guest");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var guests = guestService.GetAllGuests();
                        if (currentUser.role != "admin")
                        {
                            guests = guests
                                .Where(g => g.user_id == currentUser.user_id)
                                .ToList();
                        }
                        Console.WriteLine("\nGuests:");
                        foreach (var g in guests)
                            Console.WriteLine($"{g.guest_id}: {g.first_name} {g.last_name}, Phone: {g.phone}, Email: {g.email}");
                        Console.WriteLine("Press Enter..."); Console.ReadLine();
                        break;

                    case "2":
                        Console.Write("First name: "); string fn = Console.ReadLine();
                        Console.Write("Last name: "); string ln = Console.ReadLine();
                        Console.Write("Phone: "); string ph = Console.ReadLine();
                        Console.Write("Email: "); string em = Console.ReadLine();
                        guestService.AddGuest(new Guest { first_name = fn, last_name = ln, phone = ph, email = em, user_id = currentUser.user_id});
                        Console.WriteLine("Guest added! Press Enter..."); Console.ReadLine();
                        break;

                    case "3":
                        Console.Write("Guest ID to update: "); int gid = int.Parse(Console.ReadLine());
                        var guest = guestService.GetGuestById(gid);
                        if (guest != null)
                        {
                            Console.Write($"First name ({guest.first_name}): "); var nfn = Console.ReadLine(); if (!string.IsNullOrEmpty(nfn)) guest.first_name = nfn;
                            Console.Write($"Last name ({guest.last_name}): "); var nln = Console.ReadLine(); if (!string.IsNullOrEmpty(nln)) guest.last_name = nln;
                            Console.Write($"Phone ({guest.phone}): "); var nph = Console.ReadLine(); if (!string.IsNullOrEmpty(nph)) guest.phone = nph;
                            Console.Write($"Email ({guest.email}): "); var nem = Console.ReadLine(); if (!string.IsNullOrEmpty(nem)) guest.email = nem;
                            guestService.UpdateGuest(guest);
                            Console.WriteLine("Guest updated! Press Enter..."); Console.ReadLine();
                        }
                        else Console.WriteLine("Guest not found! Press Enter..."); Console.ReadLine();
                        break;

                    case "4":
                        Console.Write("Guest ID to delete: "); int dg = int.Parse(Console.ReadLine());
                        guestService.DeleteGuest(dg);
                        Console.WriteLine("Guest deleted! Press Enter..."); Console.ReadLine();
                        break;

                    case "0": back = true; break;
                    default: Console.WriteLine("Invalid option! Press Enter..."); Console.ReadLine(); break;
                }
            }
        }

        // ================= RESERVATIONS =================
        static void ManageReservations(ReservationService reservationService, GuestService guestService, RoomService roomService, User currentUser)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== RESERVATIONS MENU ===");
                Console.WriteLine("1. List all reservations");
                Console.WriteLine("2. Add reservation");
                Console.WriteLine("3. Update reservation");
                Console.WriteLine("4. Delete reservation");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var reservations = reservationService.GetAllReservations();

                        if (currentUser.role != "admin")
                        {
                            reservations = reservations.Where(r => r.user_id == currentUser.user_id).ToList();
                        }
                        Console.WriteLine("\nReservations:");
                        foreach (var r in reservations)
                        {
                            var guest = guestService.GetGuestById(r.guest_id);
                            Console.WriteLine($"{r.reservation_id}: Guest: {guest?.first_name} {guest?.last_name}, {r.check_in:yyyy-MM-dd} -> {r.check_out:yyyy-MM-dd}");
                            if (r.Rooms.Any())
                            {
                                Console.WriteLine("  Rooms:");
                                foreach (var rm in r.Rooms)
                                    Console.WriteLine($"   - {rm.room_number}, {rm.type}, {rm.price_per_night:C}");
                            }
                        }
                        Console.WriteLine("Press Enter..."); Console.ReadLine();
                        break;

                    case "2":
                        var guests = guestService.GetAllGuests();

                        if (currentUser.role != "admin")
                        {
                            guests = guests.Where(g => g.user_id == currentUser.user_id).ToList();
                        }

                        Console.WriteLine("Select Guest:");
                        foreach (var g in guests)
                        {
                            Console.WriteLine($"{g.guest_id}: {g.first_name} {g.last_name}");
                        }

                        Console.Write("Enter Guest ID: ");
                        int gidAdd = int.Parse(Console.ReadLine());
                        Console.Write("Check-in (yyyy-MM-dd): "); DateTime ci = DateTime.Parse(Console.ReadLine());
                        Console.Write("Check-out (yyyy-MM-dd): "); DateTime co = DateTime.Parse(Console.ReadLine());

                        var newRes = new Reservation { guest_id = gidAdd, check_in = ci, check_out = co, user_id = currentUser.user_id };

                        bool addingRooms = true;
                        while (addingRooms)
                        {
                            Console.Write("Enter Room ID to add (0 to finish): ");
                            int roomId = int.Parse(Console.ReadLine());
                            if (roomId == 0) break;

                            var room = roomService.GetRoomById(roomId);
                            if (room != null) newRes.Rooms.Add(room);
                            else Console.WriteLine("Room not found!");
                        }

                        reservationService.AddReservation(newRes);
                        Console.WriteLine($"Reservation added with ID: {newRes.reservation_id}");
                        Console.WriteLine("Press Enter..."); Console.ReadLine();
                        break;

                    case "3":
                        Console.Write("Reservation ID to update: "); int rid = int.Parse(Console.ReadLine());
                        var res = reservationService.GetReservationById(rid);
                        if (res != null)
                        {
                            Console.Write($"Guest ID ({res.guest_id}): "); var ngid = Console.ReadLine(); if (int.TryParse(ngid, out int ng)) res.guest_id = ng;
                            Console.Write($"Check-in ({res.check_in:yyyy-MM-dd}): "); var nci = Console.ReadLine(); if (DateTime.TryParse(nci, out DateTime nciD)) res.check_in = nciD;
                            Console.Write($"Check-out ({res.check_out:yyyy-MM-dd}): "); var nco = Console.ReadLine(); if (DateTime.TryParse(nco, out DateTime ncoD)) res.check_out = ncoD;
                            reservationService.UpdateReservation(res);
                            Console.WriteLine("Reservation updated! Press Enter..."); Console.ReadLine();
                        }
                        else Console.WriteLine("Reservation not found! Press Enter..."); Console.ReadLine();
                        break;

                    case "4":
                        Console.Write("Reservation ID to delete: "); int drid = int.Parse(Console.ReadLine());
                        reservationService.DeleteReservation(drid);
                        Console.WriteLine("Reservation deleted! Press Enter..."); Console.ReadLine();
                        break;

                    case "0": back = true; break;
                    default: Console.WriteLine("Invalid option! Press Enter..."); Console.ReadLine(); break;
                }
            }
        }
    }
}
