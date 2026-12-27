import { describe, it, expect } from "vitest";
import { render } from "@testing-library/react";
import Home from "./page";

describe("Home page", () => {
  it("renders the heading Nagradne igre", () => {
    const { getByRole } = render(<Home />);
    expect(getByRole("heading", { name: "Nagradne igre" })).toBeDefined();
  });
});
