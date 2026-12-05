using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using TrelloDotNet.Model;

namespace TrelloDotNet.Control
{
    internal class ApiRequestController
    {
        private const string BaseUrl = "https://api.trello.com/1/";
        private const string NonApiBaseUrl = "https://trello.com/1/";
        private static readonly MediaTypeWithQualityHeaderValue JsonAcceptHeader = new MediaTypeWithQualityHeaderValue("application/json");
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _token;
        private readonly string _queryStringCredentials;
        private readonly AuthenticationHeaderValue _oauthHeaderValue;
        private readonly ITrelloOAuth2TokenProvider _oauth2TokenProvider;
        private readonly TrelloClient _client;

        internal HttpClient HttpClient => _httpClient;

        internal ApiRequestController(HttpClient httpClient, string apiKey, string token, TrelloClient client)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
            _token = token;
            _queryStringCredentials = $"key={_apiKey}&token={_token}";
            _oauthHeaderValue = AuthenticationHeaderValue.Parse($"OAuth oauth_consumer_key=\"{_apiKey}\", oauth_token=\"{_token}\"");
            _client = client;
        }

        internal ApiRequestController(HttpClient httpClient, ITrelloOAuth2TokenProvider oauth2TokenProvider, TrelloClient client)
        {
            _httpClient = httpClient;
            _queryStringCredentials = string.Empty;
            _oauth2TokenProvider = oauth2TokenProvider;
            _client = client;
        }

        public string Token => _token;

        public string ApiKey => _apiKey;

        internal bool UsesOAuth2 => _oauth2TokenProvider != null;

        internal Task<T> Get<T>(string suffix, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            return SendAndDeserializeAsync(HttpMethod.Get, BuildUri(suffix, parameters), null, GetRequiredTypeInfo<T>(), 0, cancellationToken);
        }

        [RequiresUnreferencedCode("Deserializing arbitrary custom types may require types that cannot be statically analyzed.")]
        [RequiresDynamicCode("Deserializing arbitrary custom types may require dynamic code generation.")]
        internal Task<T> GetCustom<T>(string suffix, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            return SendAndDeserializeCustomAsync<T>(HttpMethod.Get, BuildUri(suffix, parameters), null, 0, cancellationToken);
        }

        internal Task<string> Get(string suffix, CancellationToken cancellationToken, int retryCount, params QueryParameter[] parameters)
        {
            return SendAndReadStringAsync(HttpMethod.Get, BuildUri(suffix, parameters), null, retryCount, cancellationToken);
        }

        internal Task<T> Post<T>(string suffix, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            return SendAndDeserializeAsync(HttpMethod.Post, BuildUri(suffix, parameters), null, GetRequiredTypeInfo<T>(), 0, cancellationToken);
        }

        [RequiresUnreferencedCode("Deserializing arbitrary custom types may require types that cannot be statically analyzed.")]
        [RequiresDynamicCode("Deserializing arbitrary custom types may require dynamic code generation.")]
        internal Task<T> PostCustom<T>(string suffix, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            return SendAndDeserializeCustomAsync<T>(HttpMethod.Post, BuildUri(suffix, parameters), null, 0, cancellationToken);
        }

        internal Task<T> PostWithAttachmentFileUpload<T>(string suffix, AttachmentFileUpload attachmentFile, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            return SendAttachmentAndDeserializeAsync(suffix, attachmentFile, GetRequiredTypeInfo<T>(), 0, cancellationToken, parameters);
        }

