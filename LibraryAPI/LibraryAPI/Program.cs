using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDbContext<LibraryAPI.Data.LibraryContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LibraryDatabase")));

var app = builder.Build();

// Ensure clean database for tests
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<LibraryAPI.Data.LibraryContext>();
    context.Database.EnsureDeleted();
    context.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
