using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ETicaret.Models;
using ETicaret.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace ETicaret.Controllers;

public class AdminController : Controller
{
    private readonly ILogger<AdminController> _logger;
    private readonly IServiceProvider _serviceProvider;

    public AdminController(ILogger<AdminController> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    EticaretContext db = new EticaretContext();

    public IActionResult Login()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(Site postedData)
    {
                var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        if (postedData.Email != null || postedData.Password != null)
        {
            var site = siteService.GetAll().First();
            var adminEmail = site.Email;
            var adminPassword = site.Password;
            if (postedData.Email == adminEmail && postedData.Password == adminPassword)
            {
                Logger.Instance.Info("Email:" + postedData.Email + " - kullanıcı login oldu.");
                var claims = new List<Claim>{
                    new Claim(ClaimTypes.Name, postedData.Email),
                };
                var adminID = new ClaimsIdentity(claims, "admin");
                ClaimsPrincipal principal = new ClaimsPrincipal(adminID);
                await HttpContext.SignInAsync(principal);
                Redirect("admin/index");
            }
            else
            {
                Logger.Instance.Warning("Email / Şifre Boş Geçilemez");
                TempData["Danger"] = "Email / Şifre Boş Geçilemez";
                Redirect("/admin/login");
            }
        }
        else
        {
            Logger.Instance.Warning("Email / Şifre Boş Geçilemez");
            TempData["Danger"] = "Email / Şifre Boş Geçilemez";
            Redirect("/admin/login");
        }
        return View();
    }

    [Authorize]
    public IActionResult Index()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
            Slides = db.Slides.OrderBy(x=>x.RowNumber).Where(x=>x.IsConfirm == 1).ToList(),
            Bands = db.Bands.OrderBy(x=>x.RowNumber).Where(x=>x.IsConfirm == 1).ToList(),
        };
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
