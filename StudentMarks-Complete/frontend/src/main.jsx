import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import "@fontsource/mukta-malar/400.css";
import "@fontsource/mukta-malar/600.css";
import "@fontsource/mukta-malar/700.css";
import "./styles.css";
import "./pages.css";
import App from "./App.jsx";

const root = document.getElementById("root");

createRoot(root).render(
  <StrictMode>
    <App />
  </StrictMode>
);
