using HotelApp.Data.Models;
using HotelApp.Services.Services;
using System.Linq;
using Xunit;

public class HotelServiceTests
{
    [Fact]
    public void AddHotel_Should_Save_Hotel()
    {
        using var context = TestDbContextFactory.CreateContext();
        var service = new HotelService(context);

        service.AddHotel(new Hotel
        {
            name = "Test Hotel",
            city = "Sofia",
            stars = 5
        });

        var hotel = context.Hotels.Single();

        Assert.Equal("Test Hotel", hotel.name);
        Assert.Equal("Sofia", hotel.city);
        Assert.Equal(5, hotel.stars);
    }

    [Fact]
    public void GetHotelById_Should_Return_Hotel()
    {
        using var context = TestDbContextFactory.CreateContext();
        var hotel = new Hotel
        {
            name = "Plaza",
            city = "Plovdiv",
            stars = 4
        };

        context.Hotels.Add(hotel);
        context.SaveChanges();

        var service = new HotelService(context);
        var result = service.GetHotelById(hotel.hotel_id);

        Assert.NotNull(result);
        Assert.Equal("Plaza", result.name);
    }

    [Fact]
    public void UpdateHotel_Should_Modify_Existing_Hotel()
    {
        using var context = TestDbContextFactory.CreateContext();
        var hotel = new Hotel
        {
            name = "Old Name",
            city = "Varna",
            stars = 3
        };

        context.Hotels.Add(hotel);
        context.SaveChanges();

        var service = new HotelService(context);
        hotel.name = "New Name";
        hotel.stars = 4;

        service.UpdateHotel(hotel);

        var updatedHotel = context.Hotels.Single();

        Assert.Equal("New Name", updatedHotel.name);
        Assert.Equal(4, updatedHotel.stars);
    }

    [Fact]
    public void DeleteHotel_Should_Remove_Hotel()
    {
        using var context = TestDbContextFactory.CreateContext();
        var hotel = new Hotel
        {
            name = "Delete Me",
            city = "Burgas",
            stars = 2
        };

        context.Hotels.Add(hotel);
        context.SaveChanges();

        var service = new HotelService(context);

        service.DeleteHotel(hotel.hotel_id);

        Assert.Empty(context.Hotels);
    }
}
