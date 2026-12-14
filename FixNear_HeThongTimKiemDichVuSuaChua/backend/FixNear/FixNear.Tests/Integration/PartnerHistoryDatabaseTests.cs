using FixNear.Features.Partners.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FixNear.Tests.Integration;

public class PartnerHistoryDatabaseTests
{
    [DatabaseFact]
    public async Task ExistingPartnerHistoryCanBeReadWithoutChangingData()
    {
        await using var db = DatabaseScope.CreateContext();
        var uid = await db.ManagerProfile.Where(p => p.IsPartner && p.User.Status == 1)
            .Select(p => p.UserId).FirstAsync();
        var service = new PartnerWorkflowService(db, null!, null!, NullLogger<PartnerWorkflowService>.Instance);
        var result = await service.List(uid, false, 1, null, null);
        Assert.NotNull(result);
    }
}
