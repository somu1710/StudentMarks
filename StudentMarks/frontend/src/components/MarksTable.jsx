import { useState } from "react";
import { updateMarks } from "../api.js";
import { markInWords } from "../markInWords.js";

function isValidMark(value) {
  if (!/^\d{1,3}$/.test(value)) {
    return false;
  }

  return Number(value) <= 100;
}

export default function MarksTable({
  student,
  canEdit,
  onSaved,
  onSessionEnd,
}) {
  const [editing, setEditing] = useState(false);
  const [draft, setDraft] = useState({});
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [saved, setSaved] = useState(false);

  function startEdit() {
    const values = {};

    for (const subject of student.subjects) {
      values[subject.code] = String(subject.mark);
    }

    setDraft(values);
    setError("");
    setSaved(false);
    setEditing(true);
  }

  function cancelEdit() {
    setError("");
    setEditing(false);
  }

  function changeMark(code, value) {
    setDraft({ ...draft, [code]: value });
  }

  async function handleSave(event) {
    event.preventDefault();

    const marks = {};

    for (const subject of student.subjects) {
      const value = draft[subject.code].trim();

      if (!isValidMark(value)) {
        setError(
          subject.name +
            " must be a whole number " +
            "from 0 to 100."
        );
        return;
      }

      marks[subject.code] = Number(value);
    }

    setSaving(true);
    setError("");

    try {
      const updated = await updateMarks(
        student.rollNumber,
        marks
      );
      onSaved(updated);
      setEditing(false);
      setSaved(true);
    } catch (err) {
      if (err.status === 401) {
        onSessionEnd(err.message);
        return;
      }

      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  return (
    <form
      className="marks"
      onSubmit={handleSave}
      noValidate
    >
      <table>
        <thead>
          <tr>
            <th scope="col">Subject</th>
            <th scope="col" className="number">
              Mark
            </th>
            <th scope="col" className="words">
              In words
            </th>
            <th scope="col">Result</th>
          </tr>
        </thead>

        <tbody>
          {student.subjects.map((subject) => (
            <tr
              key={subject.code}
              className={
                subject.passed || editing
                  ? ""
                  : "failed-row"
              }
            >
              <th scope="row">{subject.name}</th>

              <td className="number">
                {editing ? (
                  <input
                    className="mark-input"
                    aria-label={
                      subject.name + " mark"
                    }
                    inputMode="numeric"
                    maxLength={3}
                    value={draft[subject.code]}
                    onChange={(event) =>
                      changeMark(
                        subject.code,
                        event.target.value
                      )
                    }
                  />
                ) : (
                  subject.mark
                )}
              </td>

              <td className="words">
                {!editing &&
                  markInWords(subject.mark)}
              </td>

              <td>
                {!editing && (
                  <Result passed={subject.passed} />
                )}
              </td>
            </tr>
          ))}
        </tbody>

        {!editing && (
          <tfoot>
            <tr>
              <th scope="row">Percentage</th>
              <td className="number">
                {student.percentage.toFixed(2)}
              </td>
              <td className="words"></td>
              <td>
                <Result passed={student.passed} />
              </td>
            </tr>
          </tfoot>
        )}
      </table>

      <p className="note">
        Pass mark is {student.passMark} in
        every subject.
      </p>

      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}

      {canEdit && (
        <div className="actions">
          {/* Different keys: without them React reuses
              the clicked button as the submit button
              and saves at once. */}
          {editing ? (
            <>
              <button
                key="save"
                type="submit"
                disabled={saving}
              >
                {saving ? "Saving" : "Save marks"}
              </button>
              <button
                key="cancel"
                type="button"
                className="secondary"
                disabled={saving}
                onClick={cancelEdit}
              >
                Cancel
              </button>
            </>
          ) : (
            <button
              key="update"
              type="button"
              className="secondary"
              onClick={startEdit}
            >
              Update marks
            </button>
          )}

          <span className="saved" role="status">
            {saved && !editing ? "Marks saved" : ""}
          </span>
        </div>
      )}
    </form>
  );
}

function Result({ passed }) {
  return (
    <span className={passed ? "pass" : "fail"}>
      {passed ? "Pass" : "Fail"}
    </span>
  );
}
