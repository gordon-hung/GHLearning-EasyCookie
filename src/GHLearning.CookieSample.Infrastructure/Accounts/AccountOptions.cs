using GHLearning.CookieSample.Core.Accounts;

namespace GHLearning.CookieSample.Infrastructure.Accounts;
public record AccountOptions
{
	public IReadOnlyCollection<AccountEntity> Accounts { get; init; } = [];
}
