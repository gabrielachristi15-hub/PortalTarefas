
const API_URL = import.meta.env.VITE_API_BASE_URL;

export interface TarefaResumo {
  id: number;
  titulo: string;
  descricao: string;
  concluida: boolean;
}

export interface TarefaDetalhe extends TarefaResumo {
  prazo: string | null;
  rowVersion: string;
}

export interface PaginaTarefas {
  itens: TarefaResumo[];
  pagina: number;
  tamanho: number;
  totalRegistros: number;
  totalPaginas: number;
}

export interface FiltrosTarefas {
  pagina?: number;
  tamanho?: number;
  busca?: string;
  concluida?: boolean;
  ordenarPor?: string;
  direcao?: string;
}

export interface CriarTarefa {
  titulo: string;
  descricao: string;
  prazo: string | null;
}

export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  status: number;
  problem: ProblemDetails;

  constructor(status: number, problem: ProblemDetails) {
    super(
      problem.detail ||
      problem.title ||
      "Ocorreu um erro na comunicação com a API."
    );

    this.name = "ApiError";
    this.status = status;
    this.problem = problem;
  }
}

// Função central de comunicação HTTP
async function requisicao<T>(
  rota: string,
  options: RequestInit = {}
): Promise<T> {
  let response: Response;

  try {
    response = await fetch(`${API_URL}${rota}`, {
      ...options,
      headers: {
        Accept: "application/json",
        ...options.headers,
      },
    });
  } catch (error) {
    if (error instanceof Error && error.name === "AbortError") {
      throw error;
    }

    throw new ApiError(0, {
      title: "Erro de conexão",
      detail: "Não foi possível conectar à API.",
    });
  }

  if (!response.ok) {
    let problem: ProblemDetails;

    try {
      problem = await response.json() as ProblemDetails;
    } catch {
      problem = {
        title: "Erro HTTP",
        detail: "A API retornou uma resposta de erro.",
      };
    }

    throw new ApiError(response.status, problem);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

// Listar tarefas com filtros e paginação
export function listarTarefas(
  filtros: FiltrosTarefas,
  signal?: AbortSignal
) {
  const parametros = new URLSearchParams();

  Object.entries(filtros).forEach(([chave, valor]) => {
    if (valor !== undefined && valor !== "") {
      parametros.set(chave, String(valor));
    }
  });

  return requisicao<PaginaTarefas>(
    `/tarefas?${parametros.toString()}`,
    { signal }
  );
}

// Consultar detalhes de uma tarefa
export function obterTarefa(
  id: number,
  signal?: AbortSignal
) {
  return requisicao<TarefaDetalhe>(
    `/tarefas/${id}`,
    { signal }
  );
}

// Cadastrar uma tarefa
export function criarTarefa(dados: CriarTarefa) {
  return requisicao<TarefaDetalhe>("/tarefas", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(dados),
  });
}
