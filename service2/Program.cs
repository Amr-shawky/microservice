var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpClient();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.MapGet("/", () => {
    return "hello from service 2";

});

app.MapGet("callservice1/", async (IHttpClientFactory factory) => {
    var client = factory.CreateClient();

    var response = await client.GetStringAsync("http://service1:8080/");

    return $"hello from service 2 | {response}";
});
app.Run();

