import { useState } from "react";
import { login } from "../api.js";
import { useAction } from "../useAction.js";
import Board from "./Board.jsx";
import ErrorMessage from "./ErrorMessage.jsx";

export default function LoginForm({
  message,
  onLogin,
}) {
  const [userName, setUserName] = useState("");
  const [password, setPassword] = useState("");
  const { busy, error, run } = useAction();

  async function handleSubmit(event) {
    event.preventDefault();

    await run(async () => {
      // Empty the box first, so a wrong password
      // must be typed again.
      setPassword("");
      onLogin(await login(userName, password));
    });
  }

  const ready = userName.trim() && password;

  return (
    <Board full drawings>
      <form
        className="login-form"
        onSubmit={handleSubmit}
      >
        <label htmlFor="userName">User name</label>
        <input
          id="userName"
          className="board-input"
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
          className="board-input"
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
          disabled={!ready || busy}
        >
          {busy ? "Logging in" : "Log in"}
        </button>

        <p className="hint">
          Students: your user name is your
          roll number.
        </p>

        <ErrorMessage
          text={error || (busy ? "" : message)}
        />
      </form>
    </Board>
  );
}
