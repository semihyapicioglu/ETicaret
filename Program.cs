using ETicaret;
using ETicaret.Models.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connetionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddDbContext<EticaretContext>(
    options=>options.UseMySql(connetionString, ServerVersion.AutoDetect(connetionString))
);

const int maxRequestLimit = 26214400;
builder.Services.Configure<IISServerOptions>(options=> { options.MaxRequestBodySize = maxRequestLimit;
});
builder.Services.Configure<KestrelServerOptions>(options=> { options.Limits.MaxRequestBodySize = maxRequestLimit;
});
builder.Services.Configure<FormOptions>(options=> { 
    options.ValueLengthLimit = maxRequestLimit;
    options.MultipartBodyLengthLimit = maxRequestLimit;
    options.MultipartHeadersLengthLimit = maxRequestLimit;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => { options.LoginPath = "/admin/login/"; }  );
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddRouting(options=>
    {options.ConstraintMap.Add("custom1", typeof(MyCustomConstraint));
});

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "custom1",
    pattern: "{controller=Home}/{action=Index}/{id1?}/{id2?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "custom2",
    pattern: "{controller=Home}/{action=Index}/{id1?}/{id2?}/{id3?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "custom3",
    pattern: "{controller=Home}/{action=Index}/{id1?}/{id2?}/{id3?}/{id4?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "custom4",
    pattern: "{controller=Home}/{action=Index}/{id1?}/{id2?}/{id3?}/{id4?}/{id5?}")
    .WithStaticAssets();


app.UseSession();
app.UseCookiePolicy();

app.Run();
