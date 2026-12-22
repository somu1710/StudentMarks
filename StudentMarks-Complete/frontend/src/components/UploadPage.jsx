import { useState } from "react";
import { importMarks } from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";

const SAMPLE =
  "RollNumber,Tamil,English,Maths,Physics," +
  "Chemistry,ComputerScience,Biology\n" +
  "1001,88,76,95,89,84,97,\n" +
  "1011,93,89,94,91,96,,98\n";

export default function UploadPage() {
  const [file, setFile] = useState(null);
  const [result, setResult] = useState(null);
  const { busy, error, run } = useAction();

  async function handleSubmit(event) {
    event.preventDefault();
    setResult(null);

    await run(async () => {
      setResult(await importMarks(file));
    });
  }

  // Creates a file in the browser. No API call.
  function downloadSample() {
    const blob = new Blob([SAMPLE], {
      type: "text/csv",
    });
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");

    link.href = url;
    link.download = "sample-marks.csv";
    link.click();
    URL.revokeObjectURL(url);
  }

  const hasErrors =
    result && result.errors.length > 0;

  return (
    <main className="page narrow">
      <h2>Upload marks</h2>
      <p>
        Change the marks of many students with one
        CSV file. You can make it in Excel: choose
        Save As, then CSV. If one line is wrong,
        nothing is saved.
      </p>
      <p>
        <button
          type="button"
          className="link"
          onClick={downloadSample}
        >
          Download a sample file
        </button>
      </p>

      <form onSubmit={handleSubmit}>
        <label className="field">
          <span>CSV file</span>
          <input
            type="file"
            accept=".csv,text/csv"
            onChange={(event) =>
              setFile(event.target.files[0])
            }
          />
        </label>
        <button
          type="submit"
          disabled={!file || busy}
        >
          {busy ? "Uploading" : "Upload marks"}
        </button>
      </form>

      <ErrorMessage text={error} />

      {result && !hasErrors && (
        <p className="notice" role="status">
          Marks of {result.updatedCount} students
          are saved.
        </p>
      )}

      {hasErrors && (
        <div className="error" role="alert">
          <p>Nothing was saved. Correct these:</p>
          <ul>
            {result.errors.map((text) => (
              <li key={text}>{text}</li>
            ))}
          </ul>
        </div>
      )}
    </main>
  );
}
