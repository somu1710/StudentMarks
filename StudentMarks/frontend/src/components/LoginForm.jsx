import { useState } from "react";
import { login } from "../api.js";
import Board from "./Board.jsx";

export default function LoginForm({
  message,
  onLogin,
}) {
  const [userName, setUserName] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState(message);
  const [loading, setLoading] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();
    setLoading(true);
    setError("");

    try {
      const user = await login(userName, password);
      onLogin(user);
    } catch (err) {
      setError(err.message);
      setPassword("");
      setLoading(false);
    }
  }

  const ready = userName.trim() && password;

  return (
    <Board full>
      <form
        className="login-form"
        onSubmit={handleSubmit}
      >
        <label htmlFor="userName">User name</label>
        <input
          id="userName"
          className="text-input"
          value={userName}
          onChange={(event) =>
            setUserName(event.target.value)
          }
          autoComplete="username"
          autoCapitalize="none"
          autoFocus
        />

        <label htmlFor="password">Password</label>
        <input
          id="password"
          className="text-input"
          type="password"
          value={password}
          onChange={(event) =>
            setPassword(event.target.value)
          }
          autoComplete="current-password"
        />

        <button
          type="submit"
          className="chalk-button"
          disabled={!ready || loading}
        >
          {loading ? "Logging in" : "Log in"}
        </button>

        <p className="hint">
          Students: your user name is your
          roll number.
        </p>

        {error && (
          <p className="error" role="alert">
            {error}
          </p>
        )}
      </form>
    </Board>
  );
}
