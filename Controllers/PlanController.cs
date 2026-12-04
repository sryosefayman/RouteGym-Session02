using Microsoft.AspNetCore.Mvc;
using RouteGym.Data;

namespace RouteGym.Controllers;

public class PlanController : Controller
{
    private readonly GymDbContext _context;

    public PlanController(GymDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var plans = _context.Plans.ToList();
        return View(plans);
    }
}
