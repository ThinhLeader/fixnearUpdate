using System.Text.Json;
using FixNear.Features.Notifications.Services;
using Xunit;

namespace FixNear.Tests.Web;

public class FcmPayloadTests
{
    [Fact]
    public void ModernAndroidIdentifierUsesFidWithoutBreakingLegacyTokenTargets()
    {
        var modern = JsonSerializer.SerializeToElement(FcmMessagePayload.Create("fid:fixture-installation-id", 1, 2)).GetProperty("message");
        Assert.Equal("fixture-installation-id", modern.GetProperty("fid").GetString());
        Assert.False(modern.TryGetProperty("token", out _));
        Assert.False(modern.TryGetProperty("notification", out _));
        Assert.False(modern.GetProperty("android").TryGetProperty("notification", out _));
        Assert.Equal("high", modern.GetProperty("android").GetProperty("priority").GetString());
        var legacy = JsonSerializer.SerializeToElement(FcmMessagePayload.Create("legacy-token", 1, 2)).GetProperty("message");
        Assert.Equal("legacy-token", legacy.GetProperty("token").GetString());
        Assert.False(legacy.TryGetProperty("fid", out _));
    }

    [Fact]
    public void AndroidPushContainsOnlyGenericTextAndAuthenticatedLookupIdentifiers()
    {
        var json = JsonSerializer.SerializeToElement(FcmMessagePayload.Create("test-device-token", 123, 456)).GetProperty("message");
        Assert.Equal("Bạn có thông báo mới.", json.GetProperty("notification").GetProperty("body").GetString());
        Assert.Equal("123", json.GetProperty("data").GetProperty("userId").GetString());
        Assert.Equal("456", json.GetProperty("data").GetProperty("notificationId").GetString());
        Assert.Equal(2, json.GetProperty("data").EnumerateObject().Count());
        Assert.Equal("fixnear_updates", json.GetProperty("android").GetProperty("notification").GetProperty("channel_id").GetString());
    }
}
