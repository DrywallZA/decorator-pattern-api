
namespace DecoratorPatternAPI.Decorators
{
    class Decorator : IQuoter
    {
        private readonly IQuoter _quoter;

        public Decorator(IQuoter quoter)
        {
            _quoter = quoter ?? throw new ArgumentNullException(nameof(quoter));
        }

        public virtual Task<string> GenerateWisdom()
        {
            return  _quoter.GenerateWisdom();
        }
    }
}