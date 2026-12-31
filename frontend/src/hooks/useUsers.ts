import { useEffect, useState } from "react";
import { request } from "../services/api";
import type { User } from "../types";
export default function useUsers(admin: boolean) {
  const [rows, set] = useState<User[]>([]),
    [error, fail] = useState("");
  async function load() {
    try {
      set(await request<User[]>("users"));
      fail("");
    } catch (e) {
      fail(e instanceof Error ? e.message : "Request failed");
    }
  }
  useEffect(() => {
    if (admin) load();
  }, [admin]);
  return { rows, load, error };
}
