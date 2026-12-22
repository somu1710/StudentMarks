import { useState } from "react";

export default function SearchForm({
  loading,
  onSearch,
}) {
  const [rollNumber, setRollNumber] = useState("");

  function handleChange(event) {
    // Keep digits only.
    const digits =
      event.target.value.replace(/\D/g, "");

    setRollNumber(digits.slice(0, 4));
  }

  function handleSubmit(event) {
    event.preventDefault();
    onSearch(rollNumber);
  }

  const ready = rollNumber.length === 4;

  return (
    <form onSubmit={handleSubmit}>
      <label htmlFor="roll">Roll number</label>

      <div className="search-row">
        <div className="roll-frame">
          <input
            id="roll"
            className="roll-input"
            value={rollNumber}
            onChange={handleChange}
            inputMode="numeric"
            autoComplete="off"
            autoFocus
            aria-describedby="roll-hint"
          />
        </div>

        <button
          type="submit"
          className="chalk-button"
          disabled={!ready || loading}
        >
          {loading ? "Loading" : "View result"}
        </button>
      </div>

      <p id="roll-hint" className="hint">
        Sample students are 1001 to 1020.
      </p>
    </form>
  );
}
