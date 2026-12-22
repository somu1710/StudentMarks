import { useEffect, useState } from "react";
import { getStudent } from "../api.js";
import { useAction } from "../useAction.js";
import Board from "./Board.jsx";
import ErrorMessage from "./ErrorMessage.jsx";
import SearchForm from "./SearchForm.jsx";
import ResultPage from "./ResultPage.jsx";
import ClassListPage from "./ClassListPage.jsx";
import DashboardPage from "./DashboardPage.jsx";
import UploadPage from "./UploadPage.jsx";
import AskPage from "./AskPage.jsx";
import PasswordPage from "./PasswordPage.jsx";

const TEACHER_PAGES = [
  { code: "result", name: "Result" },
  { code: "list", name: "Class list" },
  { code: "dashboard", name: "Dashboard" },
  { code: "upload", name: "Upload marks" },
  { code: "ask", name: "Ask" },
  { code: "password", name: "Password" },
];

const STUDENT_PAGES = [
  { code: "result", name: "My result" },
  { code: "password", name: "Password" },
];

// Shows the board, the menu and one page.
export default function HomePage({
  user,
  onLogout,
}) {
  const [page, setPage] = useState("result");
  const [student, setStudent] = useState(null);
  const { busy, error, run } = useAction();

  // This only hides buttons. The real check
  // is [Authorize] in the C# API.
  const isTeacher = user.role === "Teacher";
  const pages = isTeacher
    ? TEACHER_PAGES
    : STUDENT_PAGES;

  async function openStudent(rollNumber) {
    let found = null;

    await run(async () => {
      found = await getStudent(rollNumber);
    });

    setStudent(found);
    setPage("result");
  }

  // A student sees their own marks at once.
  useEffect(() => {
    if (user.rollNumber) {
      openStudent(user.rollNumber);
    }
  }, [user.rollNumber]);

  const onResult = page === "result";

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

  const nav = (
    <nav aria-label="Pages">
      {pages.map((item) => (
        <button
          key={item.code}
          type="button"
          aria-current={
            item.code === page ? "page" : undefined
          }
          onClick={() => setPage(item.code)}
        >
          {item.name}
        </button>
      ))}
    </nav>
  );

  return (
    <>
      <Board
        full={onResult && !student}
        drawings={onResult}
        group={student ? student.studyGroup : ""}
        account={account}
        nav={nav}
      >
        {onResult && isTeacher && (
          <SearchForm
            loading={busy}
            onSearch={openStudent}
          />
        )}

        {onResult && <ErrorMessage text={error} />}
      </Board>

      {onResult && student && (
        // key: a new roll number starts
        // with a fresh page
        <ResultPage
          key={student.rollNumber}
          student={student}
          isTeacher={isTeacher}
          onChanged={setStudent}
          onDeleted={() => {
            setStudent(null);
            setPage("list");
          }}
        />
      )}

      {page === "list" && (
        <ClassListPage onOpen={openStudent} />
      )}

      {page === "dashboard" && (
        <DashboardPage onOpen={openStudent} />
      )}

      {page === "upload" && <UploadPage />}

      {page === "ask" && <AskPage />}

      {page === "password" && <PasswordPage />}
    </>
  );
}
