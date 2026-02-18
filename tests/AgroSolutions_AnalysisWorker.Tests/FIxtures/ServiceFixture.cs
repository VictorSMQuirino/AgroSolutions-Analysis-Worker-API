using AutoFixture;

namespace AgroSolutions_AnalysisWorker.Tests.FIxtures;

public abstract class ServiceFixture
{
    protected readonly Fixture _fixture;

    public ServiceFixture()
    {
        _fixture = new();
    }
}
