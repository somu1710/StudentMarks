import { useEffect, useState } from "react";
import {
  getCurrentUser,
  logout,
  setSessionEndHandler,
} from "./api.js";
import LoginForm from "./components/LoginForm.jsx";
import HomePage from "./components/HomePage.jsx";

// App decides what to show:
// not logged in -> LoginForm
// logged in     -> HomePage
export default function App() {
  const [checking, setChecking] = useState(true);
  const [user, setUser] = useState(null);
  const [message, setMessage] = useState("");

  // Runs once when the page opens.
  useEffect(() => {
    setSessionEndHandler((text) => {
      setMessage(text);
      setUser(null);
    });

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
    <HomePage user={user} onLogout={handleLogout} />
  );
}