        internal async Task<string> PostWithAttachmentFileUpload(string suffix, AttachmentFileUpload attachmentFile, CancellationToken cancellationToken, int retryCount, params QueryParameter[] parameters)
        {
            Uri uri = BuildUri(suffix, parameters);
            using (MultipartFormDataContent multipartFormContent = new MultipartFormDataContent())
            {
                multipartFormContent.Add(new StreamContent(attachmentFile.Stream), name: "file", fileName: attachmentFile.Filename);
                using (HttpRequestMessage request = CreateRequest(HttpMethod.Post, uri))
                {
                    request.Content = multipartFormContent;
                    await AddCredentialsToHeaderIfNeededAsync(request, cancellationToken).ConfigureAwait(false);
                    using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                    {
                        string responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                        if (response.StatusCode != HttpStatusCode.OK)
                        {
                            return await PreformRetryIfNeededOrThrow(uri, response.StatusCode, response.Headers.RetryAfter, responseContent, retry => PostWithAttachmentFileUpload(suffix, attachmentFile, cancellationToken, retry, parameters), retryCount, cancellationToken).ConfigureAwait(false);
                        }

                        return responseContent; //Content is assumed JSON
                    }
                }
            }
        }

        private async Task<T> SendAttachmentAndDeserializeAsync<T>(string suffix, AttachmentFileUpload attachmentFile, JsonTypeInfo<T> typeInfo, int retryCount, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            Uri uri = BuildUri(suffix, parameters);
            using (MultipartFormDataContent multipartFormContent = new MultipartFormDataContent())
            {
                multipartFormContent.Add(new StreamContent(attachmentFile.Stream), name: "file", fileName: attachmentFile.Filename);
                using (HttpRequestMessage request = CreateRequest(HttpMethod.Post, uri))
                {
                    request.Content = multipartFormContent;
                    await AddCredentialsToHeaderIfNeededAsync(request, cancellationToken).ConfigureAwait(false);
                    using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                    {
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            using (Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false))
                            {
                                return await JsonSerializer.DeserializeAsync(stream, typeInfo, cancellationToken).ConfigureAwait(false);
                            }
                        }

                        string responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                        return await PreformRetryIfNeededOrThrow(uri, response.StatusCode, response.Headers.RetryAfter, responseContent, retry => SendAttachmentAndDeserializeAsync(suffix, attachmentFile, typeInfo, retry, cancellationToken, parameters), retryCount, cancellationToken).ConfigureAwait(false);
                    }
                }
            }
        }

        internal Task<string> Post(string suffix, CancellationToken cancellationToken, int retryCount, params QueryParameter[] parameters)
        {
            return SendAndReadStringAsync(HttpMethod.Post, BuildUri(suffix, parameters), null, retryCount, cancellationToken);
        }

        internal Task<T> Put<T>(string suffix, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            return SendAndDeserializeAsync(HttpMethod.Put, BuildUri(suffix, parameters), null, GetRequiredTypeInfo<T>(), 0, cancellationToken);
        }

        [RequiresUnreferencedCode("Deserializing arbitrary custom types may require types that cannot be statically analyzed.")]
        [RequiresDynamicCode("Deserializing arbitrary custom types may require dynamic code generation.")]
        internal Task<T> PutCustom<T>(string suffix, CancellationToken cancellationToken, params QueryParameter[] parameters)
        {
            return SendAndDeserializeCustomAsync<T>(HttpMethod.Put, BuildUri(suffix, parameters), null, 0, cancellationToken);
        }

        internal Task<string> Put(string suffix, CancellationToken cancellationToken, int retryCount, params QueryParameter[] parameters)
        {
            return SendAndReadStringAsync(HttpMethod.Put, BuildUri(suffix, parameters), null, retryCount, cancellationToken);
        }

        internal Task<T> PutWithJsonPayload<T>(string suffix, CancellationToken cancellationToken, string payload, params QueryParameter[] parameters)
        {
            return SendAndDeserializeAsync(HttpMethod.Put, BuildUri(suffix, parameters), payload, GetRequiredTypeInfo<T>(), 0, cancellationToken);
        }

        internal Task<string> PutWithJsonPayload(string suffix, CancellationToken cancellationToken, string payload, int retryCount, params QueryParameter[] parameters)
        {
            return SendAndReadStringAsync(HttpMethod.Put, BuildUri(suffix, parameters), payload, retryCount, cancellationToken);
        }

        internal Task<T> PostWithJsonPayload<T>(string suffix, CancellationToken cancellationToken, string payload, params QueryParameter[] parameters)
        {
            return SendAndDeserializeAsync(HttpMethod.Post, BuildUri(suffix, parameters), payload, GetRequiredTypeInfo<T>(), 0, cancellationToken);
        }

        internal Task<string> PostWithJsonPayload(string suffix, CancellationToken cancellationToken, string payload, int retryCount, params QueryParameter[] parameters)
        {
            return SendAndReadStringAsync(HttpMethod.Post, BuildUri(suffix, parameters), payload, retryCount, cancellationToken);
        }

        internal Task<string> PostWithJsonPayloadToNonApi(string suffix, CancellationToken cancellationToken, string payload, int retryCount, params QueryParameter[] parameters)
        {
            return SendAndReadStringAsync(HttpMethod.Post, BuildNonApiUri(suffix, parameters), payload, retryCount, cancellationToken);
        }

        private static JsonTypeInfo<T> GetRequiredTypeInfo<T>()
        {
            JsonTypeInfo typeInfo = TrelloJsonSerializerContext.Default.GetTypeInfo(typeof(T));
            if (typeInfo is JsonTypeInfo<T> typedInfo)
            {
                return typedInfo;
            }

            throw new NotSupportedException($"Type '{typeof(T).FullName}' is not registered in {nameof(TrelloJsonSerializerContext)}.");
        }

        private async Task<T> SendAndDeserializeAsync<T>(HttpMethod method, Uri uri, string jsonPayload, JsonTypeInfo<T> typeInfo, int retryCount, CancellationToken cancellationToken)
        {
            using (HttpRequestMessage request = CreateRequest(method, uri))
            {
                if (jsonPayload != null)
                {
                    request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                }

                await AddCredentialsToHeaderIfNeededAsync(request, cancellationToken).ConfigureAwait(false);
                using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                {
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        using (Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false))
                        {
                            return await JsonSerializer.DeserializeAsync(stream, typeInfo, cancellationToken).ConfigureAwait(false);
                        }
                    }

                    string responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    return await PreformRetryIfNeededOrThrow(uri, response.StatusCode, response.Headers.RetryAfter, responseContent, retry => SendAndDeserializeAsync(method, uri, jsonPayload, typeInfo, retry, cancellationToken), retryCount, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        [RequiresUnreferencedCode("Deserializing arbitrary custom types may require types that cannot be statically analyzed.")]
        [RequiresDynamicCode("Deserializing arbitrary custom types may require dynamic code generation.")]
        private async Task<T> SendAndDeserializeCustomAsync<T>(HttpMethod method, Uri uri, string jsonPayload, int retryCount, CancellationToken cancellationToken)
        {
            JsonTypeInfo knownTypeInfo = TrelloJsonSerializerContext.Default.GetTypeInfo(typeof(T));
            if (knownTypeInfo is JsonTypeInfo<T> typedInfo)
            {
                return await SendAndDeserializeAsync(method, uri, jsonPayload, typedInfo, retryCount, cancellationToken).ConfigureAwait(false);
            }

            using (HttpRequestMessage request = CreateRequest(method, uri))
            {
                if (jsonPayload != null)
                {
                    request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                }

                await AddCredentialsToHeaderIfNeededAsync(request, cancellationToken).ConfigureAwait(false);
                using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                {
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        using (Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false))
                        {
                            return await JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
                        }
                    }

                    string responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    return await PreformRetryIfNeededOrThrow(uri, response.StatusCode, response.Headers.RetryAfter, responseContent, retry => SendAndDeserializeCustomAsync<T>(method, uri, jsonPayload, retry, cancellationToken), retryCount, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        private async Task<string> SendAndReadStringAsync(HttpMethod method, Uri uri, string jsonPayload, int retryCount, CancellationToken cancellationToken)
        {
            using (HttpRequestMessage request = CreateRequest(method, uri))
            {
                if (jsonPayload != null)
                {
                    request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                }

                await AddCredentialsToHeaderIfNeededAsync(request, cancellationToken).ConfigureAwait(false);
                using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                {
                    string responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        return await PreformRetryIfNeededOrThrow(uri, response.StatusCode, response.Headers.RetryAfter, responseContent, retry => SendAndReadStringAsync(method, uri, jsonPayload, retry, cancellationToken), retryCount, cancellationToken).ConfigureAwait(false);
                    }

                    return responseContent; //Content is assumed JSON
                }
            }
        }

        private static HttpRequestMessage CreateRequest(HttpMethod method, Uri uri)
        {
            HttpRequestMessage request = new HttpRequestMessage(method, uri);
            request.Headers.Accept.Add(JsonAcceptHeader);
            return request;
        }

        private string FormatExceptionUrlAccordingToClientOptions(string fullUrl)
        {
            switch (_client.Options.ApiCallExceptionOption)
            {
                case ApiCallExceptionOption.IncludeUrlAndCredentials:
                    return fullUrl;
                case ApiCallExceptionOption.IncludeUrlButMaskCredentials:
                    // ReSharper disable StringLiteralTypo
                    return string.IsNullOrEmpty(_queryStringCredentials)
                        ? fullUrl
                        : fullUrl.Replace(_queryStringCredentials, "key=XXXXX&token=XXXXXXXXXX");
                case ApiCallExceptionOption.DoNotIncludeTheUrl:
                    return "XXXXX";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        internal static StringBuilder GetParametersAsString(QueryParameter[] parameters)
        {
            StringBuilder parameterString = new StringBuilder();
            if (parameters == null || parameters.Length == 0)
            {
                return parameterString;
            }

            foreach (QueryParameter parameter in parameters)
            {
                parameterString
                    .Append('&')
                    .Append(parameter.Name)
                    .Append('=')
                    .Append(parameter.GetValueAsApiFormattedString());
            }

            return parameterString;
        }

        internal int GetQueryStringLength(params QueryParameter[] parameters)
        {
            return GetQueryStringCredentialPrefixLength() + GetParametersAsString(parameters).Length;
        }

        private Uri BuildUri(string suffix, params QueryParameter[] parameters)
        {
            return BuildUriWithBase(BaseUrl, suffix, parameters);
        }

        private Uri BuildNonApiUri(string suffix, params QueryParameter[] parameters)
        {
            return BuildUriWithBase(NonApiBaseUrl, suffix, parameters);
        }

        private Uri BuildUriWithBase(string baseUrl, string suffix, QueryParameter[] parameters)
        {
            string queryString = GetQueryStringCredentials();
            bool hasCredentials = queryString.Length > 0;
            bool hasParameters = parameters != null && parameters.Length > 0;

            if (!hasCredentials && !hasParameters)
            {
                return new Uri(baseUrl + suffix);
            }

            StringBuilder sb = new StringBuilder(baseUrl.Length + suffix.Length + queryString.Length + 64);
            sb.Append(baseUrl).Append(suffix);
            sb.Append(suffix.IndexOf('?') >= 0 ? '&' : '?');

            if (hasCredentials)
            {
                sb.Append(queryString);
            }

            if (hasParameters)
            {
                bool first = !hasCredentials;
                foreach (QueryParameter parameter in parameters)
                {
                    if (!first)
                    {
                        sb.Append('&');
                    }

                    first = false;
                    sb.Append(parameter.Name)
                        .Append('=')
                        .Append(parameter.GetValueAsApiFormattedString());
                }
            }

            return new Uri(sb.ToString());
        }

        internal async Task<string> Delete(string suffix, CancellationToken cancellationToken, int retryCount)
        {
            return await SendDeleteAsync(BuildUri(suffix), retryCount, cancellationToken).ConfigureAwait(false);
        }

        internal async Task<string> DeleteToNonApi(string suffix, CancellationToken cancellationToken, int retryCount)
        {
            return await SendDeleteAsync(BuildNonApiUri(suffix), retryCount, cancellationToken).ConfigureAwait(false);
        }

        private async Task<string> SendDeleteAsync(Uri uri, int retryCount, CancellationToken cancellationToken)
        {
            using (HttpRequestMessage request = CreateRequest(HttpMethod.Delete, uri))
            {
                await AddCredentialsToHeaderIfNeededAsync(request, cancellationToken).ConfigureAwait(false);
                using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                {
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        return null;
                    }

                    string responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    return await PreformRetryIfNeededOrThrow(uri, response.StatusCode, response.Headers.RetryAfter, responseContent, retry => SendDeleteAsync(uri, retry, cancellationToken), retryCount, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        private async Task<T> PreformRetryIfNeededOrThrow<T>(Uri uri, HttpStatusCode statusCode, RetryConditionHeaderValue retryAfter, string responseContent, Func<int, Task<T>> toRetry, int retryCount, CancellationToken cancellationToken)
        {
            int statusCodeAsInteger = (int)statusCode;
            bool isTooManyRequestsStatusCode = statusCodeAsInteger == 429;
            if ((responseContent.Contains("API_TOKEN_LIMIT_EXCEEDED") || isTooManyRequestsStatusCode) && retryCount <= _client.Options.MaxRetryCountForTokenLimitExceeded)
            {
                TimeSpan delay = GetRetryDelay(retryAfter);
                await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                retryCount++;
                return await toRetry(retryCount).ConfigureAwait(false);
            }

            string errorMessage = MaskCredential(MaskCredential(responseContent, _apiKey), _token);
            throw new TrelloApiException($"{errorMessage} [{statusCodeAsInteger}: {statusCode}]", FormatExceptionUrlAccordingToClientOptions(uri.AbsoluteUri), statusCode);
        }

        private TimeSpan GetRetryDelay(RetryConditionHeaderValue retryAfter)
        {
            if (retryAfter != null)
            {
                if (retryAfter.Delta.HasValue && retryAfter.Delta.Value > TimeSpan.Zero)
                {
                    return retryAfter.Delta.Value;
                }

                if (retryAfter.Date.HasValue)
                {
                    TimeSpan untilDate = retryAfter.Date.Value - DateTimeOffset.UtcNow;
                    if (untilDate > TimeSpan.Zero)
                    {
                        return untilDate;
                    }
                }
            }

            return TimeSpan.FromSeconds(_client.Options.DelayInSecondsToWaitInTokenLimitExceededRetry);
        }

        private static string MaskCredential(string message, string credential)
        {
            if (string.IsNullOrEmpty(credential))
            {
                return message;
            }

            return message.Replace(Uri.EscapeDataString(credential), "XXXXX").Replace(credential, "XXXXX");
        }

        private int GetQueryStringCredentialPrefixLength()
        {
            if (UsesOAuth2 || _client.Options.SendCredentialsMode == SendCredentialsMode.Header)
            {
                return 0;
            }

            return _queryStringCredentials.Length + 1;
        }

        private string GetQueryStringCredentials()
        {
            if (UsesOAuth2 || _client.Options.SendCredentialsMode == SendCredentialsMode.Header)
            {
                return string.Empty;
            }

            return _queryStringCredentials;
        }

        internal Task AddCredentialsToHeaderIfNeededAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (UsesOAuth2)
            {
                return AddCredentialsToHeaderAsync(request, cancellationToken);
            }

            if (_client.Options.SendCredentialsMode != SendCredentialsMode.Header)
            {
                return Task.CompletedTask;
            }

            request.Headers.Authorization = _oauthHeaderValue;
            return Task.CompletedTask;
        }

        internal async Task AddCredentialsToHeaderAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (UsesOAuth2)
            {
                string accessToken = await _oauth2TokenProvider.GetAccessTokenAsync(cancellationToken).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    throw new InvalidOperationException("The OAuth 2.0 token provider returned an empty access token.");
                }

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                return;
            }

            request.Headers.Authorization = _oauthHeaderValue;
        }
    }
}
