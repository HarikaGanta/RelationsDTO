
// using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//  Connect EF Core to SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// //  Controllers + Avoid circular JSON issues
builder.Services.AddControllers();
//     .AddJsonOptions(o =>
//         o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

//  Register AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

//  Swagger for API testingF
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// //  Ensure DB is created & migrated at runtime
// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     db.Database.Migrate();
// }

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

