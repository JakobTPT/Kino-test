using TechnoCinema.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

public class SeansiajadController : Controller
{
    // List must be static so new items stay saved
    private static List<Showtime> seansid = new List<Showtime>
    {
        new Showtime { Id = 1, KinoNimi = "Apollo Kino", Saal = "1", ReleaseDate = System.DateTime.Today.AddDays(1), Formaat = "3D", Keel = "Eesti", Subtiitrid = "Inglise", VabuKohti = 50, Film = "Frieren" },
        new Showtime { Id = 2, KinoNimi = "Cinamon", Saal = "2", ReleaseDate = System.DateTime.Today.AddDays(2), Formaat = "2D", Keel = "Inglise", Subtiitrid = "Eesti", VabuKohti = 35, Film = "Uma Musume Beginning of a New Era" }
    };

    public IActionResult Index()
    {
        return View(seansid);
    }

    // GET: Show form
    public IActionResult Create()
    {
        return View();
    }

    // POST: Save form data
    [HttpPost]
    public IActionResult Create(Showtime uusSeans)
    {
        // Give new ID automatically
        uusSeans.Id = seansid.Max(s => s.Id) + 1;

        // Add to list
        seansid.Add(uusSeans);

        // Return to list page
        return RedirectToAction("Index");
    }

    // Button for Buy
    public IActionResult OstaPiletid(int id)
    {
        var seans = seansid.FirstOrDefault(s => s.Id == id);
        if (seans == null) return NotFound();

        return View(seans);
    }
}
