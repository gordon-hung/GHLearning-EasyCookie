using CorrelationId;
using CorrelationId.Abstractions;
using GHLearning.CookieSample.SharedKernel;
using Microsoft.AspNetCore.Http;

namespace GHLearning.CookieSample.Infrastructure.Correlations;

internal sealed class CustomCorrelationIdProvider(ISequentialGuidGenerator sequentialGuidGenerator) : ICorrelationIdProvider
{
	public string GenerateCorrelationId(HttpContext context)
		=> context.Request.Headers[CorrelationIdOptions.DefaultHeader].FirstOrDefault()
		?? context.Items[CorrelationIdOptions.DefaultHeader]?.ToString()
		?? sequentialGuidGenerator.NewId().ToString();
}
