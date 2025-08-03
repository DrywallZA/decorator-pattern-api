using DecoratorPatternAPI;
using DecoratorPatternAPI.Decorators;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddHttpClient<KanyeQuoter>();

        builder.Services.AddScoped<IQuoter>(serviceProvider =>
        {
            var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
            var kanyeQuoter = new KanyeQuoter(httpClientFactory.CreateClient());
            return new KanyeQuoter(httpClientFactory.CreateClient());
            // return new WisdomDecorator(kanyeQuoter);
        });

        // builder.Services.AddScoped<IQuoter>(serviceProvider =>
        // {
        //     var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
        //     var kanyeQuoter = new KanyeQuoter(httpClientFactory.CreateClient());
        //     var wisdomDecorator = new WisdomDecorator(kanyeQuoter);
        //     return new UpperWisdomDecorator(wisdomDecorator);
        // });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        // app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();
    }
}
