using Microsoft.AspNetCore.Mvc;
using PortalTarefas.Web.Models;
using PortalTarefas.Web.Services;
using PortalTarefas.Web.ViewModels;

namespace PortalTarefas.Web.Controllers
{
    public class TarefasController : Controller
    {
        private readonly TarefaService _service;

        public TarefasController(TarefaService service)
        {
            _service = service;
        }

        // Lista e filtro de tarefas
        public async Task<IActionResult> Index(bool? concluida)
        {
            ViewBag.Concluida = concluida;

            var tarefas = await _service.ListarAsync(concluida);

            return View(tarefas);
        }

        // Detalhes da tarefa
        public async Task<IActionResult> Details(int id)
        {
            var tarefa = await _service.ObterPorIdAsync(id);

            if (tarefa == null)
                return NotFound();

            return View(tarefa);
        }

        // Exibe o formulário
        public IActionResult Create()
        {
            return View();
        }

        // Recebe e valida o formulário
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TarefaFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var tarefa = new Tarefa
            {
                Titulo = model.Titulo,
                Descricao = model.Descricao,
                Prazo = model.Prazo,
                Concluida = false
            };

            await _service.AdicionarAsync(tarefa);

            return RedirectToAction(nameof(Index));
        }
    }
}