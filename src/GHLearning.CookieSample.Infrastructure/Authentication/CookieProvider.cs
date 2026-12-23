using System.Security.Claims;
using GHLearning.CookieSample.Application.Abstractions.Authentication;
using GHLearning.CookieSample.Core.Accounts;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace GHLearning.CookieSample.Infrastructure.Authentication;
internal class CookieProvider : ICookieProvider
{
	public ClaimsIdentity Create(Guid nameIdentifier, AccountEntity account)
	{
		var claims = new List<Claim>
			{
				new(ClaimTypes.NameIdentifier,nameIdentifier.ToString("N")),
				new(ClaimTypes.Name, account.Name)
			};
		return new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
	}
}
