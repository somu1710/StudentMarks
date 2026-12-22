import { useState } from "react";
import { deleteStudent } from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";
import StudentDetails from "./StudentDetails.jsx";
import StudentForm from "./StudentForm.jsx";
import MarksTable from "./MarksTable.jsx";
import MarksHistory from "./MarksHistory.jsx";

// The result of one student.
export default function ResultPage({
  student,
  isTeacher,
  onChanged,
  onDeleted,
}) {
  const [editing, setEditing] = useState(false);
  const { busy, error, run } = useAction();

  async function handleDelete() {
    const sure = window.confirm(
      "Delete " + student.name + " (" +
        student.rollNumber + ")? The marks, the " +
        "history and the login are also deleted. " +
        "You cannot undo this."
    );

    if (!sure) {
      return;
    }

    await run(async () => {
      await deleteStudent(student.rollNumber);
      onDeleted();
    });
  }

  if (editing) {
    return (
      <main className="page">
        <StudentForm
          student={student}
          onCancel={() => setEditing(false)}
          onSaved={(updated) => {
            onChanged(updated);
            setEditing(false);
          }}
        />
      </main>
    );
  }

  return (
    <main className="result">
      <p className="print-only">
        AVM Matriculation School. Public exam
        results. Practice project, not an official
        mark sheet.
      </p>

      <section className="details">
        <StudentDetails student={student} />

        <div className="actions">
          <button
            type="button"
            className="secondary"
            onClick={() => window.print()}
          >
            Print or save as PDF
          </button>

          {isTeacher && (
            <>
              <button
                type="button"
                className="secondary"
                onClick={() => setEditing(true)}
              >
                Edit details
              </button>
              <button
                type="button"
                className="danger"
                disabled={busy}
                onClick={handleDelete}
              >
                Delete student
              </button>
            </>
          )}
        </div>

        <ErrorMessage text={error} />
      </section>

      <div>
        <MarksTable
          student={student}
          canEdit={isTeacher}
          onSaved={onChanged}
        />

        {isTeacher && (
          <MarksHistory student={student} />
        )}
      </div>
    </main>
  );
}
