import React from "react";
import { it, expect, vi } from "vitest";
import { render, screen, fireEvent } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import App from "../App";
it("protects the directory and offers member registration", async () => {
  vi.stubGlobal(
    "fetch",
    vi.fn().mockResolvedValue(new Response(null, { status: 401 })),
  );
  render(
    <MemoryRouter initialEntries={["/users"]}>
      <App />
    </MemoryRouter>,
  );
  fireEvent.click(await screen.findByText("Create account"));
  expect(
    screen.getByLabelText<HTMLInputElement>("Full name").checkValidity(),
  ).toBe(false);
  expect(screen.queryByText("Add user")).toBeNull();
  expect(fetch).toHaveBeenCalledWith("/api/auth/refresh", expect.anything());
});
