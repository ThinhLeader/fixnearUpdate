using FixNear.Domain.Enums;
using FixNear.Features.Payments.DTOs;
using FixNear.Features.Payments.Services;
using FixNear.Infrastructure.Persistence;
using Xunit;

namespace FixNear.Tests.Billing;

public class PaymentInputTests
{
    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(-1, 1, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 2, 1)]
    [InlineData(1, 99, 1)]
    public async Task InvalidPaymentCannotOpenTransaction(int invoiceId, int method, int userId)
    {
        using var db = new FixNearDbContext();
        var service = new PaymentService(db);
        var result = await service.CreateAsync(new CreatePaymentDto
        {
            InvoiceId = invoiceId, PaymentMethod = method
        }, userId);
        Assert.Equal(CreatePaymentStatus.InvalidInput, result.Status);
    }
}
