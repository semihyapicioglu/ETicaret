using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ETicaret.Models;
using ETicaret.Models.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ETicaret.Controllers;

public class HomeController : Controller
{
    private readonly IServiceProvider _serviceProvider;
    private readonly PasswordHasher<Customer> _passwordHasher = new();

    public HomeController(ILogger<HomeController> logger, IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IActionResult Index()
    {
        var bandService = _serviceProvider.GetRequiredService<IRepository<Band>>();
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();
        var slideService = _serviceProvider.GetRequiredService<IRepository<Slide>>();

        var site = siteService.GetAll().OrderBy(x=>x.SiteId).First();;
        var bands = bandService.GetAll().OrderBy(x => x.RowNumber).Where(x => x.IsConfirm == 1).ToList();
        var slides = slideService.GetAll().OrderBy(x => x.RowNumber).Where(x => x.IsConfirm == 1).ToList();

        var model = new IndexViewModel(){
            Site = site,
            Slides = slides,
            Bands = bands
        };
        return View(model);
    }

    [Route("/about")]
    public IActionResult About()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [Route("/shop")]
    public IActionResult Shop()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [Route("/blog")]
    public IActionResult Blog()
    {  
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [Route("/contact")]
    public IActionResult Contact()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    
    [HttpGet("/login")]
    public IActionResult Login()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();
        ViewBag.LoginSuccess = TempData["RegistrationSuccess"];

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [HttpPost("/login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe = false)
    {
        var customerService = _serviceProvider.GetRequiredService<IRepository<Customer>>();
        var customer = customerService.GetAll().FirstOrDefault(x =>
            string.Equals(x.Email, email, StringComparison.OrdinalIgnoreCase) &&
            x.Password != null);

        var passwordIsValid = false;
        if (customer?.Password is string storedPassword)
        {
            if (IsPasswordHash(storedPassword))
            {
                passwordIsValid = _passwordHasher.VerifyHashedPassword(customer, storedPassword, password)
                    != PasswordVerificationResult.Failed;
            }
            else if (storedPassword == password)
            {
                customer.Password = _passwordHasher.HashPassword(customer, password);
                customerService.Update(customer);
                passwordIsValid = true;
            }
        }

        if (customer is null || !passwordIsValid)
        {
            var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();
            var model = new IndexViewModel
            {
                Site = siteService.GetAll().OrderBy(x => x.SiteId).First(),
            };
            ViewBag.LoginError = "E-posta veya şifre hatalı.";
            ViewBag.Email = email;
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, customer.Id.ToString()),
            new(ClaimTypes.Name, customer.Name ?? customer.Email ?? email),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = rememberMe });

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/register")]
    public IActionResult Register()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new RegisterViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [HttpPost("/register")]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();
        model.Site = siteService.GetAll().OrderBy(x => x.SiteId).First();

        var customerService = _serviceProvider.GetRequiredService<IRepository<Customer>>();
        if (ModelState.IsValid && customerService.GetAll().Any(x =>
                string.Equals(x.Email, model.Email, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var customer = new Customer
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
        };
        customer.Password = _passwordHasher.HashPassword(customer, model.Password);
        customerService.Add(customer);

        TempData["RegistrationSuccess"] = "Kaydınız oluşturuldu. E-posta ve şifrenizle giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    private static bool IsPasswordHash(string value)
    {
        Span<byte> decoded = stackalloc byte[128];
        return Convert.TryFromBase64String(value, decoded, out var bytesWritten)
            && bytesWritten > 0
            && decoded[0] is 0 or 1;
    }

    [Route("/faq")]
    public IActionResult FAQ()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [Route("/checkout")]
    public IActionResult Checkout()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
