
import { useEffect, useState, type FormEvent } from "react";
import { Link, useSearchParams } from "react-router-dom";
import {
  ApiError,
  listarTarefas,
  type FiltrosTarefas,
  type PaginaTarefas
} from "../api/tarefas";

type Estado = "idle" | "loading" | "success" | "empty" | "error";

export default function TarefasPage() {
  const [params, setParams] = useSearchParams();

  const pagina = Math.max(1, Number(params.get("pagina")) || 1);
  const tamanho = Number(params.get("tamanho")) || 10;
  const busca = params.get("busca") || "";
  const statusUrl = params.get("concluida");
  const concluida =
    statusUrl === null ? undefined : statusUrl === "true";
  const ordenarPor = params.get("ordenarPor") || "id";
  const direcao = params.get("direcao") || "asc";

  const [buscaInput, setBuscaInput] = useState(busca);
  const [dados, setDados] = useState<PaginaTarefas | null>(null);
  const [estado, setEstado] = useState<Estado>("idle");
  const [erro, setErro] = useState("");

  useEffect(() => {
    setBuscaInput(busca);
  }, [busca]);

  useEffect(() => {
    const controller = new AbortController();

    async function carregar() {
      setEstado("loading");
      setErro("");

      try {
        const filtros: FiltrosTarefas = {
          pagina,
          tamanho,
          busca,
          concluida,
          ordenarPor,
          direcao
        };

        const resultado = await listarTarefas(
          filtros,
          controller.signal
        );

        setDados(resultado);
        setEstado(
          resultado.itens.length === 0 ? "empty" : "success"
        );
      } catch (error) {
        if (controller.signal.aborted) return;

        setErro(
          error instanceof ApiError
            ? error.message
            : "Não foi possível conectar ao servidor."
        );

        setEstado("error");
      }
    }

    carregar();

    return () => controller.abort();
  }, [pagina, tamanho, busca, concluida, ordenarPor, direcao]);

  function atualizarFiltro(chave: string, valor: string) {
    const novos = new URLSearchParams(params);

    if (valor) {
      novos.set(chave, valor);
    } else {
      novos.delete(chave);
    }

    // Mantém a página solicitada ao navegar.
    // Outros filtros reiniciam a paginação.
    if (chave !== "pagina") {
      novos.set("pagina", "1");
    }

    setParams(novos);
  }

  function pesquisar(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    atualizarFiltro("busca", buscaInput.trim());
  }

  return (
    <main className="tasks-page">
      <div className="page-heading">
        <div>
          <span className="eyebrow">PAINEL DE ATIVIDADES</span>
          <h1>Minhas tarefas</h1>
          <p className="page-subtitle">
            Organize suas atividades e acompanhe seu progresso.
          </p>
        </div>

        <Link to="/nova" className="primary-btn">
          + Nova tarefa
        </Link>
      </div>

      <section className="stats-row">
        <article className="stat-card">
          <span>Total de registros</span>
          <strong>{dados?.totalRegistros ?? "—"}</strong>
        </article>

        <article className="stat-card">
          <span>Página atual</span>
          <strong>{pagina}</strong>
        </article>

        <article className="stat-card">
          <span>Registros por página</span>
          <strong>{tamanho}</strong>
        </article>
      </section>

      <section className="filters-panel">
        <div className="section-heading">
          <div>
            <h2>Consultar tarefas</h2>
            <p>Utilize os filtros para localizar uma atividade.</p>
          </div>
        </div>

        <form onSubmit={pesquisar} className="filter-grid">
          <div className="field search-field">
            <label htmlFor="busca">Buscar</label>
            <input
              id="busca"
              value={buscaInput}
              onChange={(event) => setBuscaInput(event.target.value)}
              placeholder="Título ou descrição..."
            />
          </div>

          <div className="field">
            <label htmlFor="concluida">Situação</label>
            <select
              id="concluida"
              value={statusUrl ?? ""}
              onChange={(event) =>
                atualizarFiltro("concluida", event.target.value)
              }
            >
              <option value="">Todas</option>
              <option value="true">Concluídas</option>
              <option value="false">Pendentes</option>
            </select>
          </div>

          <div className="field">
            <label htmlFor="ordenarPor">Ordenar por</label>
            <select
              id="ordenarPor"
              value={ordenarPor}
              onChange={(event) =>
                atualizarFiltro("ordenarPor", event.target.value)
              }
            >
              <option value="id">Código</option>
              <option value="titulo">Título</option>
              <option value="prazo">Prazo</option>
              <option value="concluida">Situação</option>
            </select>
          </div>

          <div className="field">
            <label htmlFor="direcao">Direção</label>
            <select
              id="direcao"
              value={direcao}
              onChange={(event) =>
                atualizarFiltro("direcao", event.target.value)
              }
            >
              <option value="asc">Crescente</option>
              <option value="desc">Decrescente</option>
            </select>
          </div>

          <button type="submit" className="primary-btn filter-button">
            Pesquisar
          </button>
        </form>
      </section>

      <section className="results-section">
        <div className="section-heading">
          <div>
            <h2>Lista de atividades</h2>
            <p>Suas tarefas cadastradas no sistema.</p>
          </div>

          <div className="field page-size">
            <label htmlFor="tamanho">Por página</label>
            <select
              id="tamanho"
              value={tamanho}
              onChange={(event) =>
                atualizarFiltro("tamanho", event.target.value)
              }
            >
              <option value="1">1</option>
              <option value="5">5</option>
              <option value="10">10</option>
              <option value="50">50</option>
            </select>
          </div>
        </div>

        {estado === "idle" && (
          <p className="feedback-message">Aguardando consulta.</p>
        )}

        {estado === "loading" && (
          <div className="feedback-message" role="status">
            <span className="loader" />
            Carregando atividades...
          </div>
        )}

        {estado === "error" && (
          <div className="error-state" role="alert">
            <strong>Não foi possível carregar as tarefas</strong>
            <p>{erro}</p>
            <button
              className="secondary-btn"
              onClick={() => setParams(new URLSearchParams(params))}
            >
              Tentar novamente
            </button>
          </div>
        )}

        {estado === "empty" && (
          <div className="empty-state">
            <span className="empty-icon">◇</span>
            <h3>Nenhuma tarefa encontrada</h3>
            <p>Experimente modificar os filtros ou cadastrar uma nova tarefa.</p>
            <Link to="/nova" className="primary-btn">
              Cadastrar tarefa
            </Link>
          </div>
        )}

        {estado === "success" && dados && (
          <>
            <div className="task-grid">
              {dados.itens.map((tarefa) => (
                <article className="task-card" key={tarefa.id}>
                  <div className="task-card-top">
                    <span className="task-code">
                      TAREFA #{tarefa.id}
                    </span>

                    <span
                      className={`status-pill ${
                        tarefa.concluida ? "completed" : "pending"
                      }`}
                    >
                      {tarefa.concluida ? "Concluída" : "Pendente"}
                    </span>
                  </div>

                  <h3>{tarefa.titulo}</h3>

                  <p>
                    {tarefa.descricao || "Sem descrição cadastrada."}
                  </p>

                  <div className="task-card-footer">
                    <Link to={`/tarefas/${tarefa.id}`}>
                      Ver detalhes →
                    </Link>
                  </div>
                </article>
              ))}
            </div>

            <div className="pagination-bar">
              <span>
                Página {dados.pagina} de {dados.totalPaginas}
              </span>

              <div>
                <button
                  className="secondary-btn"
                  disabled={pagina <= 1}
                  onClick={() =>
                    atualizarFiltro("pagina", String(pagina - 1))
                  }
                >
                  Anterior
                </button>

                <button
                  className="secondary-btn"
                  disabled={pagina >= dados.totalPaginas}
                  onClick={() =>
                    atualizarFiltro("pagina", String(pagina + 1))
                  }
                >
                  Próxima
                </button>
              </div>
            </div>
          </>
        )}
      </section>
    </main>
  );
}
