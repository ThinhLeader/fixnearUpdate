using System.Text.Json;
using FixNear.Domain.Enums;
using FixNear.Features.Manager.Services;
using FixNear.Features.Repairs.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FixNear.Tests.Integration;

public class ManagerScheduleContractTests
{
    [DatabaseFact]
    public async Task BookingPreviewReturnsTheFeesRequiredByCreateRequest()
    {
        await using var db = DatabaseScope.CreateContext();
        var shop = await db.Shop.Where(s => s.IsVerified && s.Status == 1)
            .Select(s => new { s.ShopId, s.TravelFee }).FirstAsync();
        var controller = new FixNear.Features.Fees.Controllers.FeesController(db);
        var atHome = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(
            await controller.Preview(shop.ShopId, 1));
        var atShop = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(
            await controller.Preview(shop.ShopId, 2));
        var homeJson = JsonSerializer.SerializeToElement(atHome.Value);
        var shopJson = JsonSerializer.SerializeToElement(atShop.Value);
        Assert.Equal(shop.TravelFee, homeJson.GetProperty("travelFee").GetDecimal());
        Assert.Equal(0m, shopJson.GetProperty("travelFee").GetDecimal());
        Assert.Equal(homeJson.GetProperty("platformFee").GetDecimal(),
            shopJson.GetProperty("platformFee").GetDecimal());
        Assert.Equal(homeJson.GetProperty("totalFees").GetDecimal(),
            shop.TravelFee + homeJson.GetProperty("platformFee").GetDecimal());
    }

    // Read existing rows only: detects missing projections and EF translation errors.
    [DatabaseFact]
    public async Task ScheduleAndDetailContainHumanReadableContextWithoutWrites()
    {
        await using var db = DatabaseScope.CreateContext();
        var member = await db.ShopMember.Where(m => m.Status == ShopMemberStatus.Active && m.LeftAt == null &&
            (m.ShopRole == ShopRole.Owner || m.ShopRole == ShopRole.Manager) && db.RepairSchedule.Any(s => s.RepairRequest.ShopId == m.ShopId))
            .Select(m => new { m.ShopId, m.Manager.UserId }).FirstAsync();
        var service = new ManagerService(db);
        var schedules = await service.GetManagerRepairSchedulesAsync(member.UserId, member.ShopId, true);
        var json = JsonSerializer.SerializeToElement(schedules);
        Assert.True(json.GetArrayLength() > 0);
        foreach (var row in json.EnumerateArray())
        {
            Assert.False(string.IsNullOrWhiteSpace(row.GetProperty("TechnicianName").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(row.GetProperty("CustomerName").GetString()));
            Assert.True(row.TryGetProperty("Description", out _));
            Assert.InRange(row.GetProperty("Status").GetInt32(), 1, 4);
        }
        var request = json[0].GetProperty("RepairRequestId").GetInt32();
        var detail = JsonSerializer.SerializeToElement(await service.GetRepairRequestDetailAsync(member.UserId, member.ShopId, request));
        Assert.False(string.IsNullOrWhiteSpace(detail.GetProperty("CustomerName").GetString()));
        Assert.True(detail.TryGetProperty("Schedules", out _));
        Assert.True(detail.TryGetProperty("Assignments", out _));
        Assert.True(detail.TryGetProperty("Quotes", out _));
    }

    [DatabaseFact]
    public async Task AnotherCustomerCannotConfirmExistingSchedule()
    {
        await using var db = DatabaseScope.CreateContext();
        var row = await db.RepairSchedule.Select(s => new { s.RepairScheduleId, s.RepairRequestId }).FirstAsync();
        var result = await new RepairScheduleService(db).RespondAsync(-999, row.RepairRequestId, row.RepairScheduleId, true, null);
        Assert.Equal(404, result.StatusCode);
    }

    [DatabaseFact]
    public async Task DecliningRequiresReasonBeforeAnyWrite()
    {
        await using var db = DatabaseScope.CreateContext();
        var result = await new RepairScheduleService(db).RespondAsync(-999, 1, 1, false, " ");
        Assert.Equal(400, result.StatusCode);
    }
}
