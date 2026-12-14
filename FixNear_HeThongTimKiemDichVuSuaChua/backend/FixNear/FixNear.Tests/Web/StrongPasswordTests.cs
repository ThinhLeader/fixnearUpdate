using FixNear.Infrastructure.Validation;
using Xunit;

namespace FixNear.Tests.Web;
public class StrongPasswordTests
{
    [Theory]
    [InlineData("Strong123!", true)]
    [InlineData("Strong123", false)]
    [InlineData("strong123!", false)]
    [InlineData("STRONG123!", false)]
    [InlineData("Strong 123!", false)]
    [InlineData("Short1!", false)]
    public void NewSecretsUseSameRulesAsMobile(string password, bool valid)
        => Assert.Equal(valid, new StrongPasswordAttribute().IsValid(password));
}
