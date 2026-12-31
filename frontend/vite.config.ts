export default {
  build: { outDir: "../API/wwwroot", emptyOutDir: true },
  server: {
    proxy: { "/api": { target: "https://localhost:7292", secure: false } },
  },
};
