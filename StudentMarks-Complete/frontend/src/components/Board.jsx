import ChalkDrawings from "./ChalkDrawings.jsx";

const SCHOOL_NAME = "AVM Matriculation School";

// The blackboard at the top of every page.
// full:     the board fills the whole screen
// drawings: show the chalk drawings
export default function Board({
  full,
  drawings,
  group,
  account,
  nav,
  children,
}) {
  const className = full
    ? "board board-full"
    : "board";

  return (
    <header className={className}>
      <div className="board-top">
        <p className="school">{SCHOOL_NAME}</p>
        {account}
      </div>

      <div className="board-main">
        <div className="board-text">
          <h1>Public exam results</h1>
          <p className="standard">12th standard</p>
          {children}
        </div>

        {drawings && <ChalkDrawings group={group} />}
      </div>

      {nav}
    </header>
  );
}
