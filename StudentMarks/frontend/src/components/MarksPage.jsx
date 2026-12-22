import { useEffect, useState } from "react";
import { getStudent } from "../api.js";
import Board from "./Board.jsx";
import SearchForm from "./SearchForm.jsx";
import StudentDetails from "./StudentDetails.jsx";
import MarksTable from "./MarksTable.jsx";

export default function MarksPage({
  user,
  onLogout,
  onSessionEnd,
}) {
  const [student, setStudent] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  // This only hides buttons. The real check
  // is [Authorize] in the C# API.
  const isTeacher = user.role === "Teacher";

  async function loadStudent(rollNumber) {
    setLoading(true);
    setError("");

    try {
      setStudent(await getStudent(rollNumber));
    } catch (err) {
      if (err.status === 401) {
        onSessionEnd(err.message);
        return;
      }

      setStudent(null);
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  // A student sees their own marks at once.
  useEffect(() => {
    if (user.rollNumber) {
      loadStudent(user.rollNumber);
    }
  }, [user.rollNumber]);

  const account = (
    <div className="account">
      <span>
        {isTeacher
          ? "Teacher"
          : "Student " + user.userName}
      </span>
      <button type="button" onClick={onLogout}>
        Log out
      </button>
    </div>
  );

  return (
    <>
      <Board
        full={!student}
        group={student ? student.studyGroup : ""}
        account={account}
      >
        {isTeacher && (
          <SearchForm
            loading={loading}
            onSearch={loadStudent}
          />
        )}

        {error && (
          <p className="error" role="alert">
            {error}
          </p>
        )}
      </Board>

      {student && (
        // key: a new roll number starts
        // with a fresh page
        <main
          className="result"
          key={student.rollNumber}
        >
          <StudentDetails student={student} />

          <MarksTable
            student={student}
            canEdit={isTeacher}
            onSaved={setStudent}
            onSessionEnd={onSessionEnd}
          />
        </main>
      )}
    </>
  );
}
