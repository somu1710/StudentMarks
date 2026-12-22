import { useEffect, useState } from "react";
import { getDashboard } from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";

export default function DashboardPage({ onOpen }) {
  const [data, setData] = useState(null);
  const { error, run } = useAction();

  useEffect(() => {
    run(async () => {
      setData(await getDashboard());
    });
  }, []);

  if (!data) {
    return (
      <main className="page">
        <ErrorMessage text={error} />
      </main>
    );
  }

  return (
    <main className="page">
      <h2 className="headline">
        {data.passedCount} of {data.studentCount}{" "}
        students passed
      </h2>
      <p className="lead">
        The average total is{" "}
        <strong>{data.averageTotal.toFixed(1)}</strong>{" "}
        out of 600. The average attendance is{" "}
        <strong>
          {data.averageAttendance.toFixed(1)}%
        </strong>
        .
      </p>

      <div className="columns">
        <section>
          <h3>First 5 ranks</h3>
          <table>
            <thead>
              <tr>
                <th scope="col">Rank</th>
                <th scope="col">Name</th>
                <th scope="col" className="number">
                  Total
                </th>
              </tr>
            </thead>
            <tbody>
              {data.toppers.map((topper) => (
                <tr key={topper.rollNumber}>
                  <td className="rank">
                    {topper.position}
                  </td>
                  <td>
                    <button
                      type="button"
                      className="link"
                      onClick={() =>
                        onOpen(topper.rollNumber)
                      }
                    >
                      {topper.name}
                    </button>
                    <br />
                    <span className="muted">
                      {topper.studyGroup}
                    </span>
                  </td>
                  <td className="number">
                    {topper.total}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>

        <section>
          <h3>Groups</h3>
          <table>
            <thead>
              <tr>
                <th scope="col">Group</th>
                <th scope="col">Passed</th>
                <th scope="col" className="number">
                  Average
                </th>
              </tr>
            </thead>
            <tbody>
              {data.groups.map((group) => (
                <tr key={group.studyGroup}>
                  <td>{group.studyGroup}</td>
                  <td>
                    {group.passedCount} of{" "}
                    {group.studentCount}
                  </td>
                  <td className="number">
                    {group.averageTotal.toFixed(1)}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      </div>
    </main>
  );
}
