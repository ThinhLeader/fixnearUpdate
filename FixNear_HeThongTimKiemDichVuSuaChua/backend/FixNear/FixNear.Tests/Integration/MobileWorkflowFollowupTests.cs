using System.Reflection;
using System.Security.Claims;
using FixNear.Domain.Models.Chatbot;
using FixNear.Domain.Models.Identity;
using FixNear.Features.Chatbot.Services;
using FixNear.Features.ServiceCatalog.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FixNear.Tests.Integration;

public class MobileWorkflowFollowupTests
{
    [DatabaseFact]
    public async Task ChatHistoryKeepsActionableSuggestionsAndRejectsOtherAccounts()
    {
        await using var fixture = await DatabaseScope.CreateAsync();
        var user = new User { FullName = "Chat test", Email = fixture.Marker + "@test.invalid", PasswordHash = "test-only", RoleType = 1, Status = 1, CreatedAt = DateTime.UtcNow };
        fixture.Db.User.Add(user);
        await fixture.Db.SaveChangesAsync();
        var conversation = new AiConversation { UserId = user.UserId, Title = "Lịch sử thử", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        fixture.Db.AiConversation.Add(conversation);
        await fixture.Db.SaveChangesAsync();
        fixture.Db.AiMessage.Add(new AiMessage { AiConversationId = conversation.AiConversationId, Role = 2, Content = "Gợi ý dịch vụ", CreatedAt = DateTime.UtcNow,
            ResultJson = "{\"reply\":\"Gợi ý dịch vụ\",\"source\":\"rules\",\"suggestions\":[{\"serviceId\":123,\"serviceName\":\"Kiểm tra điện thoại\",\"categoryName\":\"Điện thoại\"}],\"records\":[]}" });
        await fixture.Db.SaveChangesAsync();
        fixture.Db.ChangeTracker.Clear();
        var service = new ChatbotService(fixture.Db, null!, null!, null!, null!);
        var messages = await service.MessagesAsync(user.UserId, conversation.AiConversationId, null, default);
        Assert.Equal("Kiểm tra điện thoại", Assert.Single(Assert.Single(messages).Result!.Suggestions).ServiceName);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.MessagesAsync(-1, conversation.AiConversationId, null, default));
    }

    [DatabaseFact]
    public async Task SqlSchedulingKeepsOverlapChecksWithoutWorkShiftDependency()
    {
        await using var db = DatabaseScope.CreateContext();
        var definition = await db.Database.SqlQueryRaw<string>("SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.trg_WarrantySchedule_Validate')) AS Value").SingleAsync();
        Assert.DoesNotContain("WorkShift", definition, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("51302", definition);
        Assert.Contains("51304", definition);
        Assert.Null(typeof(ChatbotService).Assembly.GetType("FixNear.Features.Repairs.Controllers.WorkShiftsController"));
    }
}
