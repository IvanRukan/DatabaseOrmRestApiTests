using DatabaseOrmRestApiTests.Framework.Models;

namespace DatabaseOrmRestApiTests.Framework.Utils
{
    public static class JsonUtils
    {
        private const string EmptyJsonObject = "{}";

        public static bool IsEmptyBody<T>(ApiResponse<T> response)
        {
            return string.IsNullOrEmpty(response.RawContent) || response.RawContent == EmptyJsonObject;
        }
    }
}
