// role="alert": a screen reader reads it aloud.
export default function ErrorMessage({ text }) {
  if (!text) {
    return null;
  }

  return (
    <p className="error" role="alert">
      {text}
    </p>
  );
}
