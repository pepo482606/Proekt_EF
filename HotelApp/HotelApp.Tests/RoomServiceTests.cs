using HotelApp.Data.Models;
using HotelApp.Services.Services;
using System.Linq;
using Xunit;

public class RoomServiceTests
{
    [Fact]
    public void AddRoom_Should_Save_Room()
    {
        using var context = TestDbContextFactory.CreateContext();
        var hotel = new Hotel
        {
            name = "Room Hotel",
            city = "Sofia",
            stars = 5
        };

        context.Hotels.Add(hotel);
        context.SaveChanges();

        var service = new RoomService(context);

        service.AddRoom(new Room
        {
            room_number = 101,
            type = "single",
            price_per_night = 120m,
            hotel_id = hotel.hotel_id
        });

        var room = context.Rooms.Single();

        Assert.Equal(101, room.room_number);
        Assert.Equal("single", room.type);
    }

    [Fact]
    public void GetRoomById_Should_Return_Room()
    {
        using var context = TestDbContextFactory.CreateContext();
        var hotel = new Hotel
        {
            name = "Lookup Hotel",
            city = "Varna",
            stars = 4
        };
        var room = new Room
        {
            room_number = 202,
            type = "double",
            price_per_night = 150m,
            Hotel = hotel
        };

        context.Rooms.Add(room);
        context.SaveChanges();

        var service = new RoomService(context);
        var result = service.GetRoomById(room.room_id);

        Assert.NotNull(result);
        Assert.Equal(202, result.room_number);
    }

    [Fact]
    public void UpdateRoom_Should_Modify_Existing_Room()
    {
        using var context = TestDbContextFactory.CreateContext();
        var hotel = new Hotel
        {
            name = "Update Hotel",
            city = "Ruse",
            stars = 3
        };
        var room = new Room
        {
            room_number = 303,
            type = "studio",
            price_per_night = 180m,
            Hotel = hotel
        };

        context.Rooms.Add(room);
        context.SaveChanges();

        var service = new RoomService(context);
        room.type = "apartment";
        room.price_per_night = 220m;

        service.UpdateRoom(room);

        var updatedRoom = context.Rooms.Single();

        Assert.Equal("apartment", updatedRoom.type);
        Assert.Equal(220m, updatedRoom.price_per_night);
    }

    [Fact]
    public void DeleteRoom_Should_Remove_Room()
    {
        using var context = TestDbContextFactory.CreateContext();
        var hotel = new Hotel
        {
            name = "Delete Hotel",
            city = "Pleven",
            stars = 4
        };
        var room = new Room
        {
            room_number = 404,
            type = "single",
            price_per_night = 90m,
            Hotel = hotel
        };

        context.Rooms.Add(room);
        context.SaveChanges();

        var service = new RoomService(context);

        service.DeleteRoom(room.room_id);

        Assert.Empty(context.Rooms);
    }
}
