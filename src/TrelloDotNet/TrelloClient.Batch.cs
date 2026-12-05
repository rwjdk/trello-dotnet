using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using TrelloDotNet.Control;
using TrelloDotNet.Model;
using TrelloDotNet.Model.Batch;
using TrelloDotNet.Model.Options.GetBoardOptions;
using TrelloDotNet.Model.Options.GetCardOptions;
using TrelloDotNet.Model.Options.GetListOptions;

// ReSharper disable UnusedMember.Global

namespace TrelloDotNet
{
    public partial class TrelloClient
    {
        /// <summary>
        /// Retrieves multiple Trello lists in a single batch request, given a collection of list IDs.
        /// </summary>
        /// <param name="ids">A list of List IDs to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of List objects corresponding to the provided IDs</returns>
        public async Task<List<List>> GetListsAsync(List<string> ids, CancellationToken cancellationToken = default)
        {
            return await ExecuteBatchedRequestAsync<List>(ids.Select(id => $"/{GetUrlBuilder.GetList(id)}").ToList(), cancellationToken);
        }

        /// <summary>
        /// Retrieves multiple Trello lists in a single batch request, with additional options for customizing the returned data.
        /// </summary>
        /// <param name="ids">A list of List IDs to retrieve</param>
        /// <param name="options">Options for customizing which fields and nested data are included for each list</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of List objects corresponding to the provided IDs</returns>
        public async Task<List<List>> GetListsAsync(List<string> ids, GetListOptions options, CancellationToken cancellationToken = default)
        {
            return await ExecuteBatchedRequestAsync<List>(ids.Select(id => $"/{GetUrlBuilder.GetList(id, options)}").ToList(), cancellationToken);
        }

        /// <summary>
        /// Retrieves multiple Trello cards in a single batch request, given a collection of card IDs.
        /// </summary>
        /// <param name="ids">A list of Card IDs to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of Card objects corresponding to the provided IDs</returns>
        public async Task<List<Card>> GetCardsAsync(List<string> ids, CancellationToken cancellationToken = default)
        {
            return await ExecuteBatchedRequestAsync<Card>(ids.Select(id => $"/{GetUrlBuilder.GetCard(id)}").ToList(), cancellationToken);
        }

        /// <summary>
        /// Retrieves multiple Trello cards in a single batch request, with additional options for customizing the returned data.
        /// </summary>
        /// <param name="ids">A list of Card IDs to retrieve</param>
        /// <param name="options">Options for customizing which fields and nested data are included for each card</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of Card objects corresponding to the provided IDs</returns>
        public async Task<List<Card>> GetCardsAsync(List<string> ids, GetCardOptions options, CancellationToken cancellationToken = default)
        {
            if (options == null)
            {
                return await GetCardsAsync(ids, cancellationToken);
            }

            options.AdjustFieldsBasedOnSelectedOptions();
            StringBuilder parametersAsString = ApiRequestController.GetParametersAsString(options.GetParameters(false)).Replace("&", "?", 0, 1);
            List<Card> cards = await ExecuteBatchedRequestAsync<Card>(ids.Select(id => $"/{UrlPaths.Cards}/{id}{parametersAsString}").ToList(), cancellationToken);
            cards = FilterCards(cards, options.FilterConditions);
            return OrderCards(cards, options.OrderBy);
        }

        /// <summary>
        /// Retrieves multiple Trello boards in a single batch request, given a collection of board IDs.
        /// </summary>
        /// <param name="ids">A list of Board IDs to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of Board objects corresponding to the provided IDs</returns>
        public async Task<List<Board>> GetBoardsAsync(List<string> ids, CancellationToken cancellationToken = default)
        {
            return await ExecuteBatchedRequestAsync<Board>(ids.Select(id => $"/{UrlPaths.Boards}/{id}").ToList(), cancellationToken);
        }

        /// <summary>
        /// Retrieves multiple Trello boards in a single batch request, with additional options for customizing the returned data.
        /// </summary>
        /// <param name="ids">A list of Board IDs to retrieve</param>
        /// <param name="options">Options for customizing which fields and nested data are included for each board</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of Board objects corresponding to the provided IDs</returns>
        public async Task<List<Board>> GetBoardsAsync(List<string> ids, GetBoardOptions options, CancellationToken cancellationToken = default)
        {
            if (options == null)
            {
                return await GetBoardsAsync(ids, cancellationToken);
            }

            StringBuilder parametersAsString = ApiRequestController.GetParametersAsString(options.GetParameters()).Replace("&", "?", 0, 1);
            return await ExecuteBatchedRequestAsync<Board>(ids.Select(id => $"/{UrlPaths.Boards}/{id}{parametersAsString}").ToList(), cancellationToken);
        }

