export default function StudentDetails({ student }) {
  const attendance =
    student.attendance.toFixed(1) + "%";

  return (
    <section className="details">
      <h2>{student.name}</h2>
      <p className="group">
        {student.studyGroup} group
      </p>

      <div className="attendance">
        <p>
          Attendance <strong>{attendance}</strong>
        </p>
        <div className="bar" aria-hidden="true">
          <span
            className="bar-fill"
            style={{ width: attendance }}
          />
        </div>
      </div>

      <div className="total">
        <p>
          <strong>{student.total}</strong>
          <span>out of {student.maxTotal}</span>
        </p>
        <p
          className={
            student.passed
              ? "stamp stamp-pass"
              : "stamp stamp-fail"
          }
        >
          {student.passed ? "Pass" : "Fail"}
        </p>
      </div>

      <dl>
        <div>
          <dt>Roll number</dt>
          <dd>{student.rollNumber}</dd>
        </div>
        <div>
          <dt>Standard</dt>
          <dd>{student.standard}</dd>
        </div>
        <div>
          <dt>Age</dt>
          <dd>{student.age}</dd>
        </div>
        <div>
          <dt>Blood group</dt>
          <dd>{student.bloodGroup}</dd>
        </div>
        <div>
          <dt>City</dt>
          <dd>{student.city}</dd>
        </div>
        <div className="wide">
          <dt>School</dt>
          <dd>{student.school}</dd>
        </div>
      </dl>
    </section>
  );
}
