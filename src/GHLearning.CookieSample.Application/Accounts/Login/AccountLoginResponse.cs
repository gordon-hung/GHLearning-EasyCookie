using System.Security.Claims;

namespace GHLearning.CookieSample.Application.Accounts.Login;
public record AccountLoginResponse(
	ClaimsIdentity ClaimsIdentity);
