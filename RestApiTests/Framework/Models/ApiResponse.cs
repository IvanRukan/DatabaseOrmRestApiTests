using System.Net;

namespace DatabaseOrmRestApiTests.Framework.Models
{
    public class ApiResponse<T>
    {
        public HttpStatusCode StatusCode { get; init; }
        public string ContentType { get; init; }
        public T Data { get; init; }
        public string RawContent { get; init; }
    }
}
