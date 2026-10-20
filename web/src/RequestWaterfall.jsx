import { useEffect, useState } from "react";

// Video 3: the N+1 problem over HTTP. Open the Network tab:
// 1 request for the list + 1 per card = 6 requests for 5 users.
// The fix is PurchasesDashboard.jsx: one request to /api/users/purchases.
function UserCard({ user }) {
  const [purchases, setPurchases] = useState([]);

  useEffect(() => {
    const controller = new AbortController();

    fetch(`/api/users/${user.id}/purchases`, { signal: controller.signal })
      .then((r) => r.json())
      .then(setPurchases)
      .catch((err) => {
        if (err.name !== "AbortError") console.error(err);
      });

    return () => controller.abort();
  }, [user.id]);

  return (
    <section>
      <h2>{user.name}</h2>
      <p className="count">
        {purchases.length} {purchases.length === 1 ? "purchase" : "purchases"}
      </p>
    </section>
  );
}

export default function RequestWaterfall() {
  const [users, setUsers] = useState([]);

  useEffect(() => {
    const controller = new AbortController();

    fetch("/api/users", { signal: controller.signal })
      .then((r) => r.json())
      .then(setUsers)
      .catch((err) => {
        if (err.name !== "AbortError") console.error(err);
      });

    return () => controller.abort();
  }, []);

  return (
    <main>
      <h1>Request Waterfall (1 + {users.length} requests)</h1>
      {users.map((user) => (
        <UserCard key={user.id} user={user} />
      ))}
    </main>
  );
}
