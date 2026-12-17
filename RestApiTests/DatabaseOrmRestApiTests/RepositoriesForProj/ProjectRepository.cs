using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.Framework.Repositories;
using DatabaseOrmRestApiTests.Framework.Utils;
using MySqlConnector;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj
{
    public class ProjectRepository : BaseRepository<Project>
    {
        private const string TableName = "project";
        private const string idColumnName = "id";
        private const string idPropertyName = "Id";

        public ProjectRepository(MySqlConnection connection) : base(connection, TableName, idColumnName, idPropertyName)
        {
        }

        protected override Project GetDefaultEntity() => new()
        {
            Id = Configuration.RepositoriesConfig.Project.Id,
            Name = Configuration.RepositoriesConfig.Project.Name,
        };
    }
}
