
namespace DecoratorPatternAPI.Decorators
{
    class UpperWisdomDecorator : Decorator
    {
        public UpperWisdomDecorator(IQuoter quoter) : base(quoter)
        { }

        public override async Task<string> GenerateWisdom()
        {
            var wisdom = await base.GenerateWisdom();

            return wisdom.ToUpper();
        }

    }
}