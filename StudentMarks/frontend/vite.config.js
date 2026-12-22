import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // Visual Studio opens this exact port, so stop
    // with an error if it is busy.
    strictPort: true,
    // The browser calls /api on this port and Vite
    // passes it to the C# API, so no CORS is needed.
    proxy: {
      "/api": "http://localhost:5080",
    },
  },
});
