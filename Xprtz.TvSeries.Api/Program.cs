using Microsoft.EntityFrameworkCore;
using Xprtz.TvSeries.Application.Interfaces;
using Xprtz.TvSeries.Infrastructure.Clients;
using Xprtz.TvSeries.Infrastructure.Persistence;
using Xprtz.TvSeries.Infrastructure.Persistence.Repositories;
using Xprtz.TvSeries.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository
builder.Services.AddScoped<IShowRepository, ShowRepository>();

// HttpClient voor TvMazeService
builder.Services.AddHttpClient<ITvMazeService, TvMazeService>();

// Data Seeder (handmatig te starten via API)
builder.Services.AddSingleton<TvMazeDataSeeder>();

var app = builder.Build();

// Auto-run migraties bij opstarten
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

// Http request pipeline
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
