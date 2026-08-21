var builder = WebApplication.CreateBuilder(args);

//Register application services
builder.Services.AddControllersWithViews();

//Add session services
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//Add authentication services
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";   // Redirect to login page
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect if unauthorized
    });

var app = builder.Build();

//Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//Authentication & Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

//Session middleware
app.UseSession();

//Configure routing with default route for controllers and actions
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
