using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.Framework.Utils;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Utils
{
    public class TestCopyCreator
    {
        public static Test CreateCopy(Test original)
        {
            var copy = new Test
            {
                Name = original.Name,
                StatusId = original.StatusId,
                MethodName = original.MethodName,
                ProjectId = Configuration.RepositoriesConfig.Project.Id,
                SessionId = original.SessionId,
                StartTime = original.StartTime,
                EndTime = original.EndTime,
                Env = original.Env,
                Browser = original.Browser,
                AuthorId = Configuration.RepositoriesConfig.Author.Id
            };
            return copy;
        }
    }
}
