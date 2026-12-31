import { useState, useContext } from "react";
import { Plus, Search, Pencil, Trash2, X } from "lucide-react";
import { request } from "../services/api";
import type { User, Editor } from "../types";
import { Auth } from "../context/Auth";
import { Fields } from "../components/Fields";
export default function Directory({
  rows,
  load,
}: {
  rows: User[];
  load: () => Promise<void>;
}) {
  const me = useContext(Auth)!,
    [q, search] = useState(""),
    [edit, show] = useState<Editor<User> | null>(null),
    [error, fail] = useState(""),
    [busy, wait] = useState(false);
  const list = rows.filter((x) =>
    [x.name, x.email, x.role].join(" ").toLowerCase().includes(q.toLowerCase()),
  );
  async function save(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    if (!edit) return;
    wait(true);
    try {
      await request(
        "users" + (edit.id ? "/" + edit.id : ""),
        edit.remove ? "DELETE" : edit.id ? "PUT" : "POST",
        edit.remove ? null : Object.fromEntries(new FormData(e.currentTarget)),
      );
      show(null);
      search("");
      await load();
    } catch (e) {
      fail(e instanceof Error ? e.message : "Request failed");
    } finally {
      wait(false);
    }
  }
  return (
    <>
      <small>WORKSPACE</small>
      <div className="row">
        <h2>Users ({rows.length})</h2>
        <button onClick={() => show({})}>
          <Plus />
          Add user
        </button>
      </div>
      <label className="row">
        <Search />
        <input
          aria-label="Search users"
          placeholder="Search by name, email or role"
          value={q}
          onChange={(e) => search(e.target.value)}
        />
      </label>
      <div className="card">
        {list.map((x) => (
          <div className="row person" key={x.id}>
            <b>{x.name[0]}</b>
            <div>
              {x.name}
              {me.id === x.id ? " (you)" : ""}
              <small>{x.email}</small>
            </div>
            <span>{x.role}</span>
            {me.id !== x.id && (
              <>
                <button
                  className="link"
                  title="Edit user"
                  onClick={() => show(x)}
                >
                  <Pencil />
                </button>
                <button
                  className="link"
                  title="Delete user"
                  onClick={() => show({ ...x, remove: true })}
                >
                  <Trash2 />
                </button>
              </>
            )}
          </div>
        ))}
        {!list.length && "No matching users"}
      </div>
      {edit && (
        <dialog
          ref={(d) => {
            if (d && !d.open) d.showModal();
          }}
          onCancel={() => {
            show(null);
            fail("");
          }}
        >
          <form onSubmit={save}>
            <button
              style={{ float: "right" }}
              type="button"
              className="link"
              aria-label="Close"
              onClick={() => {
                show(null);
                fail("");
              }}
            >
              <X />
            </button>
            <h2>
              {edit.remove
                ? "Delete user?"
                : edit.id
                  ? "Edit user"
                  : "Add user"}
            </h2>
            {edit.remove ? (
              <p>
                Permanently delete {edit.name} ({edit.email})?
              </p>
            ) : (
              <Fields admin user={edit} />
            )}
            <footer>{error}</footer>
            <button
              disabled={busy}
              style={edit.remove ? { background: "#b63232" } : {}}
            >
              {edit.remove ? "Delete user" : "Save user"}
            </button>
          </form>
        </dialog>
      )}
    </>
  );
}
