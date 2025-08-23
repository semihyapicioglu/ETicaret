using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ETicaret.Models;
using ETicaret.Models.Entities;

namespace ETicaret.Controllers;

public class HomeController : Controller
{
    private readonly IServiceProvider _serviceProvider;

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

    
    [Route("/login")]
    public IActionResult Login()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
    }

     [Route("/register")]
    public IActionResult Register()
    {
        var siteService = _serviceProvider.GetRequiredService<IRepository<Site>>();

        var model = new IndexViewModel(){
            Site = siteService.GetAll().OrderBy(x=>x.SiteId).First(),
        };
        return View(model);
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
