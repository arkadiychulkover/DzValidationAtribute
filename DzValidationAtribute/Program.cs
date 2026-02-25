using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DzValidationAtribute.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DzValidationAtributeContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DzValidationAtributeContext") ?? throw new InvalidOperationException("Connection string 'DzValidationAtributeContext' not found.")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
