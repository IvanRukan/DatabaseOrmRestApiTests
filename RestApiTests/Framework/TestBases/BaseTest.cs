using Aquality.Selenium.Core.Logging;

namespace DatabaseOrmRestApiTests.Framework.TestBases
{
    public abstract class BaseTest
    {
        [SetUp]
        public void SetUp() => Logger.Instance.Info($"Starting test: {TestContext.CurrentContext.Test.Name}");

        [TearDown]
        public void TearDown() => Logger.Instance.Info($"Finished test: {TestContext.CurrentContext.Test.Name}");
    }
}
