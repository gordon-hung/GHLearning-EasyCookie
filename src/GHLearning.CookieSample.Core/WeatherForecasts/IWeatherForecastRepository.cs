namespace GHLearning.CookieSample.Core.WeatherForecasts;
public interface IWeatherForecastRepository
{
	IAsyncEnumerable<WeatherForecastEntity> QueryAsync(int count, CancellationToken cancellationToken = default);
}
