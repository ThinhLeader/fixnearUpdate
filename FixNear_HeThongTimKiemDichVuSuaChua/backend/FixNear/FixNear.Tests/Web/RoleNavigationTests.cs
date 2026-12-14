using FixNear.Controllers;
using FixNear.Helpers;
using Xunit;

namespace FixNear.Tests.Web;

public class RoleNavigationTests
{
    [Theory]
    [InlineData(1, "Customer")]
    [InlineData(2, "Manager")]
    [InlineData(3, "Technician")]
    [InlineData(4, "Admin")]
    [InlineData(0, "")]
    [InlineData(999, "")]
    public void RolesNavigateToTheirOwnArea(int role, string area) =>
        Assert.Equal(area, AccountController.RoleArea(role));

    [Fact]
    public void HistoryHasReadableVietnameseAndHidesInternalIdentifiers() =>
        Assert.Equal("Khách hàng chấp nhận báo giá", WebDisplay.HistoryText("Customer chấp nhận báo giá #123"));

    [Fact]
    public void MissingHistoryHasAnEmptyState() =>
        Assert.Equal("Chưa có ghi chú", WebDisplay.HistoryText(null));
}
