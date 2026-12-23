using GHLearning.CookieSample.SharedKernel;

namespace GHLearning.CookieSample.Infrastructure;
internal class SequentialGuidGenerator : ISequentialGuidGenerator
{
	public Guid NewId() => SequentialGuid.GuidV7.NewGuid();
}
