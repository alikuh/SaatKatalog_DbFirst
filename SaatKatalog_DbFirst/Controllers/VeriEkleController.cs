using Microsoft.AspNetCore.Mvc;
using SaatKatalog_DbFirst.Models;

namespace SaatKatalog_DbFirst.Controllers
{
    public class VeriEkleController : Controller
    {
        private readonly SaatKatalogDbContext _context;
        public VeriEkleController(SaatKatalogDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var yeniMarka = new Markalar
            {
                MarkaAdi = "Spinnaker",
                KokenUlke = "İngiltere"
            };

            _context.Markalars.Add(yeniMarka); 
            _context.SaveChanges(); 

            return Content("Saat kataloğuna yeni marka eklendi");
        }
    }
}