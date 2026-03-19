import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: {
    host: "0.0.0.0",
    port: 5173,
    allowedHosts: ["0xcris.server.io"],
    proxy: {
      "/api": {
        target: process.env.VITE_DEV_API_PROXY || "http://localhost:5090",
        changeOrigin: true,
      },
    },
  },
});
