using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.Framework.Repositories;
using MySqlConnector;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj
{
    public class StatusRepository : BaseRepository<Status>
    {
        private const string TableName = "status";
        private const string idColumnName = "id";
        private const string idPropertyName = "Id";

        public StatusRepository(MySqlConnection connection) : base(connection, TableName, idColumnName, idPropertyName)
        {
        }
    }
}
