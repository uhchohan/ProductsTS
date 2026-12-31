import type { User } from "../types";
import { Waves } from "lucide-react";
export function Brand() {
  return (
    <strong>
      <Waves /> Harbor
    </strong>
  );
}
export function Fields({
  user = {},
  login = false,
  admin = false,
}: {
  user?: Partial<User>;
  admin?: boolean;
  login?: boolean;
}) {
  return (
    <>
      {!login && (
        <label>
          Full name
          <input
            name="name"
            required
            maxLength={80}
            defaultValue={user.name}
            placeholder="Alex Morgan"
          />
        </label>
      )}
      <label>
        Email address
        <input
          name="email"
          type="email"
          required
          defaultValue={user.email}
          placeholder="alex@company.com"
        />
      </label>
      {admin && (
        <label>
          Role
          <select name="role" defaultValue={user.role}>
            <option>Member</option>
            <option>Admin</option>
          </select>
        </label>
      )}
      {!user.id && (
        <label>
          Password
          <input
            type="password"
            name="password"
            required
            minLength={10}
            placeholder="Enter password"
          />
          {!login && (
            <small>
              10+ characters with uppercase, lowercase, number and symbol
            </small>
          )}
        </label>
      )}
    </>
  );
}
