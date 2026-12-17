using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects;
using DatabaseOrmRestApiTests.Framework.Models;
using DatabaseOrmRestApiTests.Framework.Utils;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Services
{
    public class PostsService : ApiClient
    {
        private const string Endpoint = "/posts";

        public PostsService() : base(Configuration.ApiConfig.BaseUrl) { }

        public async Task<ApiResponse<List<Post>>> GetAllPostsAsync() => await GetAsync<List<Post>>(Endpoint);

        public async Task<ApiResponse<Post>> GetPostByIdAsync(int id) => await GetAsync<Post>(Endpoint, id.ToString());

        public async Task<ApiResponse<Post>> CreatePostAsync(Post post) => await PostAsync<Post, Post>(post, Endpoint);
    }
}
