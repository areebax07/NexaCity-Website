using NexaCity.API.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Services to container framework
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Register our ADO.NET context class as a singleton resource tool
builder.Services.AddSingleton<SqlDbContext>();

// 2. Enable simple cross-origin policies so Blazor web app can call this API safely
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// Use the CORS configuration rule set
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();