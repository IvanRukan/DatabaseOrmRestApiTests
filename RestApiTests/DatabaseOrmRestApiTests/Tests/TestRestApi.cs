using Aquality.Selenium.Core.Logging;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.RepositoriesForProj;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Services;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Utils;
using DatabaseOrmRestApiTests.Framework.TestBases;
using DatabaseOrmRestApiTests.Framework.Utils;
using MySqlConnector;
using System.Net;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Tests;

public class TestRestApi : BaseTest
{
    private MySqlConnection connection;
    private DateTime startTime;

    [SetUp]
    public async Task RestApiSetUpAsync()
    {
        startTime = DateTime.Now;
        connection = new MySqlConnection(DbConnectionHelper.ConnectionString);
        await connection.OpenAsync();
        await new ProjectRepository(connection).EnsureRecordExistanceAsync();
        await new AuthorRepository(connection).EnsureRecordExistanceAsync();
        await new SessionRepository(connection).EnsureRecordExistanceAsync();
    }

    [Test]
    public async Task RestApiTestAsync()
    {
        var usersService = new UsersService();
        var postsService = new PostsService();

        Logger.Instance.Info("Step 1: Getting all posts");
        var postsResponse = await postsService.GetAllPostsAsync();
        Assert.That(postsResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Код статуса не {HttpStatusCode.OK}");
        Assert.That(postsResponse.Data, Is.Not.Null, "Ответ не является валидным JSON-ом");
        Assert.That(postsResponse.Data, Is.Ordered.By(nameof(Post.Id)), "Посты не отсортированы по id");

        Logger.Instance.Info($"Step 2: Getting existing post with id {TestDataProvider.TestData.PostIds.Existing}");
        var existingPostResponse = await postsService.GetPostByIdAsync(TestDataProvider.TestData.PostIds.Existing);
        Assert.That(existingPostResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Код статуса не {HttpStatusCode.OK}");
        var existingPost = existingPostResponse.Data;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(existingPost.UserId, Is.EqualTo(TestDataProvider.TestData.PostIds.PostUserId), "UserId не совпадает");
            Assert.That(existingPost.Id, Is.EqualTo(TestDataProvider.TestData.PostIds.Existing), "Id поста не совпадает");
            Assert.That(existingPost.Title, Is.Not.Empty, "Заголовок пуст");
            Assert.That(existingPost.Body, Is.Not.Empty, "Тело поста пусто");
        }

        Logger.Instance.Info($"Step 3: Getting non-existing post with id {TestDataProvider.TestData.PostIds.NonExisting}");
        var nonExistingPostResponse = await postsService.GetPostByIdAsync(TestDataProvider.TestData.PostIds.NonExisting);
        Assert.That(nonExistingPostResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), $"Код статуса не {HttpStatusCode.NotFound}");
        Assert.That(JsonUtils.IsEmptyBody(nonExistingPostResponse), Is.True, "Тело ответа должно быть пустым или содержать пустой объект");

        Logger.Instance.Info($"Step 4: Creating new post with userId {TestDataProvider.TestData.PostIds.UserIdForCreation}");
        var newPost = new Post
        {
            Id = null,
            UserId = TestDataProvider.TestData.PostIds.UserIdForCreation,
            Title = RandomDataGenerator.RandomString(Configuration.ApiConfig.Generation.TitleMinLength, Configuration.ApiConfig.Generation.TitleMaxLength),
            Body = RandomDataGenerator.RandomString(Configuration.ApiConfig.Generation.BodyMinLength, Configuration.ApiConfig.Generation.BodyMaxLength)
        };
        var createPostResponse = await postsService.CreatePostAsync(newPost);
        Assert.That(createPostResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), $"Код статуса не {HttpStatusCode.Created}");
        var createdPost = createPostResponse.Data;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(createdPost.UserId, Is.EqualTo(newPost.UserId), "UserId не совпадает");
            Assert.That(createdPost.Title, Is.EqualTo(newPost.Title), "Заголовок не совпадает");
            Assert.That(createdPost.Body, Is.EqualTo(newPost.Body), "Тело не совпадает");
            Assert.That(createdPost.Id.HasValue, Is.True, "У созданного поста должен быть Id");
        }

        Logger.Instance.Info($"Step 5: Getting all users and verifying user with id {TestDataProvider.TestData.ExpectedUser.Id}");
        var usersResponse = await usersService.GetAllUsersAsync();
        Assert.That(usersResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Код статуса не {HttpStatusCode.OK}");
        Assert.That(usersResponse.Data, Is.Not.Null, "Ответ не является валидным JSON-ом");
        var users = usersResponse.Data;
        var expectedUser = TestDataProvider.TestData.ExpectedUser;
        var actualUser = users.FirstOrDefault(user => user.Id == expectedUser.Id);
        Assert.That(actualUser, Is.EqualTo(expectedUser), $"Пользователь с id {actualUser.Id} не соответствует ожидаемому");

        Logger.Instance.Info($"Step 6: Getting user with id {TestDataProvider.TestData.ExpectedUser.Id}");
        var sameUserResponse = await usersService.GetUserByIdAsync(TestDataProvider.TestData.ExpectedUser.Id);
        Assert.That(sameUserResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Код статуса не {HttpStatusCode.OK}");
        var sameUser = sameUserResponse.Data;
        Assert.That(sameUser, Is.EqualTo(actualUser), $"Пользователь с id {sameUser.Id} не соответствует полученному на предыдущем шаге {actualUser.Id}");
    }

    [TearDown]
        public async Task RestApiTearDownAsync()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var methodName = TestContext.CurrentContext.Test.MethodName;
            var name = TestContext.CurrentContext.Test.Name;
            var endTime = DateTime.Now;
            var testRepo = new TestRepository(connection);
            await testRepo.AddTestResultAsync(name, methodName, status, startTime, endTime);
            await connection.CloseAsync();
            connection.Dispose();
        }
}
