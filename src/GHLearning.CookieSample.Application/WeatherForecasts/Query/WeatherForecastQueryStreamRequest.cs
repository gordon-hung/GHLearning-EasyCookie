using MediatR;

namespace GHLearning.CookieSample.Application.WeatherForecasts.Query;
public record WeatherForecastQueryStreamRequest(
	int Count) : IStreamRequest<WeatherForecastQueryResponse>;