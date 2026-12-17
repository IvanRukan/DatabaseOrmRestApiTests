using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects;
using DatabaseOrmRestApiTests.Framework.Models;
using DatabaseOrmRestApiTests.Framework.Utils;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Services
{
    public class UsersService : ApiClient
    {
        private const string Endpoint = "/users";

        public UsersService() : base(Configuration.ApiConfig.BaseUrl) { }

        public async Task<ApiResponse<List<User>>> GetAllUsersAsync() => await GetAsync<List<User>>(Endpoint);

        public async Task<ApiResponse<User>> GetUserByIdAsync(int id) => await GetAsync<User>(Endpoint, id.ToString());
    }
}
