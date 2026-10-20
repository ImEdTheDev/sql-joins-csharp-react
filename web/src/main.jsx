import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import CustomerSpending from "./CustomerSpending";
import PurchasesDashboard from "./PurchasesDashboard";
import RequestWaterfall from "./RequestWaterfall";
import "./index.css";

createRoot(document.getElementById("root")).render(
  <StrictMode>
    <PurchasesDashboard /> {/* video 1 */}
    <CustomerSpending /> {/* video 2 */}
    <RequestWaterfall /> {/* video 3: what NOT to do */}
  </StrictMode>
);
