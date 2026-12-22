import { useState } from "react";

// A custom hook: code with state that many
// components share. Every page needs "busy" and
// "error" when it calls the API.
//
// const { busy, error, setError, run } =
//   useAction();
//
// await run(async () => {
//   await updateMarks(...);
// });
export function useAction() {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  async function run(action) {
    setBusy(true);
    setError("");

    try {
      await action();
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  return { busy, error, setError, run };
}
