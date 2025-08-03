using System.Text.Json;
using DecoratorPatternAPI.Decorators;

namespace DecoratorPatternAPI
{
    public class KanyeQuoter : IQuoter
    {
        private readonly HttpClient _httpClient;

        public KanyeQuoter(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }
        public async Task<string> GenerateWisdom()
        {
            try
            {
                var response = await _httpClient.GetStringAsync("https://api.kanye.rest/");
                var parsedJsonDoc = JsonDocument.Parse(response);
                var completeQuote = parsedJsonDoc.RootElement.GetProperty("quote").GetString() ?? "No quote available";
                
                return completeQuote;
            }
            catch (System.Exception ex)
            {
                throw new HttpRequestException(ex.Message);
            }
        }
    }
}