using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.Framework.Repositories;
using DatabaseOrmRestApiTests.Framework.Utils;
using MySqlConnector;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj
{
    public class SessionRepository : BaseRepository<Session>
    {
        private const string TableName = "session";
        private const string idColumnName = "id";
        private const string idPropertyName = "Id";

        public SessionRepository(MySqlConnection connection) : base(connection, TableName, idColumnName, idPropertyName)
        {
        }

        protected override Session GetDefaultEntity() => new()
        {
            Id = Configuration.RepositoriesConfig.Session.Id,
            SessionKey = Configuration.RepositoriesConfig.Session.SessionKey,
            BuildNumber = Configuration.RepositoriesConfig.Session.BuildNumber,
            CreatedTime = DateTime.Now
        };
    }
}
