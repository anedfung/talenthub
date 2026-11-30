import ReactDOM from "react-dom/client";

import "primereact/resources/themes/lara-light-blue/theme.css";
import "primereact/resources/primereact.min.css";
import "primeicons/primeicons.css";

import App from "./App";
import { QueryProvider } from "./app/providers/QueryProvider";

ReactDOM.createRoot(
  document.getElementById("root")!
).render(
  <QueryProvider>
    <App />
  </QueryProvider>
);