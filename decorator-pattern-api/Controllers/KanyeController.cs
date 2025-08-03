using DecoratorPatternAPI.Decorators;
using Microsoft.AspNetCore.Mvc;

namespace DecoratorPatternAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KanyeController : ControllerBase
    {

        private readonly IQuoter _quoter;

        public KanyeController(IQuoter quoter)
        {
            _quoter = quoter ?? throw new ArgumentNullException(nameof(quoter));
        }

        [Route("quotes")]
        [HttpGet(Name = "GetKanyeQuote")]
        public async Task<string> GetKanyeQuotes()
        {
            var wisdomDecorator = new WisdomDecorator(_quoter);

            return await wisdomDecorator.GenerateWisdom();
        }

        [Route("upper")]
        [HttpGet(Name = "GetUpperKanyeQuote")]
        public async Task<string> GetUpperKanyeQuotes()
        {
            var upperCaseQuoter = new UpperWisdomDecorator(_quoter);

            return await upperCaseQuoter.GenerateWisdom();
        }

        [Route("combined")]
        [HttpGet(Name = "GetUpperAndWisdomKanyeQuote")]
        public async Task<string> GetUpperAndWisdomKanyeQuotes()
        {
            var combinedDecorators = new UpperWisdomDecorator(new WisdomDecorator(_quoter));

            return await combinedDecorators.GenerateWisdom();
        }
    }
}