var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<Clinic.Db>();
var app = builder.Build();
app.MapControllers();
app.Run();
