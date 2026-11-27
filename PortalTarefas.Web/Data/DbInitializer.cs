using Microsoft.EntityFrameworkCore;
using PortalTarefas.Web.Models;

namespace PortalTarefas.Web.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(PortalTarefasDbContext context)
        {
            if (await context.Tarefas.AnyAsync())
                return;

            var tarefas = new List<Tarefa>
            {
                new Tarefa
                {
                    Titulo = "Estudar ASP.NET Core",
                    Descricao = "Estudar os conceitos de APIs.",
                    Concluida = false
                },
                new Tarefa
                {
                    Titulo = "Praticar SQL",
                    Descricao = "Realizar consultas no banco de dados.",
                    Concluida = true
                },
                new Tarefa
                {
                    Titulo = "Desenvolver o projeto",
                    Descricao = "Implementar o PortalTarefas.",
                    Concluida = false
                }
            };

            await context.Tarefas.AddRangeAsync(tarefas);
            await context.SaveChangesAsync();
        }
    }
}
