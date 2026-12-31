import React from "react";
import { it, expect, vi, afterEach } from "vitest";
import {
  render,
  screen,
  fireEvent,
  cleanup,
  waitFor,
} from "@testing-library/react";
import Products from "../features/products/Products";
import { request } from "../services/api";
vi.mock("../services/api", () => ({ request: vi.fn() }));
afterEach(() => {
  cleanup();
  vi.resetAllMocks();
});
const pen = { id: "1", name: "Pen", sku: "P1", price: 2.5, stock: 4 };
it("filters products and hides member write controls", async () => {
  vi.mocked(request).mockResolvedValue([pen]);
  render(<Products admin={false} />);
  await screen.findByText("P1");
  expect(screen.queryByText("Add product")).toBeNull();
  fireEvent.change(screen.getByRole("searchbox"), {
    target: { value: "book" },
  });
  expect(screen.getByText("No matching products")).toBeTruthy();
});
it("edits stock through the API", async () => {
  HTMLDialogElement.prototype.showModal = function () {
    this.open = true;
  };
  vi.mocked(request).mockResolvedValue([pen]);
  render(<Products admin />);
  fireEvent.click(await screen.findByLabelText("Edit Pen"));
  fireEvent.change(screen.getByLabelText("Units in stock"), {
    target: { value: "8" },
  });
  fireEvent.click(screen.getByText("Save product"));
  await waitFor(() =>
    expect(request).toHaveBeenCalledWith("products/1", "PUT", {
      name: "Pen",
      sku: "P1",
      price: 2.5,
      stock: 8,
    }),
  );
});
