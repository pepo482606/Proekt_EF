using HotelApp.Data.Models;
using HotelApp.Services.Services;
using System.Linq;
using Xunit;

public class GuestServiceTests
{
    [Fact]
    public void AddGuest_Should_Save_Guest()
    {
        using var context = TestDbContextFactory.CreateContext();
        var service = new GuestService(context);

        service.AddGuest(new Guest
        {
            first_name = "Ivan",
            last_name = "Petrov",
            phone = "0888123456",
            email = "ivan@test.com"
        });

        var guest = context.Guests.Single();

        Assert.Equal("Ivan", guest.first_name);
        Assert.Equal("Petrov", guest.last_name);
    }

    [Fact]
    public void GetGuestById_Should_Return_Guest()
    {
        using var context = TestDbContextFactory.CreateContext();
        var guest = new Guest
        {
            first_name = "Maria",
            last_name = "Georgieva",
            phone = "0899123456",
            email = "maria@test.com"
        };

        context.Guests.Add(guest);
        context.SaveChanges();

        var service = new GuestService(context);
        var result = service.GetGuestById(guest.guest_id);

        Assert.NotNull(result);
        Assert.Equal("Maria", result.first_name);
    }

    [Fact]
    public void UpdateGuest_Should_Modify_Existing_Guest()
    {
        using var context = TestDbContextFactory.CreateContext();
        var guest = new Guest
        {
            first_name = "Stefan",
            last_name = "Dimitrov",
            phone = "0877000000",
            email = "stefan@test.com"
        };

        context.Guests.Add(guest);
        context.SaveChanges();

        var service = new GuestService(context);
        guest.phone = "0877111111";
        guest.email = "newstefan@test.com";

        service.UpdateGuest(guest);

        var updatedGuest = context.Guests.Single();

        Assert.Equal("0877111111", updatedGuest.phone);
        Assert.Equal("newstefan@test.com", updatedGuest.email);
    }

    [Fact]
    public void DeleteGuest_Should_Remove_Guest()
    {
        using var context = TestDbContextFactory.CreateContext();
        var guest = new Guest
        {
            first_name = "Elena",
            last_name = "Koleva",
            phone = "0888000000",
            email = "elena@test.com"
        };

        context.Guests.Add(guest);
        context.SaveChanges();

        var service = new GuestService(context);

        service.DeleteGuest(guest.guest_id);

        Assert.Empty(context.Guests);
    }
}
