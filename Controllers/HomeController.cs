using Microsoft.AspNetCore.Mvc;
using New_folder__2_.Models;

namespace New_folder__2_.Controllers;

// The Controller — handles HTTP requests and decides what to return.
// In MVC, the controller is the only place business logic lives.
public class HomeController : Controller
{
    // GET /  — just show the empty calculator
    [HttpGet]
    public IActionResult Index()
    {
        return View(new TipModel());
    }

    // POST /  — receive the form, calculate, pass results back to the View
    [HttpPost]
    public IActionResult Index(TipModel model)
    {
        if (model.BillAmount < 0) model.BillAmount = 0;
        if (model.TipPercent < 0) model.TipPercent = 0;
        if (model.People     < 1) model.People     = 1;

        model.TipAmount   = model.BillAmount * (model.TipPercent / 100m);
        model.TotalAmount = model.BillAmount + model.TipAmount;
        model.PerPerson   = model.TotalAmount / model.People;
        model.Calculated  = true;

        // Pass the populated model to the View
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
