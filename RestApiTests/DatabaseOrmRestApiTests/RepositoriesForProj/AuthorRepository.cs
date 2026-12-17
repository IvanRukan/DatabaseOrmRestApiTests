using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.Framework.Repositories;
using DatabaseOrmRestApiTests.Framework.Utils;
using MySqlConnector;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj
{
    public class AuthorRepository : BaseRepository<Author>
    {
        private const string TableName = "author";
        private const string idColumnName = "id";
        private const string idPropertyName = "Id";

        public AuthorRepository(MySqlConnection connection) : base(connection, TableName, idColumnName, idPropertyName)
        {
        }

        protected override Author GetDefaultEntity() => new()
        {
            Id = Configuration.RepositoriesConfig.Author.Id,
            Name = Configuration.RepositoriesConfig.Author.Name,
            Email = Configuration.RepositoriesConfig.Author.Email,
            Login = Configuration.RepositoriesConfig.Author.Login
        };
    }
}
