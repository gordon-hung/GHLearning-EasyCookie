using System.Security.Claims;
using GHLearning.CookieSample.Core.Accounts;

namespace GHLearning.CookieSample.Application.Abstractions.Authentication;
public interface ICookieProvider
{
	ClaimsIdentity Create(Guid nameIdentifier, AccountEntity account);
}
