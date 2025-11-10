using Microsoft.AspNetCore.Mvc;
using SistemaDeVeiculosMVC.Models;

namespace SistemaDeVeiculosMVC.Controllers
{
    public class VeiculosController : Controller
    {
        // Lista estática para armazenar veículos em memória
        private static List<Veiculo> veiculos = new List<Veiculo>();

        // GET: /Veiculos
        public IActionResult Index()
        {
            return View(veiculos);
        }

        // GET: /Veiculos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Veiculos/Create
        [HttpPost]
        public IActionResult Create(string tipo, string modelo, int ano)
        {
            Veiculo novo;

            if (tipo == "Carro")
                novo = new Carro { Modelo = modelo, Ano = ano };
            else
                novo = new Moto { Modelo = modelo, Ano = ano };

            veiculos.Add(novo);

            // Redireciona de volta à lista
            return RedirectToAction("Index");
        }
    }
}
