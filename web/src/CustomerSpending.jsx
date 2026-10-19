import { useEffect, useState } from "react";

// Video 2: one card per user with purchase count and total spent.
const money = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});

export default function CustomerSpending() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    async function loadSummary() {
      try {
        const response = await fetch(
          "/api/users/summary",
          { signal: controller.signal }
        );

        if (!response.ok) {
          throw new Error("Failed to load the summary");
        }

        setUsers(await response.json());
      } catch (err) {
        if (err.name !== "AbortError") {
          setError(err.message || "Something went wrong");
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadSummary();

    return () => controller.abort();
  }, []);

  if (loading) return <p>Loading summary...</p>;
  if (error) return <p role="alert">{error}</p>;

  // The API doesn't sort: the top customer comes first here.
  const sorted = users.toSorted((a, b) => b.totalSpent - a.totalSpent);

  return (
    <main>
      <h1>Customer Spending</h1>
      {sorted.map((user) => (
        <section key={user.id}>
          <h2>{user.name}</h2>
          <p className="count">
            {user.purchaseCount}{" "}
            {user.purchaseCount === 1 ? "purchase" : "purchases"}
          </p>
          <strong>{money.format(user.totalSpent)}</strong>
        </section>
      ))}
    </main>
  );
}
