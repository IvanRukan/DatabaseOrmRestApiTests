using Dapper;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Utils;
using DatabaseOrmRestApiTests.Framework.Repositories;
using DatabaseOrmRestApiTests.Framework.Utils;
using MySqlConnector;
using NUnit.Framework.Interfaces;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj
{
    public class TestRepository : BaseRepository<Test>
    {
        private const string TableName = "test";
        private const string idColumnName = "id";
        private const string idPropertyName = "Id";

        public TestRepository(MySqlConnection connection) : base(connection, TableName, idColumnName, idPropertyName)
        {
        }

        public async Task<int> AddTestResultAsync(string testName, string methodName, TestStatus state, DateTime startTime, DateTime endTime)
        {
            var test = new Test
            {
                Name = testName,
                StatusId = TestResultHelper.GetStatusId(state),
                MethodName = methodName,
                ProjectId = Configuration.RepositoriesConfig.Project.Id,
                SessionId = Configuration.RepositoriesConfig.Session.Id,
                StartTime = startTime,
                EndTime = endTime,
                Env = Configuration.RepositoriesConfig.Env,
                AuthorId = Configuration.RepositoriesConfig.Author.Id,
                Browser = Configuration.RepositoriesConfig.Browser
            };
            return await AddAsync(test);
        }

        public async Task<IEnumerable<Test>> GetTestsWithRepeatingDigitsAsync()
        {
            var sql = "SELECT * FROM test WHERE id REGEXP '([0-9])\\1' LIMIT 10";
            return await connection.QueryAsync<Test>(sql);
        }
    }
}
