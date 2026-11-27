
import {
  BrowserRouter,
  Routes,
  Route,
  NavLink,
  useNavigate
} from "react-router-dom";

import { useState } from "react";
import { useAuth } from "./context/AuthContext";
import ProtectedRoute from "./components/ProtectedRoute";

import TarefasPage from "./pages/TarefasPage";
import DetalheTarefaPage from "./pages/DetalheTarefaPage";
import NovaTarefaPage from "./pages/NovaTarefaPage";
import LoginPage from "./pages/LoginPage";

import "./App.css";

function Layout() {
  const { usuario, logout } = useAuth();
  const navigate = useNavigate();
  const [erroLogout, setErroLogout] = useState("");

  async function encerrarSessao() {
    setErroLogout("");

    try {
      await logout();
      navigate("/login", { replace: true });
    } catch {
      setErroLogout("Não foi possível encerrar a sessão.");
    }
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <div className="topbar-inner">
          <NavLink to="/" className="brand">
            <span className="brand-mark">PT</span>

            <span className="brand-text">
              <strong>PortalTarefas</strong>
              <small>Organize sua rotina</small>
            </span>
          </NavLink>

          <nav className="topnav">
            {usuario ? (
              <>
                <NavLink to="/" end>
                  Minhas tarefas
                </NavLink>

                <NavLink to="/nova">
                  Nova tarefa
                </NavLink>

                <span className="user-label">
                  {usuario.email}
                </span>

                <button
                  type="button"
                  className="logout-btn"
                  onClick={encerrarSessao}
                >
                  Sair
                </button>
              </>
            ) : (
              <NavLink to="/login">Entrar</NavLink>
            )}
          </nav>
        </div>
      </header>

      {erroLogout && (
        <p role="alert" className="form-error logout-error">
          {erroLogout}
        </p>
      )}

      <div className="content-wrap">
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          <Route
            path="/"
            element={
              <ProtectedRoute>
                <TarefasPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/tarefas/:id"
            element={
              <ProtectedRoute>
                <DetalheTarefaPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/nova"
            element={
              <ProtectedRoute roles={["Usuario", "Administrador"]}>
                <NovaTarefaPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="*"
            element={<main><h1>Página não encontrada</h1></main>}
          />
        </Routes>
      </div>

      <footer className="footer">
        PortalTarefas · Gerenciamento de atividades
      </footer>
    </div>
  );
}

function App() {
  return (
    <BrowserRouter>
      <Layout />
    </BrowserRouter>
  );
}

export default App;
