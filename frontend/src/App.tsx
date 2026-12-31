import type { User } from "./types";
import React, { useState, useEffect } from "react";
import { Auth } from "./context/Auth";
import { connect, refresh } from "./services/api";
import Login from "./pages/Login";
import Workspace from "./routes/Workspace";
import "./catalog.css";
export default function App() {
  const [user, set] = useState<User | null>();
  useEffect(() => {
    connect(set);
    refresh();
  }, []);
  return (
    <Auth.Provider value={user}>
      {user === undefined ? "Loading…" : user ? <Workspace /> : <Login />}
    </Auth.Provider>
  );
}
