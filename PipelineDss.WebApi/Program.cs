using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PipelineDss.WebApi.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PipelineDss.WebApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

string connectionString = builder.Configuration
    .GetConnectionString("PipelineDatabase")
    ?? throw new InvalidOperationException("Не задана строка подключения PipelineDatabase.");

var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);

if (!Path.IsPathRooted(sqliteConnection.DataSource))
{
    sqliteConnection.DataSource = Path.Combine(
        builder.Environment.ContentRootPath,
        sqliteConnection.DataSource);
}

builder.Services.AddDbContext<PipelineDbContext>(options =>
    options.UseSqlite(sqliteConnection.ToString()));

var tokens = new TokenService();
builder.Services.AddSingleton(tokens);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = "PipelineDss",
        ValidateAudience = true, ValidAudience = "PipelineDss.Client",
        ValidateLifetime = true, ValidateIssuerSigningKey = true,
        IssuerSigningKey = tokens.Key, ClockSkew = TimeSpan.FromSeconds(10)
    };
});
builder.Services.AddAuthorization();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PipelineDbContext>();
    db.Database.Migrate(); // Автоприменение миграций только в локальном Development.
    DemoData.AddToEmptyDatabase(db);
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
