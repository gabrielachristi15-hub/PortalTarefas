
const API_URL = import.meta.env.VITE_API_BASE_URL || "/api";

export interface UsuarioAutenticado {
  email: string;
  roles: string[];
  permissoes: string[];
}

interface RespostaErro {
  title?: string;
  detail?: string;
  status?: number;
}

export class AuthError extends Error {
  status: number;

  constructor(status: number, mensagem: string) {
    super(mensagem);
    this.name = "AuthError";
    this.status = status;
  }
}

// Obtém o token antifalsificação
async function obterTokenCsrf(): Promise<string> {
  const response = await fetch(`${API_URL}/auth/csrf`, {
    credentials: "same-origin"
  });

  if (!response.ok) {
    throw new AuthError(0, "Não foi possível obter o token de segurança.");
  }

  const dados = await response.json();
  return dados.token;
}

// Converte erros retornados pela API
async function tratarErro(response: Response): Promise<never> {
  let problema: RespostaErro = {};

  try {
    problema = await response.json();
  } catch {
    // Mantém a mensagem padrão quando não existe JSON.
  }

  throw new AuthError(
    response.status,
    problema.detail || problema.title || "Falha na autenticação."
  );
}

// Realiza o login
export async function entrar(
  email: string,
  password: string
): Promise<UsuarioAutenticado> {
  const csrf = await obterTokenCsrf();

  const response = await fetch(`${API_URL}/auth/login`, {
    method: "POST",
    credentials: "same-origin",
    headers: {
      "Content-Type": "application/json",
      "X-CSRF-TOKEN": csrf
    },
    body: JSON.stringify({ email, password })
  });

  if (!response.ok) {
    await tratarErro(response);
  }

  const usuario = await response.json();

  // Atualiza o token após a autenticação
  await obterTokenCsrf();

  return usuario;
}

// Consulta a sessão atual
export async function consultarSessao():
  Promise<UsuarioAutenticado | null> {
  const response = await fetch(`${API_URL}/auth/me`, {
    credentials: "same-origin"
  });

  if (response.status === 401) {
    return null;
  }

  if (!response.ok) {
    await tratarErro(response);
  }

  return response.json();
}

// Encerra a sessão
export async function sair(): Promise<void> {
  const csrf = await obterTokenCsrf();

  const response = await fetch(`${API_URL}/auth/logout`, {
    method: "POST",
    credentials: "same-origin",
    headers: {
      "X-CSRF-TOKEN": csrf
    }
  });

  if (!response.ok) {
    await tratarErro(response);
  }
}
