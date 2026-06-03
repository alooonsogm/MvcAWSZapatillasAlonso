using Microsoft.AspNetCore.Mvc;
using MvcAWSZapatillasAlonso.Models;
using MvcAWSZapatillasAlonso.Repositories;

namespace MvcAWSZapatillasAlonso.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryZapatillas repo;

        public ZapatillasController( RepositoryZapatillas repo )
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapas = await this.repo.GetZapatillasAsync();
            return View(zapas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create( int id, string nombre, string descripcion, IFormFile file )
        {
            using ( Stream stream = file.OpenReadStream() )
            {
                await this.repo.UploadFileAsync(file.FileName, stream);
            }

            await this.repo.InsertZapatillasAsync(id, nombre, descripcion, file.FileName);
            return RedirectToAction("Index");
        }
    }
}
