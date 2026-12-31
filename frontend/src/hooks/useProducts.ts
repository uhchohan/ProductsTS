import type { Product } from "../types";
import { useState, useEffect } from "react";
import { request } from "../services/api";
export function useProducts() {
  const [rows, set] = useState<Product[]>([]),
    [error, fail] = useState(""),
    [loading, wait] = useState(true);
  async function load() {
    try {
      set(await request<Product[]>("products"));
      fail("");
    } catch (e) {
      fail(e instanceof Error ? e.message : "Request failed");
    } finally {
      wait(false);
    }
  }
  useEffect(() => {
    load();
  }, []);
  return { rows, error, loading, load };
}
