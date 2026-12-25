import { defineConfig } from "vite";

export default defineConfig({
  clearScreen: false,
  server: {
    // The same port as in server/ViteDevServer.cs.
    port: 5251,
    strictPort: true,
    proxy: {
      // Send the Reveal requests to the ASP.NET Core server.
      "^/([Dd]ashboard|[Tt]ools)": {
        target: "http://localhost:5250",
        changeOrigin: true,
      },
    },
  },
});
