using Microsoft.EntityFrameworkCore;
using LibraryMgmtSystem.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
var app = builder.Build();

app.MapStaticAssets();
app.MapGet("/", () => "Hello World!");

app.MapRazorPages();
app.MapBlazorHub();
app.Run();
