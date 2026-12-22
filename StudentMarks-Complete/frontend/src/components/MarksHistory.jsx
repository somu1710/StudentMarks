import { useEffect, useState } from "react";
import { getHistory } from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";

// Who changed which mark, and when.
export default function MarksHistory({ student }) {
  const [changes, setChanges] = useState([]);
  const { error, run } = useAction();

  // "student" is a new object after every save,
  // so the list loads again after every save.
  useEffect(() => {
    run(async () => {
      setChanges(
        await getHistory(student.rollNumber)
      );
    });
  }, [student]);

  if (error) {
    return <ErrorMessage text={error} />;
  }

  if (changes.length === 0) {
    return null;
  }

  return (
    <section className="history">
      <h3>Changed marks</h3>

      <table>
        <thead>
          <tr>
            <th scope="col">When</th>
            <th scope="col">Subject</th>
            <th scope="col">Change</th>
            <th scope="col">By</th>
          </tr>
        </thead>
        <tbody>
          {changes.map((change, index) => (
            <tr key={changes.length - index}>
              <td>{formatTime(change.changedAt)}</td>
              <td>{formatName(change.subject)}</td>
              <td>
                {change.oldMark} to{" "}
                <strong>{change.newMark}</strong>
              </td>
              <td>{change.changedBy}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </section>
  );
}

// The API sends UTC time. The browser shows it in
// the time of the user, for example India time.
function formatTime(text) {
  return new Date(text).toLocaleString("en-IN", {
    day: "numeric",
    month: "short",
    hour: "numeric",
    minute: "2-digit",
  });
}

function formatName(subject) {
  if (subject === "ComputerScience") {
    return "Computer Science";
  }

  return subject;
}
