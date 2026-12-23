using GHLearning.CookieSample.Core.Accounts;

namespace GHLearning.CookieSample.Application.Abstractions.Authentication;
public interface IAccountContext
{
	Guid NameIdentifier { get; }
	AccountEntity Account { get; }
}
