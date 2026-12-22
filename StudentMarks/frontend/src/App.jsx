import { useEffect, useState } from "react";
import { getCurrentUser, logout } from "./api.js";
import LoginForm from "./components/LoginForm.jsx";
import MarksPage from "./components/MarksPage.jsx";

// App decides what to show:
// not logged in -> LoginForm
// logged in     -> MarksPage
export default function App() {
  const [checking, setChecking] = useState(true);
  const [user, setUser] = useState(null);
  const [message, setMessage] = useState("");

  // Runs once when the page opens.
  useEffect(() => {
    async function checkLogin() {
      try {
        setUser(await getCurrentUser());
      } catch (err) {
        setMessage(err.message);
      } finally {
        setChecking(false);
      }
    }

    checkLogin();
  }, []);

  function handleLogin(loggedInUser) {
    setMessage("");
    setUser(loggedInUser);
  }

  async function handleLogout() {
    try {
      await logout();
      setUser(null);
    } catch (err) {
      window.alert("Not logged out. " + err.message);
    }
  }

  function handleSessionEnd(text) {
    setMessage(text);
    setUser(null);
  }

  if (checking) {
    return null;
  }

  if (!user) {
    return (
      <LoginForm
        message={message}
        onLogin={handleLogin}
      />
    );
  }

  return (
    <MarksPage
      user={user}
      onLogout={handleLogout}
      onSessionEnd={handleSessionEnd}
    />
  );
}
