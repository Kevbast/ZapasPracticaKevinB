using Microsoft.AspNetCore.Mvc;
using ZapasPracticaKevinB.Models;
using ZapasPracticaKevinB.Repositories;

namespace ZapasPracticaKevinB.ViewComponents
{
    public class MenuZapasViewComponent:ViewComponent
    {
        private RepositoriyZapas repo;

        public MenuZapasViewComponent(RepositoriyZapas repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Zapatilla> zapatillas = await this.repo.GetAllZapatillasAsync();
            return View(zapatillas);
        }

    }
}
