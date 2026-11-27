
import { Navigate, useLocation } from "react-router-dom";
import { type ReactNode } from "react";
import { useAuth } from "../context/AuthContext";

interface Props {
  children: ReactNode;
  roles?: string[];
  permissao?: string;
}

export default function ProtectedRoute({
  children,
  roles,
  permissao
}: Props) {
  const { usuario, carregando } = useAuth();
  const location = useLocation();

  if (carregando) {
    return <p role="status">Verificando autenticação...</p>;
  }

  if (!usuario) {
    return (
      <Navigate
        to="/login"
        state={{ from: location }}
        replace
      />
    );
  }

  if (roles && !roles.some(role => usuario.roles.includes(role))) {
    return <main><h1>Acesso negado</h1><p>Você não possui permissão para acessar esta página.</p></main>;
  }

  if (permissao && !usuario.permissoes.includes(permissao)) {
    return <main><h1>Acesso negado</h1><p>Você não possui a permissão necessária.</p></main>;
  }

  return children;
}
