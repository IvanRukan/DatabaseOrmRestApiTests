using Aquality.Selenium.Core.Logging;
using DatabaseOrmRestApiTests.Framework.Models;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace DatabaseOrmRestApiTests.Framework.Utils
{
    public abstract class ApiClient
    {
        private const char UrlSeparator = '/';
        private readonly HttpClient httpClient;
        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        protected ApiClient(string baseUrl)
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri($"{baseUrl.TrimEnd(UrlSeparator)}{UrlSeparator}");
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
        }

        protected string BuildUrl(params string[] segments) => string.Join(UrlSeparator, segments.Select(segment => segment.Trim(UrlSeparator)));

        protected async Task<HttpResponseMessage> GetRawAsync(string endpoint)
        {
            var relativePath = endpoint.TrimStart(UrlSeparator);
            Logger.Instance.Info($"GET {relativePath}");
            var response = await httpClient.GetAsync(relativePath);
            Logger.Instance.Info($"Response status: {(int)response.StatusCode} {response.StatusCode}");
            return response;
        }

        protected async Task<HttpResponseMessage> GetRawAsync(params string[] segments) => await GetRawAsync(BuildUrl(segments));

        protected async Task<HttpResponseMessage> PostRawAsync<T>(string endpoint, T data)
        {
            var relativePath = endpoint.TrimStart(UrlSeparator);
            var json = JsonSerializer.Serialize(data);
            Logger.Instance.Info($"POST {relativePath} with body: {json}");
            var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);
            var response = await httpClient.PostAsync(relativePath, content);
            Logger.Instance.Info($"Response status: {(int)response.StatusCode} {response.StatusCode}");
            return response;
        }

        protected async Task<HttpResponseMessage> PostRawAsync<T>(T data, params string[] segments) => await PostRawAsync(BuildUrl(segments), data);

        protected async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
        {
            var response = await GetRawAsync(endpoint);
            return await CreateApiResponseAsync<T>(response);
        }

        protected async Task<ApiResponse<T>> GetAsync<T>(params string[] segments)
            => await GetAsync<T>(BuildUrl(segments));

        protected async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            var response = await PostRawAsync(endpoint, data);
            return await CreateApiResponseAsync<TResponse>(response);
        }

        protected async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(TRequest data, params string[] segments)
            => await PostAsync<TRequest, TResponse>(BuildUrl(segments), data);


        private static async Task<ApiResponse<T>> CreateApiResponseAsync<T>(HttpResponseMessage response)
        {
            var contentType = response.Content.Headers.ContentType?.MediaType ?? string.Empty;
            var content = await response.Content.ReadAsStringAsync();

            T data = default;
            if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(content))
            {
                data = JsonSerializer.Deserialize<T>(content, options);
            }
            return new ApiResponse<T>
            {
                StatusCode = response.StatusCode,
                ContentType = contentType,
                Data = data,
                RawContent = content
            };
        }
    }
}
