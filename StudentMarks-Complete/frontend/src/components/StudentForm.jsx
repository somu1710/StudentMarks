import { useState } from "react";
import {
  createStudent,
  updateStudent,
} from "../api.js";
import { useAction } from "../useAction.js";
import ErrorMessage from "./ErrorMessage.jsx";

const BLOOD_GROUPS = [
  "A+", "A-", "B+", "B-",
  "AB+", "AB-", "O+", "O-",
];

const COMMON_SUBJECTS = [
  { code: "tamil", name: "Tamil" },
  { code: "english", name: "English" },
  { code: "maths", name: "Maths" },
  { code: "physics", name: "Physics" },
  { code: "chemistry", name: "Chemistry" },
];

const BIOLOGY = {
  code: "biology",
  name: "Biology",
};

const COMPUTER = {
  code: "computerScience",
  name: "Computer Science",
};

const EMPTY = {
  rollNumber: "",
  name: "",
  age: "",
  city: "",
  bloodGroup: "",
  attendance: "",
  studyGroup: "Computer Maths",
};

// One form for two jobs:
// student is null -> add a new student
// student exists  -> edit the details
export default function StudentForm({
  student,
  onSaved,
  onCancel,
}) {
  const isNew = !student;

  const [values, setValues] = useState(
    student || EMPTY
  );
  const [marks, setMarks] = useState({});
  const { busy, error, run } = useAction();

  const subjects = [
    ...COMMON_SUBJECTS,
    values.studyGroup === "Maths Biology"
      ? BIOLOGY
      : COMPUTER,
  ];

  function change(event) {
    setValues({
      ...values,
      [event.target.name]: event.target.value,
    });
  }

  async function handleSubmit(event) {
    event.preventDefault();

    const details = {
      name: values.name,
      age: Number(values.age),
      city: values.city,
      bloodGroup: values.bloodGroup,
      attendance: Number(values.attendance),
    };

    await run(async () => {
      if (!isNew) {
        onSaved(
          await updateStudent(
            student.rollNumber,
            details
          )
        );
        return;
      }

      // Send only the subjects of this group.
      const sentMarks = {};

      for (const subject of subjects) {
        sentMarks[subject.code] = Number(
          marks[subject.code]
        );
      }

      onSaved(
        await createStudent({
          ...details,
          rollNumber: Number(values.rollNumber),
          studyGroup: values.studyGroup,
          marks: sentMarks,
        })
      );
    });
  }

  return (
    <form
      className="student-form"
      onSubmit={handleSubmit}
    >
      <h2>
        {isNew
          ? "Add student"
          : "Edit " + student.name}
      </h2>

      <div className="fields">
        {isNew && (
          <>
            <Field label="Roll number">
              <input
                name="rollNumber"
                type="number"
                min="1001"
                max="9999"
                value={values.rollNumber}
                onChange={change}
                required
                autoFocus
              />
            </Field>

            <Field label="Group">
              <select
                name="studyGroup"
                value={values.studyGroup}
                onChange={change}
              >
                <option>Computer Maths</option>
                <option>Maths Biology</option>
              </select>
            </Field>
          </>
        )}

        <Field label="Name">
          <input
            name="name"
            maxLength={100}
            value={values.name}
            onChange={change}
            required
          />
        </Field>

        <Field label="City">
          <input
            name="city"
            maxLength={50}
            value={values.city}
            onChange={change}
            required
          />
        </Field>

        <Field label="Age">
          <input
            name="age"
            type="number"
            min="14"
            max="25"
            value={values.age}
            onChange={change}
            required
          />
        </Field>

        <Field label="Blood group">
          <select
            name="bloodGroup"
            value={values.bloodGroup}
            onChange={change}
            required
          >
            <option value="">Choose</option>
            {BLOOD_GROUPS.map((name) => (
              <option key={name}>{name}</option>
            ))}
          </select>
        </Field>

        <Field label="Attendance (%)">
          <input
            name="attendance"
            type="number"
            min="0"
            max="100"
            step="0.1"
            value={values.attendance}
            onChange={change}
            required
          />
        </Field>
      </div>

      {isNew && (
        <>
          <h3>Marks</h3>
          <div className="fields">
            {subjects.map((subject) => (
              <Field
                key={subject.code}
                label={subject.name}
              >
                <input
                  type="number"
                  min="0"
                  max="100"
                  value={marks[subject.code] ?? ""}
                  onChange={(event) =>
                    setMarks({
                      ...marks,
                      [subject.code]:
                        event.target.value,
                    })
                  }
                  required
                />
              </Field>
            ))}
          </div>
        </>
      )}

      <ErrorMessage text={error} />

      <div className="actions">
        <button type="submit" disabled={busy}>
          {isNew ? "Add student" : "Save details"}
        </button>
        <button
          type="button"
          className="secondary"
          disabled={busy}
          onClick={onCancel}
        >
          Cancel
        </button>
      </div>
    </form>
  );
}

// "children" is the input inside the label.
function Field({ label, children }) {
  return (
    <label className="field">
      <span>{label}</span>
      {children}
    </label>
  );
}
