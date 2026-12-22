import { useState } from "react";
import { changePassword } from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";

const EMPTY = { current: "", next: "", again: "" };

export default function PasswordPage() {
  const [values, setValues] = useState(EMPTY);
  const [saved, setSaved] = useState(false);
  const { busy, error, setError, run } =
    useAction();

  function change(event) {
    setSaved(false);
    setValues({
      ...values,
      [event.target.name]: event.target.value,
    });
  }

  async function handleSubmit(event) {
    event.preventDefault();

    if (values.next !== values.again) {
      setError(
        "The two new passwords are not the same."
      );
      return;
    }

    await run(async () => {
      await changePassword(
        values.current,
        values.next
      );
      setValues(EMPTY);
      setSaved(true);
    });
  }

  return (
    <main className="page narrow">
      <h2>Change password</h2>

      <form onSubmit={handleSubmit}>
        <label className="field">
          <span>Current password</span>
          <input
            name="current"
            type="password"
            autoComplete="current-password"
            value={values.current}
            onChange={change}
            required
          />
        </label>

        <label className="field">
          <span>
            New password (8 or more characters)
          </span>
          <input
            name="next"
            type="password"
            autoComplete="new-password"
            minLength={8}
            value={values.next}
            onChange={change}
            required
          />
        </label>

        <label className="field">
          <span>New password again</span>
          <input
            name="again"
            type="password"
            autoComplete="new-password"
            value={values.again}
            onChange={change}
            required
          />
        </label>

        <button type="submit" disabled={busy}>
          Change password
        </button>
      </form>

      <ErrorMessage text={error} />

      {saved && (
        <p className="notice" role="status">
          Password changed.
        </p>
      )}
    </main>
  );
}
