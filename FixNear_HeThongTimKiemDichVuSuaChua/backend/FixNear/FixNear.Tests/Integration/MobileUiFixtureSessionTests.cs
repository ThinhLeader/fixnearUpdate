using System.Net.Http.Json;
using System.Text.Json;
using FixNear.Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FixNear.Tests.Integration;

public sealed class MobileUiFixtureFactAttribute : FactAttribute
{
    public MobileUiFixtureFactAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FIXNEAR_UI_FIXTURE_DIRECTORY")))
            Skip = "Run explicitly with a local fixture directory and complete the emulator handshake.";
    }
}

// Đây là fixture UI có commit tạm để app qua HTTP nhìn thấy dữ liệu. Finally xóa đúng các ID tự tạo.
public class MobileUiFixtureSessionTests
{
    [MobileUiFixtureFact]
    public async Task ProvisionFourOwnAccountsUntilEmulatorCompletesThenRemoveThem()
    {
        var directory = Environment.GetEnvironmentVariable("FIXNEAR_UI_FIXTURE_DIRECTORY")!;
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "accounts.json");
        var ready = Path.Combine(directory, "ready");
        var done = Path.Combine(directory, "done");
        var marker = "ui_" + Guid.NewGuid().ToString("N")[..8];
        var users = new List<User>();
        await using var db = DatabaseScope.CreateContext();
        using var http = new HttpClient { BaseAddress = new Uri(Environment.GetEnvironmentVariable("FIXNEAR_UI_API_URL") ?? "http://127.0.0.1:5150/"), Timeout = TimeSpan.FromSeconds(30) };
        try
        {
            var snapshots = new List<object>();
            foreach (var (key, title, role, partner) in new[] { ("customer", "Khách hàng thử UI", 1, false), ("manager", "Quản lý thử UI", 2, false), ("partner", "Chủ cửa hàng thử UI", 2, true), ("technician", "Kỹ thuật viên thử UI", 3, false) })
            {
                var password = Guid.NewGuid().ToString("N") + "A9!";
                var user = new User { FullName = title, Email = marker + key[..1] + "@mobile-test.invalid", RoleType = role, Status = 1, CreatedAt = DateTime.UtcNow };
                user.PasswordHash = new PasswordHasher<User>().HashPassword(user, password);
                db.User.Add(user); users.Add(user);
                if (role == 1) user.CustomerProfile = new() { CreatedAt = DateTime.UtcNow };
                if (role == 2) user.ManagerProfile = new() { IsPartner = partner, CreatedAt = DateTime.UtcNow };
                if (role == 3) user.TechnicianProfile = new() { TechnicianStatus = 1, CreatedAt = DateTime.UtcNow };
                await db.SaveChangesAsync();
                using var response = await http.PostAsJsonAsync("api/auth/login", new { email = user.Email, password });
                Assert.True(response.IsSuccessStatusCode, "Fixture login should succeed without sending email.");
                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var data = json.RootElement.GetProperty("data");
                Assert.Equal(partner, data.GetProperty("isPartner").GetBoolean());
                if (Environment.GetEnvironmentVariable("FIXNEAR_UI_CHECK_UPDATE") == "1")
                {
                    // Chỉ sửa tài khoản tự tạo rồi xóa trong finally; kiểm tra cả routing/JSON/auth thật.
                    using var update = new HttpRequestMessage(HttpMethod.Put, "api/profile/me");
                    update.Headers.Authorization = new("Bearer", data.GetProperty("token").GetString());
                    update.Content = JsonContent.Create(new { fullName = title, dateOfBirth = "1998-05-12", gender = 1 });
                    using var saved = await http.SendAsync(update);
                    Assert.True(saved.IsSuccessStatusCode, $"Profile PUT for {key}: HTTP {(int)saved.StatusCode}");
                    using var profile = JsonDocument.Parse(await saved.Content.ReadAsStringAsync());
                    Assert.Equal(title, profile.RootElement.GetProperty("fullName").GetString());
                    Assert.True(profile.RootElement.GetProperty("gender").GetBoolean());
                    Assert.Equal("1998-05-12", profile.RootElement.GetProperty("dateOfBirth").GetString());
                }
                snapshots.Add(new { key, userId = user.UserId, fullName = title, roleType = role,
                    token = data.GetProperty("token").GetString(), refreshToken = data.GetProperty("refreshToken").GetString() });
            }
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(snapshots));
            await File.WriteAllTextAsync(ready, "4");
            var deadline = DateTime.UtcNow.AddMinutes(8);
            while (!File.Exists(done) && DateTime.UtcNow < deadline) await Task.Delay(500);
            Assert.True(File.Exists(done), "Emulator should signal completion within the fixture window.");
        }
        finally
        {
            var ids = users.Where(u => u.UserId > 0).Select(u => u.UserId).ToArray();
            if (ids.Length > 0)
            {
                await db.RefreshSessions.Where(x => ids.Contains(x.UserId)).ExecuteDeleteAsync();
                await db.CustomerProfile.Where(x => ids.Contains(x.UserId)).ExecuteDeleteAsync();
                await db.ManagerProfile.Where(x => ids.Contains(x.UserId)).ExecuteDeleteAsync();
                await db.TechnicianProfile.Where(x => ids.Contains(x.UserId)).ExecuteDeleteAsync();
                await db.User.Where(x => ids.Contains(x.UserId) && x.Email != null && x.Email.StartsWith(marker)).ExecuteDeleteAsync();
                Assert.False(await db.User.AnyAsync(x => x.Email != null && x.Email.StartsWith(marker)));
            }
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(ready)) File.Delete(ready);
        }
    }
}

