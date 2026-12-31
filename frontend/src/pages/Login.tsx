import { useState } from "react";
import { ArrowRight } from "lucide-react";
import { request, session } from "../services/api";
import type { Session } from "../types";
import { Fields, Brand } from "../components/Fields";
export default function Login() {
  const [join, set] = useState(false),
    [error, fail] = useState(""),
    [busy, wait] = useState(false);
  async function submit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    wait(true);
    fail("");
    let data = Object.fromEntries(new FormData(e.currentTarget));
    try {
      if (join) await request("auth/register", "POST", data);
      session(await request<Session>("auth/login", "POST", data));
    } catch (e) {
      fail(e instanceof Error ? e.message : "Request failed");
    } finally {
      wait(false);
    }
  }
  return (
    <section>
      <aside>
        <Brand />
        <div>
          <small>PRODUCT INVENTORY</small>
          <h1>
            Your stock,
            <br />
            in one place.
          </h1>
        </div>
        <svg
          viewBox="0 0 600 300"
          preserveAspectRatio="none"
          aria-hidden="true"
        >
          <circle cx="435" cy="105" r="66" fill="#ffbe72" />
          {Array.from({ length: 22 }, (_, i) => (
            <path
              key={i}
              d={`M-5 ${70 + i * 9} Q155 ${-30 + i * 13} 300 ${150 + i * 8} T610 ${104 + i * 10} V330 H-5Z`}
              fill="#104b53"
              stroke="#65d6bf"
              strokeWidth="1.5"
            />
          ))}
        </svg>
      </aside>
      <article>
        <form onSubmit={submit}>
          <h2>{join ? "Create account" : "Welcome back"}</h2>
          <p>
            {join
              ? "Join your workspace as a member."
              : "Sign in to your Harbor workspace."}
          </p>
          <Fields login={!join} />
          <footer role="alert">{error}</footer>
          <button disabled={busy}>
            {join ? "Create account" : "Sign in"} <ArrowRight />
          </button>
          <center>
            {join ? "Already registered?" : "New to Harbor?"}{" "}
            <button
              type="button"
              className="link"
              onClick={() => {
                set(!join);
                fail("");
              }}
            >
              {join ? "Sign in" : "Create account"}
            </button>
          </center>
        </form>
      </article>
    </section>
  );
}
