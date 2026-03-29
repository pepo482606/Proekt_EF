using HotelApp.Data.Models;
using HotelApp.Services.Services;
using System;
using System.Linq;
using Xunit;

public class ReservationServiceTests
{
    [Fact]
    public void AddReservation_Should_Save_Reservation_With_Rooms()
    {
        using var context = TestDbContextFactory.CreateContext();
        var guest = new Guest
        {
            first_name = "Guest",
            last_name = "One",
            phone = "0888000001",
            email = "guest@test.com"
        };
        var hotel = new Hotel
        {
            name = "Reservation Hotel",
            city = "Sofia",
            stars = 5
        };
        var room = new Room
        {
            room_number = 501,
            type = "studio",
            price_per_night = 200m,
            Hotel = hotel
        };

        context.Guests.Add(guest);
        context.Rooms.Add(room);
        context.SaveChanges();

        var reservation = new Reservation
        {
            guest_id = guest.guest_id,
            check_in = new DateTime(2026, 4, 1),
            check_out = new DateTime(2026, 4, 3)
        };
        reservation.Rooms.Add(room);

        var service = new ReservationService(context);
        service.AddReservation(reservation);

        var savedReservation = service.GetReservationById(reservation.reservation_id);

        Assert.Equal(guest.guest_id, savedReservation.guest_id);
        Assert.Single(savedReservation.Rooms);
    }

    [Fact]
    public void GetReservationById_Should_Return_Reservation_With_Rooms()
    {
        using var context = TestDbContextFactory.CreateContext();
        var guest = new Guest
        {
            first_name = "Guest",
            last_name = "Two",
            phone = "0888000002",
            email = "guest2@test.com"
        };
        var hotel = new Hotel
        {
            name = "Lookup Hotel",
            city = "Varna",
            stars = 4
        };
        var room = new Room
        {
            room_number = 601,
            type = "double",
            price_per_night = 180m,
            Hotel = hotel
        };
        var reservation = new Reservation
        {
            Guest = guest,
            check_in = new DateTime(2026, 5, 1),
            check_out = new DateTime(2026, 5, 4)
        };
        reservation.Rooms.Add(room);

        context.Reservations.Add(reservation);
        context.SaveChanges();

        var service = new ReservationService(context);
        var result = service.GetReservationById(reservation.reservation_id);

        Assert.NotNull(result);
        Assert.Single(result.Rooms);
        Assert.Equal(601, result.Rooms.Single().room_number);
    }

    [Fact]
    public void UpdateReservation_Should_Modify_Dates()
    {
        using var context = TestDbContextFactory.CreateContext();
        var guest = new Guest
        {
            first_name = "Guest",
            last_name = "Three",
            phone = "0888000003",
            email = "guest3@test.com"
        };
        var reservation = new Reservation
        {
            Guest = guest,
            check_in = new DateTime(2026, 6, 1),
            check_out = new DateTime(2026, 6, 5)
        };

        context.Reservations.Add(reservation);
        context.SaveChanges();

        var service = new ReservationService(context);
        reservation.check_out = new DateTime(2026, 6, 7);

        service.UpdateReservation(reservation);

        var updatedReservation = service.GetReservationById(reservation.reservation_id);

        Assert.Equal(new DateTime(2026, 6, 7), updatedReservation.check_out);
    }

    [Fact]
    public void DeleteReservation_Should_Remove_Reservation()
    {
        using var context = TestDbContextFactory.CreateContext();
        var guest = new Guest
        {
            first_name = "Guest",
            last_name = "Four",
            phone = "0888000004",
            email = "guest4@test.com"
        };
        var reservation = new Reservation
        {
            Guest = guest,
            check_in = new DateTime(2026, 7, 1),
            check_out = new DateTime(2026, 7, 2)
        };

        context.Reservations.Add(reservation);
        context.SaveChanges();

        var service = new ReservationService(context);

        service.DeleteReservation(reservation.reservation_id);

        Assert.Empty(context.Reservations);
    }
}
