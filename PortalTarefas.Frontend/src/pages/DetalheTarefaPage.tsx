
import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import {
  ApiError,
  obterTarefa,
  type TarefaDetalhe
} from "../api/tarefas";

type Estado = "idle" | "loading" | "success" | "error";

export default function DetalheTarefaPage() {
  const { id } = useParams<{ id: string }>();

  const [tarefa, setTarefa] = useState<TarefaDetalhe | null>(null);
  const [estado, setEstado] = useState<Estado>("idle");
  const [erro, setErro] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    async function carregar() {
      const identificador = Number(id);

      if (!Number.isInteger(identificador) || identificador <= 0) {
        setErro("Identificador de tarefa inválido.");
        setEstado("error");
        return;
      }

      setEstado("loading");
      setErro("");
      setTarefa(null);

      try {
        const resultado = await obterTarefa(
          identificador,
          controller.signal
        );

        setTarefa(resultado);
        setEstado("success");
      } catch (error) {
        if (controller.signal.aborted) return;

        if (error instanceof ApiError) {
          setErro(
            `${error.problem.title || "Erro HTTP"}: ${
              error.problem.detail || error.message
            } (HTTP ${error.status})`
          );
        } else {
          setErro("Não foi possível carregar os detalhes da tarefa.");
        }

        setEstado("error");
      }
    }

    carregar();

    return () => controller.abort();
  }, [id]);

  return (
    <main>
      <Link to="/">Voltar para tarefas</Link>

      <h1>Detalhes da tarefa</h1>

      {estado === "idle" && <p>Aguardando consulta.</p>}

      {estado === "loading" && (
        <p role="status">Carregando detalhes...</p>
      )}

      {estado === "error" && (
        <section role="alert">
          <h2>Não foi possível abrir a tarefa</h2>
          <p>{erro}</p>
        </section>
      )}

      {estado === "success" && tarefa && (
        <section>
          <h2>{tarefa.titulo}</h2>

          <p>{tarefa.descricao}</p>

          <p>
            Situação: {tarefa.concluida ? "Concluída" : "Pendente"}
          </p>

          <p>
            Prazo:{" "}
            {tarefa.prazo
              ? new Date(tarefa.prazo).toLocaleDateString("pt-BR")
              : "Não definido"}
          </p>

          <p>Código: {tarefa.id}</p>
        </section>
      )}
    </main>
  );
}
