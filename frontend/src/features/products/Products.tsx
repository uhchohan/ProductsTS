import type { Product, Editor, ProductInput } from "../../types";
import React, { useState } from "react";
import { Package, Search, Plus, Pencil, Trash2, X } from "lucide-react";
import { useProducts } from "../../hooks/useProducts";
const money = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});
import { request } from "../../services/api";
export default function Products({ admin }: { admin: boolean }) {
  const { rows, error, loading, load } = useProducts();
  const [query, search] = useState(""),
    [item, edit] = useState<Editor<Product> | null>(null),
    [problem, fail] = useState(""),
    [busy, wait] = useState(false);
  const list = rows.filter((p) =>
    (p.name + " " + p.sku).toLowerCase().includes(query.toLowerCase()),
  );
  function close() {
    fail("");
    edit(null);
  }
  async function submit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    if (!item) return;
    wait(true);
    const input = Object.fromEntries(new FormData(e.currentTarget));
    try {
      await request(
        "products" + (item.id ? "/" + item.id : ""),
        item.remove ? "DELETE" : item.id ? "PUT" : "POST",
        item.remove
          ? null
          : ({
              name: String(input.name),
              sku: String(input.sku),
              price: Number(input.price),
              stock: Number(input.stock),
            } satisfies ProductInput),
      );
      close();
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
      <small>INVENTORY</small>
      <div className="row">
        <h2>Products</h2>
        {admin && (
          <button onClick={() => edit({})}>
            <Plus />
            Add product
          </button>
        )}
      </div>
      {error ? (
        <footer role="alert">{error}</footer>
      ) : loading ? (
        <p>Loading inventory…</p>
      ) : (
        <>
          <div className="stats">
            {[
              ["Products", rows.length],
              ["Units in stock", rows.reduce((s, p) => s + p.stock, 0)],
              [
                "Retail value",
                money.format(rows.reduce((s, p) => s + p.stock * p.price, 0)),
              ],
            ].map(([key, value]) => (
              <div className="card" key={key}>
                {key}
                <h2>{value}</h2>
              </div>
            ))}
          </div>
          <label className="row">
            <Search />
            <input
              type="search"
              placeholder="Search by product name or SKU"
              aria-label="Search products"
              value={query}
              onChange={(e) => search(e.target.value)}
            />
          </label>
          <div className="card catalog">
            {list.length ? (
              <table>
                <thead>
                  <tr>
                    <th>Product</th>
                    <th>Unit price1</th>
                    <th>Stock</th>
                    {admin && <th>Actions</th>}
                  </tr>
                </thead>
                <tbody>
                  {list.map((p) => (
                    <tr key={p.id}>
                      <td>
                        <Package /> {p.name}
                        <small>{p.sku}</small>
                      </td>
                      <td>{money.format(p.price)}</td>
                      <td>
                        <span
                          style={
                            !p.stock
                              ? { background: "#ffe6df", color: "#993321" }
                              : {}
                          }
                        >
                          {p.stock || "Sold out"}
                        </span>
                      </td>
                      {admin && (
                        <td>
                          <button
                            className="link"
                            aria-label={"Edit " + p.name}
                            onClick={() => edit(p)}
                          >
                            <Pencil />
                          </button>
                          <button
                            className="link"
                            aria-label={"Delete " + p.name}
                            onClick={() => edit({ ...p, remove: true })}
                          >
                            <Trash2 />
                          </button>
                        </td>
                      )}
                    </tr>
                  ))}
                </tbody>
              </table>
            ) : (
              <center>
                <Package />
                <h3>
                  {rows.length ? "No matching products" : "No products yet"}
                </h3>
                {rows.length
                  ? "Try a different name or SKU."
                  : admin
                    ? "Add your first product to start tracking stock."
                    : "Products will appear here once added."}
              </center>
            )}
          </div>
        </>
      )}
      {item && (
        <dialog
          ref={(d) => {
            if (d && !d.open) d.showModal();
          }}
          onCancel={close}
        >
          <form onSubmit={submit}>
            <button
              type="button"
              className="link"
              style={{ float: "right" }}
              onClick={close}
              aria-label="Close"
            >
              <X />
            </button>
            <h2>
              {item.remove
                ? "Delete product?"
                : item.id
                  ? "Edit product"
                  : "Add product"}
            </h2>
            {item.remove ? (
              <p>
                Permanently remove {item.name} ({item.sku})?
              </p>
            ) : (
              <>
                <label>
                  Product name
                  <input
                    required
                    maxLength={100}
                    name="name"
                    defaultValue={item.name}
                  />
                </label>
                <label>
                  SKU
                  <input
                    required
                    pattern="[A-Za-z0-9_\-]+"
                    maxLength={32}
                    name="sku"
                    defaultValue={item.sku}
                  />
                </label>
                <label>
                  Unit price (USD)
                  <input
                    required
                    type="number"
                    min="0"
                    max="9999999999.99"
                    step="0.01"
                    name="price"
                    defaultValue={item.price}
                  />
                </label>
                <label>
                  Units in stock
                  <input
                    required
                    type="number"
                    min="0"
                    max="2147483647"
                    name="stock"
                    defaultValue={item.stock}
                  />
                </label>
              </>
            )}
            <footer role="alert">{problem}</footer>
            <button disabled={busy}>
              {item.remove ? "Delete permanently" : "Save product"}
            </button>
          </form>
        </dialog>
      )}
    </>
  );
}
