
import {
  createContext,
  useContext,
  useEffect,
  useState,
  type PropsWithChildren
} from "react";

import {
  entrar,
  sair,
  consultarSessao,
  AuthError,
  type UsuarioAutenticado
} from "../api/auth";

interface AuthContextData {
  usuario: UsuarioAutenticado | null;
  carregando: boolean;
  erro: string;
  login: (email: string, senha: string) => Promise<void>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextData | undefined>(undefined);

export function AuthProvider({ children }: PropsWithChildren) {
  const [usuario, setUsuario] = useState<UsuarioAutenticado | null>(null);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState("");

  // Restaurar a sessão ao abrir a aplicação
  useEffect(() => {
    let ativo = true;

    consultarSessao()
      .then((dados) => {
        if (ativo) setUsuario(dados);
      })
      .catch((error) => {
        if (!ativo) return;

        setUsuario(null);
        setErro(
          error instanceof AuthError
            ? error.message
            : "Não foi possível verificar a sessão."
        );
      })
      .finally(() => {
        if (ativo) setCarregando(false);
      });

    return () => {
      ativo = false;
    };
  }, []);

  async function login(email: string, senha: string) {
    setErro("");
    const dados = await entrar(email, senha);
    setUsuario(dados);
  }

  async function logout() {
    await sair();
    setUsuario(null);
  }

  return (
    <AuthContext.Provider
      value={{ usuario, carregando, erro, login, logout }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const contexto = useContext(AuthContext);

  if (!contexto) {
    throw new Error("useAuth deve ser utilizado dentro de AuthProvider.");
  }

  return contexto;
}
