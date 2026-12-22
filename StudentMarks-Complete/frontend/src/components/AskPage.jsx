import { useState } from "react";
import { askQuestion } from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";

const EXAMPLES = [
  "Who failed in Maths?",
  "Who has the highest total in Maths Biology?",
  "Which students are from Vellore?",
];

export default function AskPage() {
  const [question, setQuestion] = useState("");
  const [answer, setAnswer] = useState("");
  const { busy, error, run } = useAction();

  async function handleSubmit(event) {
    event.preventDefault();
    setAnswer("");

    await run(async () => {
      const response = await askQuestion(question);
      setAnswer(response.answer);
    });
  }

  return (
    <main className="page narrow">
      <h2>Ask about the results</h2>
      <p>
        Type a question in plain English. Claude
        reads the results and answers. It can make
        mistakes, so check important marks.
      </p>

      <form onSubmit={handleSubmit}>
        <label className="field">
          <span>Question</span>
          <textarea
            rows={3}
            maxLength={500}
            value={question}
            onChange={(event) =>
              setQuestion(event.target.value)
            }
          />
        </label>
        <button
          type="submit"
          disabled={!question.trim() || busy}
        >
          {busy ? "Finding the answer" : "Ask"}
        </button>
      </form>

      <ErrorMessage text={error} />

      {answer && (
        <p className="answer" role="status">
          {answer}
        </p>
      )}

      <h3>Examples</h3>
      <ul className="examples">
        {EXAMPLES.map((text) => (
          <li key={text}>
            <button
              type="button"
              className="link"
              onClick={() => setQuestion(text)}
            >
              {text}
            </button>
          </li>
        ))}
      </ul>
    </main>
  );
}
