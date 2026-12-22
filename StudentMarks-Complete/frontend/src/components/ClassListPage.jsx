import { useEffect, useState } from "react";
import { searchStudents } from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";
import StudentForm from "./StudentForm.jsx";

const FIRST_QUERY = {
  search: "",
  group: "",
  result: "",
  sort: "rollNumber",
  page: 1,
};

export default function ClassListPage({ onOpen }) {
  const [query, setQuery] = useState(FIRST_QUERY);
  const [text, setText] = useState("");
  const [list, setList] = useState(null);
  const [adding, setAdding] = useState(false);
  const [newLogin, setNewLogin] = useState(null);
  const { error, run } = useAction();

  // Runs again when any filter changes.
  useEffect(() => {
    // If the user changes the filter two times
    // fast, the old answer can come last.
    // "old" stops it from being shown.
    let old = false;

    run(async () => {
      const result = await searchStudents(query);

      if (!old) {
        setList(result);
      }
    });

    return () => {
      old = true;
    };
  }, [query]);

  // A new filter always starts at page 1.
  function changeFilter(name, value) {
    setQuery({ ...query, [name]: value, page: 1 });
  }

  if (adding) {
    return (
      <main className="page">
        <StudentForm
          student={null}
          onCancel={() => setAdding(false)}
          onSaved={(login) => {
            setNewLogin(login);
            setAdding(false);
            setText("");
            setQuery({ ...FIRST_QUERY });
          }}
        />
      </main>
    );
  }

  return (
    <main className="page">
      <div className="page-head">
        <h2>Class list</h2>
        <button
          type="button"
          onClick={() => {
            setNewLogin(null);
            setAdding(true);
          }}
        >
          Add student
        </button>
      </div>

      {newLogin && (
        <p className="notice" role="status">
          Student added. User name{" "}
          <strong>{newLogin.userName}</strong>,
          password{" "}
          <strong>
            {newLogin.temporaryPassword}
          </strong>
          . Write it down now. It is not shown
          again.
        </p>
      )}

      <form
        className="filters"
        onSubmit={(event) => {
          event.preventDefault();
          changeFilter("search", text);
        }}
      >
        <label className="field">
          <span>Name or city</span>
          <input
            type="search"
            value={text}
            maxLength={50}
            onChange={(event) =>
              setText(event.target.value)
            }
          />
        </label>
        <button type="submit" className="secondary">
          Search
        </button>

        <Choice
          label="Group"
          value={query.group}
          onChange={(value) =>
            changeFilter("group", value)
          }
          options={[
            ["", "All"],
            ["Computer Maths", "Computer Maths"],
            ["Maths Biology", "Maths Biology"],
          ]}
        />
        <Choice
          label="Result"
          value={query.result}
          onChange={(value) =>
            changeFilter("result", value)
          }
          options={[
            ["", "All"],
            ["pass", "Pass"],
            ["fail", "Fail"],
          ]}
        />
        <Choice
          label="Sort by"
          value={query.sort}
          onChange={(value) =>
            changeFilter("sort", value)
          }
          options={[
            ["rollNumber", "Roll number"],
            ["name", "Name"],
            ["total", "Highest total"],
          ]}
        />
      </form>

      <ErrorMessage text={error} />

      {list && list.totalCount === 0 && (
        <p>
          No student matches. Change the filters or
          the name.
        </p>
      )}

      {list && list.totalCount > 0 && (
        <>
          <StudentRows
            items={list.items}
            onOpen={onOpen}
          />
          <Pager
            list={list}
            onPage={(page) =>
              setQuery({ ...query, page })
            }
          />
        </>
      )}
    </main>
  );
}

function StudentRows({ items, onOpen }) {
  return (
    <table className="students">
      <thead>
        <tr>
          <th scope="col">Roll number</th>
          <th scope="col">Name</th>
          <th scope="col" className="wide-only">
            Group
          </th>
          <th scope="col" className="wide-only">
            City
          </th>
          <th scope="col" className="number">
            Total
          </th>
          <th scope="col">Result</th>
        </tr>
      </thead>
      <tbody>
        {items.map((item) => (
          <tr key={item.rollNumber}>
            <td>{item.rollNumber}</td>
            <td>
              <button
                type="button"
                className="link"
                onClick={() =>
                  onOpen(item.rollNumber)
                }
              >
                {item.name}
              </button>
            </td>
            <td className="wide-only">
              {item.studyGroup}
            </td>
            <td className="wide-only">{item.city}</td>
            <td className="number">{item.total}</td>
            <td>
              <span
                className={
                  item.passed ? "pass" : "fail"
                }
              >
                {item.passed ? "Pass" : "Fail"}
              </span>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

function Pager({ list, onPage }) {
  const lastPage = Math.max(
    1,
    Math.ceil(list.totalCount / list.pageSize)
  );

  return (
    <div className="pager">
      <button
        type="button"
        className="secondary"
        disabled={list.page <= 1}
        onClick={() => onPage(list.page - 1)}
      >
        Previous
      </button>
      <span>
        Page {list.page} of {lastPage}, total{" "}
        {list.totalCount} students
      </span>
      <button
        type="button"
        className="secondary"
        disabled={list.page >= lastPage}
        onClick={() => onPage(list.page + 1)}
      >
        Next
      </button>
    </div>
  );
}

function Choice({
  label,
  value,
  options,
  onChange,
}) {
  return (
    <label className="field">
      <span>{label}</span>
      <select
        value={value}
        onChange={(event) =>
          onChange(event.target.value)
        }
      >
        {options.map(([code, name]) => (
          <option key={code} value={code}>
            {name}
          </option>
        ))}
      </select>
    </label>
  );
}
