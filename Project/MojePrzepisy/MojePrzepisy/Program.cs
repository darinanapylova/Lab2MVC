using MojePrzepisy.Data;
using Microsoft.EntityFrameworkCore;


AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2Support", false);

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=przepisy.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}



app.UseStaticFiles(); 
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


try
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<ApplicationDbContext>();
        
       
        context.Database.EnsureCreated();
        Console.WriteLine("База даних готова до роботи.");
    }
}
catch (Exception ex)
{
    
    Console.WriteLine("ПОМИЛКА БАЗИ ДАНИХ: " + ex.Message);
}

app.Run();