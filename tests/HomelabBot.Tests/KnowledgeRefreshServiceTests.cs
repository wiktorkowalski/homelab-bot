using HomelabBot.Services;

namespace HomelabBot.Tests;

public class KnowledgeRefreshServiceTests
{
    [Fact]
    public void ConfidenceAfterMiss_RefreshFact_DropsToZeroAtOnce()
    {
        Assert.Equal(0, KnowledgeRefreshService.ConfidenceAfterMiss("auto_refresh", 0.9));
    }

    [Fact]
    public void ConfidenceAfterMiss_OtherSource_FadesByPenalty()
    {
        Assert.Equal(0.5, KnowledgeRefreshService.ConfidenceAfterMiss("discovered", 0.8), precision: 10);
    }
}
