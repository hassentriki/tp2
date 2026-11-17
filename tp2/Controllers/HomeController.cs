using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using tp2.data;
using tp2.Models;
// N'oubliez pas d'ajouter l'using pour Entity Framework Core ou vos repositories si nécessaire
// using Microsoft.EntityFrameworkCore; 

namespace tp2.Controllers
{
    public class HomeController : Controller
    {
        // 1. Déclarer le champ privé en lecture seule pour la source de données
        private readonly ApplicationDbContext _context; // Remplacez ApplicationDbContext par votre service/repository si besoin

        // 2. Initialiser la dépendance via le constructeur
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // 3. Récupérer la liste des véhicules (avec les catégories si besoin via .Include())
            // et la passer à la vue
            var voitures = _context.Voitures
                                   // .Include(v => v.Categoryvoiture) // Décommentez si vous utilisez Entity Framework avec liaison
                                   .ToList();

            return View(voitures);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}