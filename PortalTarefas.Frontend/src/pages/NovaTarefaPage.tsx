
import { useState, type FormEvent } from "react";
import { Link, useNavigate } from "react-router-dom";
import { ApiError, criarTarefa } from "../api/tarefas";

export default function NovaTarefaPage() {
  const navigate = useNavigate();

  const [titulo, setTitulo] = useState("");
  const [descricao, setDescricao] = useState("");
  const [prazo, setPrazo] = useState("");
  const [carregando, setCarregando] = useState(false);
  const [erro, setErro] = useState("");

  async function cadastrar(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setCarregando(true);
    setErro("");

    try {
      await criarTarefa({
        titulo: titulo.trim(),
        descricao: descricao.trim(),
        prazo: prazo
          ? new Date(`${prazo}T12:00:00`).toISOString()
          : null
      });

      navigate("/");
    } catch (error) {
      if (error instanceof ApiError) {
        const validacoes = error.problem.errors
          ? Object.values(error.problem.errors).flat().join(" ")
          : "";

        setErro(
          validacoes ||
          error.problem.detail ||
          error.problem.title ||
          error.message
        );
      } else {
        setErro("Não foi possível conectar à API.");
      }
    } finally {
      setCarregando(false);
    }
  }

  return (
    <main>
      <Link to="/">← Voltar para tarefas</Link>

      <h1>Nova tarefa</h1>
      <p>Preencha os dados abaixo para cadastrar uma atividade.</p>

      <form onSubmit={cadastrar}>
        <div className="form-group">
          <label htmlFor="titulo">Título</label>
          <input
            id="titulo"
            type="text"
            value={titulo}
            onChange={(event) => setTitulo(event.target.value)}
            placeholder="Digite o título da tarefa"
            maxLength={100}
            required
          />
        </div>

        <div className="form-group">
          <label htmlFor="descricao">Descrição</label>
          <textarea
            id="descricao"
            value={descricao}
            onChange={(event) => setDescricao(event.target.value)}
            placeholder="Descreva a atividade"
            maxLength={500}
            rows={4}
          />
        </div>

        <div className="form-group">
          <label htmlFor="prazo">Prazo</label>
          <input
            id="prazo"
            type="date"
            value={prazo}
            onChange={(event) => setPrazo(event.target.value)}
          />
        </div>

        {erro && (
          <p role="alert" className="form-error">
            {erro}
          </p>
        )}

        <button type="submit" disabled={carregando}>
          {carregando ? "Salvando..." : "Cadastrar tarefa"}
        </button>
      </form>
    </main>
  );
}
