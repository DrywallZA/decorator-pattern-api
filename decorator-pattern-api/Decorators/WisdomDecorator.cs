
namespace DecoratorPatternAPI.Decorators
{
    class WisdomDecorator : Decorator
    {
        public WisdomDecorator(IQuoter quoter) : base(quoter)
        { }

        public override async Task<string> GenerateWisdom()
        {
            var wisdom = await base.GenerateWisdom();
            var enhancedKanyeWisdom = $"{wisdom} - One mile is still more then its needs to be";

            return enhancedKanyeWisdom;
        }

    }
}