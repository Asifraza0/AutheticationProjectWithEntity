using AutheticationProjectWithEntity.Data;
using AutheticationProjectWithEntity.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//var cn = builder.Configuration.GetConnectionString("Con")
//         ?? throw new InvalidOperationException("Connection string 'Con' not found.");
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Con")));



//builder.Services.AddScoped<IRegister, Register>();
builder.Services.AddControllersWithViews();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

/* 404 handling – MUST be placed before Routing */
app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.UseRouting();
app.UseAuthorization();

/* MVC style */
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");


app.Run();
