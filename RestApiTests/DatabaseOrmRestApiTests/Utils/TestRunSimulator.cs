using Aquality.Selenium.Core.Logging;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj;
using DatabaseOrmRestApiTests.Framework.Utils;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Utils
{
    public class TestRunSimulator
    {
        private const int MinTestDurationMs = 1000;
        private const int MaxTestDurationMs = 5000;
        private readonly Random random = new Random();
        private readonly TestRepository testRepository;

        public TestRunSimulator(TestRepository testRepository)
        {
            this.testRepository = testRepository;
        }

        public async Task<Test> SimulateTestRunAsync(int testId)
        {
            Logger.Instance.Info($"Started test simulation on testId: {testId}");
            var test = await testRepository.GetByIdAsync(testId);
            var startTime = DateTime.Now;
            var duration = random.Next(MinTestDurationMs, MaxTestDurationMs);
            var endTime = startTime.AddMilliseconds(duration);
            var randomStatusId = GetRandomStatusId();
            test.StartTime = startTime;
            test.EndTime = endTime;
            test.StatusId = randomStatusId;
            await testRepository.UpdateAsync(test);
            Logger.Instance.Info($"Updated record by id: {testId}");
            return test;
        }

        private int GetRandomStatusId()
        {
            var values = typeof(Status).GetProperties()
            .Select(properties => (int)properties.GetValue(Configuration.RepositoriesConfig.Status))
            .ToList();
            return values[random.Next(values.Count)];
        }
    }
}
