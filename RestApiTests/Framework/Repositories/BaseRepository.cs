using Aquality.Selenium.Core.Logging;
using Dapper;
using MySqlConnector;
using System.Data;
using System.Text.RegularExpressions;

namespace DatabaseOrmRestApiTests.Framework.Repositories
{
    public abstract class BaseRepository<T> where T : class
    {
        protected readonly MySqlConnection connection;
        private readonly string tableName;
        private readonly string idColumnName;
        private readonly string idPropertyName;
        private const string SelectByIdSql = "SELECT * FROM {0} WHERE {1} = @Id";
        private const string InsertSql = "INSERT INTO {0} ({1}) VALUES ({2}); SELECT LAST_INSERT_ID();";
        private const string UpdateSql = "UPDATE {0} SET {1} WHERE {2} = @{2}";
        private const string DeleteSql = "DELETE FROM {0} WHERE {1} = @Id";

        protected BaseRepository(MySqlConnection connection, string tableName, string idColumnName, string idPropertyName)
        {
            this.connection = connection;
            this.tableName = tableName;
            this.idColumnName = ToSnakeCase(idColumnName);
            this.idPropertyName = idPropertyName;
            DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        private static string ToSnakeCase(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            return Regex.Replace(input, "(?<!^)([A-Z])", "_$1").ToLower();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            Logger.Instance.Info($"Selecting by {id} from {tableName}");
            var sql = string.Format(SelectByIdSql, tableName, idColumnName);
            return await connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(T entity)
        {
            Logger.Instance.Info($"Adding new values to {tableName}");
            var properties = typeof(T).GetProperties()
                .Where(property => property.Name != idPropertyName)
                .ToList();
            var columnNames = properties.Select(property => ToSnakeCase(property.Name)).ToList();
            var paramNames = properties.Select(property => $"@{property.Name}").ToList();
            var columns = string.Join(", ", columnNames);
            var values = string.Join(", ", paramNames);
            var sql = string.Format(InsertSql, tableName, columns, values);
            return await connection.QueryFirstOrDefaultAsync<int>(sql, entity);
        }

        public async Task UpdateAsync(T entity)
        {
            var properties = typeof(T).GetProperties()
                .Where(property => property.Name != idPropertyName)
                .ToList();
            var setClause = string.Join(", ", properties.Select(property => $"{ToSnakeCase(property.Name)} = @{property.Name}"));
            var sql = string.Format(UpdateSql, tableName, setClause, idColumnName);
            Logger.Instance.Info($"Updating values by {idColumnName} on {tableName}");
            await connection.ExecuteAsync(sql, entity);
        }

        public async Task DeleteAsync(int id)
        {
            var sql = string.Format(DeleteSql, tableName, idColumnName);
            Logger.Instance.Info($"Deleting by {id} from {tableName}");
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task EnsureRecordExistanceAsync()
        {
            var entity = GetDefaultEntity();
            var idProperty = typeof(T).GetProperty(idPropertyName);
            var idValue = (int)idProperty.GetValue(entity);
            Logger.Instance.Info($"Making sure that record by {idValue} exists in {tableName}");
            var existingRecord = await GetByIdAsync(idValue);
            if (existingRecord == null)
            {
                await AddAsync(entity);
            }
        }

        protected virtual T GetDefaultEntity()
        {
            throw new NotSupportedException($"Repository {GetType().Name} does not support default entity logic.");
        }
    }
}
