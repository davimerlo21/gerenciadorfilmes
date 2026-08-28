using gerenciadorfilmes.Services;
using gerenciadorfilmes.viewmodels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gerenciadorfilmes.Controllers
{
    public class FilmesController : Controller
    {
        private readonly IFilmeService _filmeService;

        // O ASP.NET injeta o seu serviço automaticamente aqui através do Program.cs
        public FilmesController(IFilmeService filmeService)
        {
            _filmeService = filmeService;
        }

        // TELA 1: Listagem de Filmes (https://localhost:PORTA/Filmes)
        public IActionResult Index()
        {
            var listaDeFilmes = _filmeService.Listar();
            return View(listaDeFilmes);
        }

        // TELA 2: Exibir o Formulário de Cadastro (GET)
        public IActionResult Cadastrar()
        {
            var viewModel = new novofilmeviewmodel();

            // Carrega os gêneros do seu serviço e transforma no formato que o <select> do HTML precisa
            viewModel.Generos = _filmeService.ObterGeneros()
                .Select(g => new SelectListItem { Value = g.id.ToString(), Text = g.name })
                .ToList();

            return View(viewModel);
        }

        // AÇÃO: Processar o envio do Formulário ao clicar no botão (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cadastrar(novofilmeviewmodel model)
        {
            if (!ModelState.IsValid)
            {
                // Se faltar algum dado, recarrega a lista de gêneros e devolve a tela com os alertas
                model.Generos = _filmeService.ObterGeneros()
                    .Select(g => new SelectListItem { Value = g.id.ToString(), Text = g.name })
                    .ToList();
                return View(model);
            }

            // Chama o método "Adicionar" que você criou no seu FilmeService
            _filmeService.Adicionar(model);

            // Redireciona o usuário de volta para a listagem de filmes
            return RedirectToAction(nameof(Index));
        }
    }
}
