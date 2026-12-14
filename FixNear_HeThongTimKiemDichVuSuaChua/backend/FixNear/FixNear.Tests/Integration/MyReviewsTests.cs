using System.Security.Claims;
using System.Text.Json;
using FixNear.Features.Reviews.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FixNear.Tests.Integration;

public class MyReviewsTests
{
    [DatabaseFact]
    public async Task QueryCannotReadReviewsOrRepairBelongingToAnotherCustomer()
    {
        await using var db = DatabaseScope.CreateContext();
        var controller = new MyReviewsController(db) { ControllerContext = new() { HttpContext = new DefaultHttpContext() } };
        Assert.IsType<UnauthorizedResult>(await controller.Get());
        controller.User.AddIdentity(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "-1"), new Claim(ClaimTypes.Role, "1") }, "test"));
        var empty = Assert.IsType<OkObjectResult>(await controller.Get());
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(empty.Value));
        Assert.Equal(0, json.RootElement.GetProperty("total").GetInt32());
        var existing = await db.RepairRequest.Select(r => r.RepairRequestId).FirstOrDefaultAsync();
        Assert.IsType<NotFoundObjectResult>(await controller.Get(existing > 0 ? existing : int.MaxValue));
        Assert.IsType<BadRequestObjectResult>(await controller.Get(page: 0));
        Assert.IsType<BadRequestObjectResult>(await controller.Get(pageSize: 51));

        // Đối chiếu kết quả của các chủ đánh giá hiện có với tập ID được DB cho phép.
        var owners = await db.Review.Select(r => r.Customer.UserId).Distinct().Take(3).ToListAsync();
        foreach (var owner in owners)
        {
            controller.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, owner.ToString()) }, "test"));
            var result = Assert.IsType<OkObjectResult>(await controller.Get());
            using var snapshot = JsonDocument.Parse(JsonSerializer.Serialize(result.Value));
            var allowed = await db.Review.Where(r => r.Customer.UserId == owner).Select(r => r.ReviewId).ToListAsync();
            Assert.Equal(allowed.Count, snapshot.RootElement.GetProperty("total").GetInt32());
            foreach (var row in snapshot.RootElement.GetProperty("data").EnumerateArray())
            {
                Assert.Contains(row.GetProperty("ReviewId").GetInt32(), allowed);
                var detail = new FixNear.Features.Customers.Controllers.CustomerRepairQueryController(db, null!)
                { ControllerContext = new() { HttpContext = controller.HttpContext } };
                var response = Assert.IsType<OkObjectResult>(await detail.GetMyRepairRequest(row.GetProperty("RepairRequestId").GetInt32()));
                using var repair = JsonDocument.Parse(JsonSerializer.Serialize(response.Value));
                Assert.True(repair.RootElement.GetProperty("HasReviews").GetBoolean());
            }
        }
    }
}
