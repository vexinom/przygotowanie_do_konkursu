using System.Security.Claims;
using Backend.Extensions;

namespace Backend.Tests;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetUserId_WithValidNameIdentifier_ReturnsGuid()
    {
        var expected = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, expected.ToString())],
            "test"));

        var actual = principal.GetUserId();

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public void GetUserId_WithoutValidNameIdentifier_ThrowsUnauthorized(string? value)
    {
        var claims = value is null
            ? Array.Empty<Claim>()
            : [new Claim(ClaimTypes.NameIdentifier, value)];
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));

        Assert.Throws<UnauthorizedAccessException>(() => principal.GetUserId());
    }
}
