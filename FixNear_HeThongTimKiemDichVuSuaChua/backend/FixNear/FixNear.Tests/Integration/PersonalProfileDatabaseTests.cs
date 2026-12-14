using System.Security.Claims;
using FixNear.Domain.Models.Identity;
using FixNear.Features.Profile.Controllers;
using FixNear.Features.Profile.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FixNear.Tests.Integration;

public class PersonalProfileDatabaseTests
{
    [DatabaseFact]
    public async Task NotificationDeepLinkCannotReadAnotherUsersNotification()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var owner = AddUser(fixture, 1);
        var other = AddUser(fixture, 1);
        var notification = new FixNear.Domain.Models.Notifications.Notification { Title = fixture.Marker, Body = "Thông tin của tài khoản thử nghiệm", CreatedAt = DateTime.UtcNow };
        var row = new FixNear.Domain.Models.Notifications.UserNotification { User = owner, Notification = notification, CreatedAt = DateTime.UtcNow };
        fixture.Db.UserNotification.Add(row);
        await fixture.Db.SaveChangesAsync();
        var reader = new FixNear.Features.Notifications.Controllers.NotificationReadDetailController(fixture.Db)
        {
            ControllerContext = Controller(fixture, other).ControllerContext
        };
        Assert.IsType<NotFoundResult>(await reader.Detail(row.UserNotificationId));
        reader.ControllerContext = Controller(fixture, owner).ControllerContext;
        Assert.IsType<OkObjectResult>(await reader.Detail(row.UserNotificationId));
        Assert.False(row.IsRead); // Chỉ đọc chi tiết không tự thay đổi trạng thái.
    }

    [DatabaseFact]
    public async Task InactiveNotificationOwnerCannotUseOldDeepLink()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var owner = AddUser(fixture, 1);
        owner.Status = 2;
        var row = new FixNear.Domain.Models.Notifications.UserNotification { User = owner,
            Notification = new() { Title = fixture.Marker, CreatedAt = DateTime.UtcNow }, CreatedAt = DateTime.UtcNow };
        fixture.Db.UserNotification.Add(row);
        await fixture.Db.SaveChangesAsync();
        var reader = new FixNear.Features.Notifications.Controllers.NotificationReadDetailController(fixture.Db)
        {
            ControllerContext = Controller(fixture, owner).ControllerContext
        };
        Assert.IsType<NotFoundResult>(await reader.Detail(row.UserNotificationId));
    }

    [DatabaseFact]
    public async Task PaymentAccountLookupDoesNotExposeBankDetailsToNonOwner()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var user = AddUser(fixture, 2);
        await fixture.Db.SaveChangesAsync();
        var profile = Controller(fixture, user);
        var bank = new FixNear.Features.Billing.Controllers.BillingWorkflowController(fixture.Db)
        {
            ControllerContext = profile.ControllerContext
        };
        Assert.IsType<ForbidResult>(await bank.GetBank(1));
    }

    [DatabaseFact]
    public async Task UpdateUsesAuthenticatedUserAndPreservesSecurityFields()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var user = AddUser(fixture, 2);
        var other = AddUser(fixture, 1);
        await fixture.Db.SaveChangesAsync();
        var email = user.Email;
        var controller = Controller(fixture, user);
        var result = await controller.Update(new PersonalProfileInput
        {
            FullName = "  Hồ sơ quản lý  ", DateOfBirth = new DateOnly(1998, 5, 12), Gender = 1
        }, default);
        Assert.IsType<OkObjectResult>(result);
        await fixture.Db.Entry(user).ReloadAsync();
        Assert.Equal("Hồ sơ quản lý", user.FullName);
        Assert.Equal(email, user.Email);
        Assert.True(user.Gender);
        Assert.Equal("Không thay đổi", other.FullName);
        Assert.Equal(2, user.RoleType);
    }

    [DatabaseFact]
    public async Task FutureDateDoesNotMutateProfile()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var user = AddUser(fixture, 3);
        await fixture.Db.SaveChangesAsync();
        var result = await Controller(fixture, user).Update(new PersonalProfileInput
        {
            FullName = "Tên không được lưu", DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2))
        }, default);
        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Không thay đổi", user.FullName);
    }

    [DatabaseFact]
    public async Task InactiveAccountCannotUpdate()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var user = AddUser(fixture, 1);
        user.Status = 2;
        await fixture.Db.SaveChangesAsync();
        Assert.IsType<NotFoundResult>(await Controller(fixture, user).Update(new PersonalProfileInput { FullName = "Không được cập nhật" }, default));
    }

    private static User AddUser(DatabaseScope fixture, int role)
    {
        var user = new User { FullName = "Không thay đổi", RoleType = role, Email = Guid.NewGuid().ToString("N") + "@mobile-test.invalid", PasswordHash = "test-only", Status = 1, CreatedAt = DateTime.UtcNow };
        fixture.Db.User.Add(user);
        return user;
    }

    private static ProfileApiController Controller(DatabaseScope fixture, User user) => new(fixture.Db)
    {
        ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()), new Claim(ClaimTypes.Role, user.RoleType.ToString())
            }, "Test")) }
        }
    };
}
