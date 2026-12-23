using MediatR;

namespace GHLearning.CookieSample.Application.Accounts.Login;
public record AccountLoginRequest(
	string Account,
	string Password) : IRequest<AccountLoginResponse>;
