using FixNear.Domain.Enums;
using FixNear.Features.Shops.DTOs;
using Xunit;

namespace FixNear.Tests.Web;

public class InvitationStatusContractTests
{
    [Theory]
    [InlineData(TechnicianShopInvitationStatus.Pending, "Chờ phản hồi")]
    [InlineData(TechnicianShopInvitationStatus.Accepted, "Đã chấp nhận")]
    [InlineData(TechnicianShopInvitationStatus.Rejected, "Đã từ chối")]
    [InlineData(TechnicianShopInvitationStatus.Expired, "Đã hết hạn")]
    [InlineData(TechnicianShopInvitationStatus.Cancelled, "Đã hủy")]
    public void ApiStatusNameMatchesTheBusinessEnum(TechnicianShopInvitationStatus status, string title)
    {
        Assert.Equal(title, new TechnicianInvitationResponseDto { Status = (int)status }.StatusName);
    }
}
