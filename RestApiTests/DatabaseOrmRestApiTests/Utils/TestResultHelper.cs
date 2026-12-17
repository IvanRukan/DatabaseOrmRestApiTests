using DatabaseOrmRestApiTests.Framework.Utils;
using NUnit.Framework.Interfaces;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Utils
{
    public class TestResultHelper
    {
        public static int GetStatusId(TestStatus state)
        {
            return state switch
            {
                TestStatus.Passed => Configuration.RepositoriesConfig.Status.Passed,
                TestStatus.Failed => Configuration.RepositoriesConfig.Status.Failed,
                TestStatus.Skipped => Configuration.RepositoriesConfig.Status.Skipped,
                _ => throw new ArgumentOutOfRangeException(nameof(state), $"Unknown test status: {state}")
            };
        }
    }
}
