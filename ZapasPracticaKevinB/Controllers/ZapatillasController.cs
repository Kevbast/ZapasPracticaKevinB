using Microsoft.AspNetCore.Mvc;
using ZapasPracticaKevinB.Models;
using ZapasPracticaKevinB.Repositories;

namespace ZapasPracticaKevinB.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoriyZapas repo;

        public ZapatillasController(RepositoriyZapas repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> DetailsZapatilla(int idproducto , int? posicion)
        {
            int numRegistros = await this.repo.ImagenesZapatillaCountAsync(idproducto);

            if (posicion == null)
            {
                posicion = 1;
            }
            int siguiente = posicion.Value + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ULTIMO"] = numRegistros;
            ViewData["ANTERIOR"] = anterior;
            Zapatilla zapa = await this.repo.FindZapatilla(idproducto);
            ModelZapatillaImagen model = await this.repo.GetEmpleadosPlantillaHospitalAsync(idproducto, posicion.Value);
            ViewData["IMAGENZAPATILLA"] = model;
            return View(zapa);

        }

        public async Task<IActionResult> _DetailsZapatillaPartial(int idproducto, int? posicion)
        {
            var isAjaxRequest = string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.Ordinal);
            if (!isAjaxRequest)
            {
                return RedirectToAction(nameof(DetailsZapatilla), new { idproducto, posicion });
            }

            int numRegistros = await this.repo.ImagenesZapatillaCountAsync(idproducto);

            if (posicion == null)
            {
                posicion = 1;
            }
            int siguiente = posicion.Value + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ULTIMO"] = numRegistros;
            ViewData["ANTERIOR"] = anterior;
            Zapatilla zapa = await this.repo.FindZapatilla(idproducto);
            ModelZapatillaImagen model = await this.repo.GetEmpleadosPlantillaHospitalAsync(idproducto, posicion.Value);
            ViewData["IMAGENZAPATILLA"] = model;
            return PartialView("_DetailsZapatillaPartial", zapa);
        }


    }
}
