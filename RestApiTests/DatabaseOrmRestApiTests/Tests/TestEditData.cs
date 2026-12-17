using Aquality.Selenium.Core.Logging;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Utils;
using DatabaseOrmRestApiTests.Framework.TestBases;
using DatabaseOrmRestApiTests.Framework.Utils;
using MySqlConnector;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Tests
{
    public class TestEditData : BaseTest
    {
        private MySqlConnection connection;
        private List<int> copiedTestsIds = new List<int>();

        [SetUp]
        public async Task CopyTestsSetUpAsync()
        {
            connection = new MySqlConnection(DbConnectionHelper.ConnectionString);
            await connection.OpenAsync();
            await new ProjectRepository(connection).EnsureRecordExistanceAsync();
            await new AuthorRepository(connection).EnsureRecordExistanceAsync();
            Logger.Instance.Info("Getting tests with same id numbers");
            var testRepo = new TestRepository(connection);
            var testsToCopy = await testRepo.GetTestsWithRepeatingDigitsAsync();
            Logger.Instance.Info("Started duplicating test records");
            foreach (var test in testsToCopy)
            {
                var copy = TestCopyCreator.CreateCopy(test);
                var newId = await testRepo.AddAsync(copy);
                copiedTestsIds.Add(newId);
            }
        }

        [Test]
        public async Task EditTestDataAsync()
        {
            var testRepo = new TestRepository(connection);
            var simulator = new TestRunSimulator(testRepo);
            var copiedTests = new List<Test>();
            foreach (var testId in copiedTestsIds)
            {
                var test = await testRepo.GetByIdAsync(testId);
                copiedTests.Add(test);
            }
            var updatedTests = new List<Test>();
            foreach (var testId in copiedTestsIds)
            {
                var updated = await simulator.SimulateTestRunAsync(testId);
                updatedTests.Add(updated);
            }
            Logger.Instance.Info("Checking if update was successful...");
            foreach (var (original, updated) in copiedTests.Zip(updatedTests))
            {
                Assert.That(original, Is.Not.EqualTo(updated), $"Тест с ID {original.Id} не изменился после симуляции");
            }

        }

        [TearDown]
        public async Task CleanupTearDownAsync()
        {
            Logger.Instance.Info("Started cleaning up duplicate records");
            var testRepository = new TestRepository(connection);
            foreach (var testId in copiedTestsIds)
            {
                await testRepository.DeleteAsync(testId);
            }
            await connection.CloseAsync();
            connection.Dispose();
        }
    }
}
