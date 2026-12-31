import React, { useState, useEffect, useContext, createContext } from "react";
import { Routes, Route, NavLink, Navigate } from "react-router-dom";
import {
  Waves,
  Users,
  LayoutDashboard,
  LogOut,
  ArrowRight,
  Plus,
  Search,
  Pencil,
  Trash2,
  X,
  ShieldCheck,
} from "lucide-react";
import { request, connect, refresh, session } from "../services/api";
import { Auth } from "../context/Auth";
import Products from "../features/products/Products";
import Directory from "../pages/Directory";
import { Brand } from "../components/Fields";
import useUsers from "../hooks/useUsers";
import { Package } from "lucide-react";
export default function Workspace() {
  const me = useContext(Auth)!,
    admin = me.role === "Admin",
    data = useUsers(admin);
  return (
    <>
      <header>
        <Brand />
        <NavLink to="/">
          <Package />
          Products
        </NavLink>
        <NavLink to="/dashboard">
          <LayoutDashboard />
          Dashboard
        </NavLink>
        {admin && (
          <NavLink to="/users">
            <Users />
            Users
          </NavLink>
        )}
        <button
          className="link"
          title="Sign out"
          onClick={async () => {
            try {
              await request("auth/logout", "POST");
            } finally {
              session(null);
            }
          }}
        >
          <LogOut />
          Sign out
        </button>
      </header>
      <main>
        <footer>{data.error}</footer>
        <Routes>
          <Route path="/" element={<Products admin={admin} />} />
          <Route
            path="/dashboard"
            element={
              <>
                <small>OVERVIEW</small>
                <h2>Hello, {me.name}</h2>
                <div className="card">
                  <ShieldCheck /> {me.role} account<p>{me.email}</p>
                </div>
                {admin && (
                  <div className="card">
                    <h2>{data.rows.length} users</h2>
                    <p>
                      {data.rows.filter((x) => x.role === "Admin").length}{" "}
                      administrators
                    </p>
                    <NavLink to="/users">
                      Manage users <ArrowRight />
                    </NavLink>
                  </div>
                )}
              </>
            }
          />
          {admin && <Route path="/users" element={<Directory {...data} />} />}
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
    </>
  );
}