        /// <summary>
        /// Retrieves multiple Trello members in a single batch request, given a collection of member IDs.
        /// </summary>
        /// <param name="ids">A list of Member IDs to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of Member objects corresponding to the provided IDs</returns>
        public async Task<List<Member>> GetMembersAsync(List<string> ids, CancellationToken cancellationToken = default)
        {
            return await ExecuteBatchedRequestAsync<Member>(ids.Select(id => $"/{UrlPaths.Members}/{id}").ToList(), cancellationToken);
        }
        
        /// <summary>
        /// Retrieves multiple Trello organizations in a single batch request, given a collection of organization IDs.
        /// </summary>
        /// <param name="ids">A list of Organization IDs to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of Organization objects corresponding to the provided IDs</returns>
        public async Task<List<Organization>> GetOrganizationsAsync(List<string> ids, CancellationToken cancellationToken = default)
        {
            return await ExecuteBatchedRequestAsync<Organization>(ids.Select(id => $"/{UrlPaths.Organizations}/{id}").ToList(), cancellationToken);
        }

        /// <summary>
        /// Executes a batch request for a set of Trello API URLs and returns the results as a list of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of object to return for each result (e.g., Card, Board)</typeparam>
        /// <param name="urls">A list of REST API URL suffixes (e.g., /boards/{boardId}/lists) to request in the batch</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A list of objects of type T, one for each requested URL</returns>
        /// <exception cref="TrelloApiException">Thrown if any of the batch requests fail</exception>
        private async Task<List<T>> ExecuteBatchedRequestAsync<T>(List<string> urls, CancellationToken cancellationToken = default)
        {
            JsonTypeInfo<T> typeInfo = (JsonTypeInfo<T>)TrelloJsonSerializerContext.Default.GetTypeInfo(typeof(T));
            BatchResultSummary batchResult = await GetBatchedRequestDataAsync(urls, cancellationToken);
            if (batchResult.ErrorCount == 0)
            {
                return batchResult.Results.Select(x => x.StatusCode == 200 ? x.GetData(typeInfo) : default).ToList();
            }

            //Error scenario
            List<string> errors = new List<string>();
            foreach (BatchResultForUrl result in batchResult.Results)
            {
                if (result.StatusCode != 200)
                {
                    errors.Add($"'{result.Url}' resulted in error: {result.StatusCode}{result.Name} ({result.Message})");
                }
            }

            if (batchResult.ErrorCount > 0)
            {
                IEnumerable<int> statusCodes = batchResult.Results.Select(x => x.StatusCode).Distinct().ToArray();
                if (statusCodes.Count() == 1)
                {
                    throw new TrelloApiException($"{batchResult.ErrorCount} of {batchResult.Results.Count} batched results failed: {string.Join(" | ", errors)}", string.Empty, (HttpStatusCode)statusCodes.First());

                }
                throw new TrelloApiException($"{batchResult.ErrorCount} of {batchResult.Results.Count} batched results failed: {string.Join(" | ", errors)}", string.Empty, HttpStatusCode.Ambiguous);
            }

            return batchResult.Results.Select(x => x.StatusCode == 200 ? x.GetData(typeInfo) : default).ToList();
        }

        /// <summary>
        /// Executes a generic batch GET request for a set of Trello API URLs and returns a summary of the results.
        /// </summary>
        /// <param name="urls">A list of REST API URL suffixes (e.g., /boards/{boardId}/lists) to request in the batch</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>A BatchResultSummary containing the results and any errors</returns>
        private async Task<BatchResultSummary> GetBatchedRequestDataAsync(List<string> urls, CancellationToken cancellationToken = default)
        {
            if (urls == null)
            {
                throw new ArgumentNullException(nameof(urls));
            }

            if (urls.Count == 0)
            {
                return new BatchResultSummary(new List<BatchResultForUrl>());
            }

            List<BatchResultForUrl> batchResultForUrls = new List<BatchResultForUrl>(urls.Count);
            int chunkCount = (urls.Count + 9) / 10;
            if (chunkCount == 1)
            {
                batchResultForUrls.AddRange(await FetchBatchChunkAsync(urls, 0, urls.Count, cancellationToken).ConfigureAwait(false));
                return new BatchResultSummary(batchResultForUrls);
            }

            const int maxConcurrency = 4;
            Task<List<BatchResultForUrl>>[] chunkTasks = new Task<List<BatchResultForUrl>>[chunkCount];
            using (SemaphoreSlim gate = new SemaphoreSlim(maxConcurrency, maxConcurrency))
            {
                for (int chunkIndex = 0; chunkIndex < chunkCount; chunkIndex++)
                {
                    int offset = chunkIndex * 10;
                    int count = Math.Min(10, urls.Count - offset);
                    chunkTasks[chunkIndex] = FetchBatchChunkWithGateAsync(gate, urls, offset, count, cancellationToken);
                }

                List<BatchResultForUrl>[] chunkResults = await Task.WhenAll(chunkTasks).ConfigureAwait(false);
                foreach (List<BatchResultForUrl> results in chunkResults)
                {
                    batchResultForUrls.AddRange(results);
                }
            }

            return new BatchResultSummary(batchResultForUrls);
        }

