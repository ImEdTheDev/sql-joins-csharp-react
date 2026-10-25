import { useEffect, useState } from "react";

// Video 4: one user from GET /api/users/{id}. Check the status first, then read the JSON:
// 200 → the user and their purchases (Sophia's empty list is real), 404 → "User not found".
export default function UserDetail() {
  const [id, setId] = useState(2);
  const [state, setState] = useState({ status: "loading" });

  useEffect(() => {
    const controller = new AbortController();
    setState({ status: "loading" });

    fetch(`/api/users/${id}`, { signal: controller.signal })
      .then(async (res) => {
        if (res.status === 404) return setState({ status: "not-found" });
        if (!res.ok) throw new Error(`HTTP ${res.status}`);
        setState({ status: "ok", user: await res.json() });
      })
      .catch((err) => {
        if (err.name !== "AbortError") setState({ status: "error", message: err.message });
      });

    return () => controller.abort();
  }, [id]);

  return (
    <section>
      <h2>GET /api/users/{id}</h2>
      <p>
        {[2, 3, 99].map((n) => (
          <button key={n} onClick={() => setId(n)} disabled={n === id}>
            User {n}
          </button>
        ))}
      </p>
      {state.status === "loading" && <p>Loading…</p>}
      {state.status === "not-found" && <p className="count">User not found (404)</p>}
      {state.status === "error" && <p className="count">{state.message}</p>}
      {state.status === "ok" && (
        <>
          <p className="count">
            {state.user.name}: {state.user.purchases.length}{" "}
            {state.user.purchases.length === 1 ? "purchase" : "purchases"}
          </p>
          <ul>
            {state.user.purchases.map((p) => (
              <li key={p.id}>
                {p.product} · ${p.amount}
              </li>
            ))}
          </ul>
        </>
      )}
    </section>
  );
}
