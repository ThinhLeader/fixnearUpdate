using FixNear.Features.ServiceCatalog.Controllers;
using FixNear.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace FixNear.Tests.Catalog;

public class ServiceSearchTests
{
    // An unconfigured context intentionally fails if invalid input ever reaches the database.
    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 51)]
    [InlineData(-1, 10)]
    public async Task InvalidPaginationIsRejectedBeforeDatabaseAccess(int page, int pageSize)
    {
        using var db = new FixNearDbContext();
        var controller = new ServiceController(null!, db);
        Assert.IsType<BadRequestObjectResult>(await controller.SearchServices(null, null, page, pageSize));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task InvalidCategoryIsRejected(int categoryId)
    {
        using var db = new FixNearDbContext();
        var controller = new ServiceController(null!, db);
        Assert.IsType<BadRequestObjectResult>(await controller.SearchServices(null, categoryId));
    }

    [Fact]
    public async Task ExcessiveKeywordIsRejected()
    {
        using var db = new FixNearDbContext();
        var controller = new ServiceController(null!, db);
        Assert.IsType<BadRequestObjectResult>(await controller.SearchServices(new string('a', 101), null));
    }
}
