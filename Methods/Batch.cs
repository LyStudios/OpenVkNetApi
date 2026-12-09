using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenVkNetApi.Models.Batch;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Methods
{
    /// <summary>Provides access to the batch.call route.</summary>
    public class Batch
    {
        private readonly OpenVkApi _api;

        /// <summary>Initializes the batch API for an OpenVK client.</summary>
        public Batch(OpenVkApi api)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
        }

        /// <summary>Submits multiple API calls and returns their individual results in request order.</summary>
        public async Task<List<BatchResponse>> CallAsync(IEnumerable<BatchRequest> requests, CancellationToken ct = default)
        {
            if (requests == null)
                throw new ArgumentNullException(nameof(requests));

            var parameters = new Dictionary<string, string>
            {
                { "requests", ResponseJson.Serialize(requests) }
            };
            var result = await _api.CallApiPostAsync<BatchResult>("batch.call", parameters, ct)
                .ConfigureAwait(false);
            return result?.Responses ?? new List<BatchResponse>();
        }
    }
}
