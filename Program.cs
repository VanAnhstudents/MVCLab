using MVCLab.DIServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Thử lần lượt
builder.Services.AddSingleton<ICounterService, CounterService>();
// builder.Services.AddScoped<ICounterService, CounterService>();
// builder.Services.AddTransient<ICounterService, CounterService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "user_management",
    pattern: "quanlynguoidung/{action=Index}/{id?}",
    defaults: new { controller = "User" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" || context.Request.Path.StartsWithSegments("/DITrace"))
    {
        Console.WriteLine($"[Middleware] BEFORE next() | Path={context.Request.Path} | Endpoint={context.GetEndpoint()?.DisplayName ?? "NULL"}");
        await next();
        Console.WriteLine($"[Middleware] AFTER  next() | Path={context.Request.Path} | Endpoint={context.GetEndpoint()?.DisplayName ?? "NULL"}");
    }
    else
    {
        await next();
    }
});

app.Run();
