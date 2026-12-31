import type { Session, User } from "../types";
type Notify = (user: User | null) => void;
let token: string | undefined,
  pending: Promise<void> | null | undefined,
  notify: Notify = () => {};
export function connect(fn: Notify) {
  notify = fn;
}
export function session(data: Session | null) {
  token = data?.token;
  notify(data?.user ?? null);
}
export function refresh() {
  return (pending ??= request<Session>("auth/refresh", "POST", null, false)
    .then(session)
    .catch(() => session(null))
    .finally(() => (pending = null)));
}
export async function request<T = void>(
  path: string,
  method: "GET" | "PUT" | "POST" | "DELETE" = "GET",
  body?: unknown,
  retry = true,
): Promise<T> {
  const res = await fetch("/api/" + path, {
    method,
    headers: {
      "Content-Type": "application/json",
      "X-Harbor": "1",
      ...(token && { Authorization: "Bearer " + token }),
    },
    body: body ? JSON.stringify(body) : undefined,
  });
  if (res.status === 401 && retry && token) {
    await refresh();
    if (token) return request<T>(path, method, body, false);
  }
  if (!res.ok) {
    const data = await res.json().catch(() => ({}));
    throw Error(
      data.detail ||
        (res.status === 401
          ? "Check your email and password."
          : data.title || "Request failed."),
    );
  }
  return res.status === 204 ? (undefined as T) : res.json();
}
