import type { User } from "../types";
import { createContext } from "react";
export const Auth = createContext<User | null | undefined>(null);
