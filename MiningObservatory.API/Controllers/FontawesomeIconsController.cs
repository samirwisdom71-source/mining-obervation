using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace MiningObservatory.API.Controllers
{
    public class FontawesomeIconsController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const int MaxLimit = 500;
        private const string Version = "6.5.2";
        private const string GraphqlUrl = "https://api.fontawesome.com/v1/graphql";

        public FontawesomeIconsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("icons")]
        public async Task<IActionResult> List([FromQuery] string query, [FromQuery] int? limit = 15, [FromQuery] string version = "6.5.2")
        {
            if (string.IsNullOrEmpty(query))
            {
                return BadRequest(new { error = "Query cannot be empty" });
            }

            if (limit.HasValue && limit > 100)
            {
                limit = MaxLimit;
            }

            var variables = new
            {
                version = version ?? Version,
                query,
                first = limit ?? 15
            };

            var searchQuery = @"
          query search($query: String!, $version: String!, $first: Int) {
              search(query: $query, version: $version, first: $first) {
                  id,
                  label,
                  familyStylesByLicense {
                      free { family, style, prefix }
                  }
              }
          }";

            var client = _httpClientFactory.CreateClient();

            var requestPayload = new
            {
                query = searchQuery,
                variables
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(requestPayload), Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync(GraphqlUrl, requestContent);

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new { error = "Error fetching data from FontAwesome API" });
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<FontAwesomeResponse>(responseContent);

                if (result?.Data?.Search == null)
                {
                    return Ok(new { iconCount = 0, icons = new object[0] });
                }

                var icons = result.Data.Search
                    .Where(icon => icon.FamilyStylesByLicense.Free.Any())
                    .Select(icon => new
                    {
                        id = icon.Id,
                        label = icon.Label,
                        family = icon.FamilyStylesByLicense.Free.FirstOrDefault()?.Family,
                        prefix = icon.FamilyStylesByLicense.Free.FirstOrDefault()?.Prefix,
                        style = icon.FamilyStylesByLicense.Free.FirstOrDefault()?.Style
                    }).ToList();

                return Ok(new
                {
                    iconCount = icons.Count,
                    icons
                });
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                return StatusCode(500, new { error = "An error occurred while processing your request", details = ex.Message });
            }
        }


        public class FreeFamily
        {
            public string Family { get; set; }
            public string Prefix { get; set; }
            public string Style { get; set; }
        }

        public class FamilyStylesByLicense
        {
            public List<FreeFamily> Free { get; set; }
        }

        public class Icon
        {
            public string Id { get; set; }
            public string Label { get; set; }
            public FamilyStylesByLicense FamilyStylesByLicense { get; set; }
        }

        public class SearchData
        {
            public List<Icon> Search { get; set; }
        }

        public class FontAwesomeResponse
        {
            public SearchData Data { get; set; }
        }
    }
}