        private async Task<List<BatchResultForUrl>> FetchBatchChunkWithGateAsync(SemaphoreSlim gate, List<string> urls, int offset, int count, CancellationToken cancellationToken)
        {
            await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                return await FetchBatchChunkAsync(urls, offset, count, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task<List<BatchResultForUrl>> FetchBatchChunkAsync(List<string> urls, int offset, int count, CancellationToken cancellationToken)
        {
            StringBuilder preparedUrls = new StringBuilder(count * 32);
            for (int i = 0; i < count; i++)
            {
                if (i > 0)
                {
                    preparedUrls.Append(',');
                }

                string url = urls[offset + i];
                if (!url.StartsWith("/", StringComparison.Ordinal))
                {
                    preparedUrls.Append('/');
                }

                preparedUrls.Append(url);
            }

            string json = await _apiRequestController.Get("batch", cancellationToken, 0, new QueryParameter(Constants.TrelloIds.QueryParameterNames.Urls, preparedUrls.ToString())).ConfigureAwait(false);
            try
            {
                List<BatchResultForUrl> results = JsonSerializer.Deserialize(json, TrelloJsonSerializerContext.Default.ListBatchResultForUrl);
                for (int i = 0; i < results.Count; i++)
                {
                    results[i].Url = urls[offset + i];
                }

                return results;
            }
            catch
            {
                throw new TrelloApiException("Error deserializing Batched Request: " + json);
            }
        }

        /// <summary>
        /// Executes a set of batch GET requests, each with a URL and an associated action to process the result data.
        /// </summary>
        /// <param name="requests">A list of BatchRequest objects, each containing a URL and an action to handle the result</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        public async Task ExecuteBatchedRequestAsync(List<BatchRequest> requests, CancellationToken cancellationToken = default)
        {
            if (requests == null)
            {
                throw new ArgumentNullException(nameof(requests));
            }

            List<BatchResultForUrl> batchResultForUrls = new List<BatchResultForUrl>();
            while (batchResultForUrls.Count < requests.Count)
            {
                List<BatchRequest> urlsToProcessThisBatch = requests.Skip(batchResultForUrls.Count).Take(10).ToList();
                List<string> preparedUrls = urlsToProcessThisBatch.Select(x => x.Url.StartsWith("/") ? x.Url : $"/{x.Url}").ToList();
                string json = await _apiRequestController.Get("batch", cancellationToken, 0, new QueryParameter(Constants.TrelloIds.QueryParameterNames.Urls, string.Join(",", preparedUrls)));
                try
                {
                    List<BatchResultForUrl> results = JsonSerializer.Deserialize(json, TrelloJsonSerializerContext.Default.ListBatchResultForUrl);

                    //Attach URL to each result
                    for (int i = 0; i < results.Count; i++)
                    {
                        results[i].Url = requests[i + batchResultForUrls.Count].Url;
                    }

                    BatchResultSummary batchResult = new BatchResultSummary(results);
                    if (batchResult.ErrorCount > 0)
                    {
                        throw new Exception($"Error getting Trello data: {string.Join(" | ", batchResult.Errors)}");
                    }

                    for (int i = 0; i < results.Count; i++)
                    {
                        requests[i + batchResultForUrls.Count].Action.Invoke(results[i]);
                    }

                    batchResultForUrls.AddRange(results);
                }
                catch
                {
                    throw new TrelloApiException("Error deserializing Batched Request: " + json);
                }
            }
        }
    }
}



