using HotelApp.Data;
using HotelApp.Data.Models;
using System;
using Xunit;

public class UserServiceTests
{
    [Fact]
    public void Register_Should_Save_Hashed_Password()
    {
        using var context = TestDbContextFactory.CreateContext();
        var service = new UserService(context);

        service.Register(new User
        {
            username = "testuser",
            password = "123456",
            role = "user"
        });

        var user = context.Users.Single(u => u.username == "testuser");

        Assert.NotEqual("123456", user.password);
        Assert.Equal(64, user.password.Length);
    }

    [Fact]
    public void Login_With_Correct_Password_Should_Return_User()
    {
        using var context = TestDbContextFactory.CreateContext();
        var service = new UserService(context);

        service.Register(new User
        {
            username = "pepo",
            password = "Pb2008",
            role = "user"
        });

        var user = service.Login("pepo", "Pb2008");

        Assert.NotNull(user);
        Assert.Equal("pepo", user.username);
    }

    [Fact]
    public void Login_With_Wrong_Password_Should_Return_Null()
    {
        using var context = TestDbContextFactory.CreateContext();
        var service = new UserService(context);

        service.Register(new User
        {
            username = "admin",
            password = "123456",
            role = "admin"
        });

        var user = service.Login("admin", "wrong-password");

        Assert.Null(user);
    }

    [Fact]
    public void Register_With_Duplicate_Username_Should_Throw()
    {
        using var context = TestDbContextFactory.CreateContext();
        var service = new UserService(context);

        service.Register(new User
        {
            username = "admin",
            password = "123456",
            role = "admin"
        });

        Assert.Throws<InvalidOperationException>(() =>
            service.Register(new User
            {
                username = "admin",
                password = "other",
                role = "user"
            }));
    }
}
