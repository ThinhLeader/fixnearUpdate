using FixNear.Features.ServiceCatalog.Controllers;
using FixNear.Features.ServiceCatalog.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Xunit;

namespace FixNear.Tests.Integration;

public class CatalogDatabaseTests
{
    [DatabaseFact]
    public async Task CatalogOnlyExposesActiveServicesInActiveCategories()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var service = new ServiceService(fixture.Db, null!);
        var result = await service.GetServicesAsync();
        Assert.Contains(result, item => item.ServiceId == fixture.VisibleService.ServiceId);
        Assert.DoesNotContain(result, item => item.ServiceId == fixture.InactiveService.ServiceId);
        Assert.DoesNotContain(result, item => item.ServiceId == fixture.ServiceInHiddenCategory.ServiceId);
        var detail = await service.GetServiceByIdAsync(fixture.VisibleService.ServiceId);
        Assert.Equal(fixture.ActiveCategory.ServiceCategoryId, detail.CategoryId);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetServiceByIdAsync(fixture.InactiveService.ServiceId));
    }

    [DatabaseFact]
    public async Task SearchCombinesKeywordAndCategoryUsingRealSql()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var controller = new ServiceController(new ServiceService(fixture.Db, null!), fixture.Db);
        var result = Assert.IsType<OkObjectResult>(await controller.SearchServices(
            fixture.Marker, fixture.ActiveCategory.ServiceCategoryId, 1, 10));
        var json = JsonSerializer.SerializeToElement(result.Value);
        var items = json.GetProperty("data");
        Assert.Equal(1, items.GetArrayLength());
        Assert.Equal(fixture.VisibleService.ServiceId, items[0].GetProperty("ServiceId").GetInt32());
    }

    [DatabaseFact]
    public async Task FixtureDisposalLeavesNoTestRows()
    {
        string marker;
        await using (var fixture = await DatabaseScope.CreateAsync()) { marker = fixture.Marker; }
        await using var db = DatabaseScope.CreateContext();
        Assert.False(await db.ServiceCategory.AnyAsync(item => item.CategoryName.StartsWith(marker)));
        Assert.False(await db.Service.AnyAsync(item => item.ServiceName.StartsWith(marker)));
    }
}
