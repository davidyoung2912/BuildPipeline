using MathMicroservice.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var mathServiceUrl = builder.Configuration.GetValue<string>("MathServiceUrl") ?? "http://localhost:5006";
builder.Services.AddHttpClient<IMathClient, MathClient>(client =>
{
    client.BaseAddress = new Uri(mathServiceUrl);
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
