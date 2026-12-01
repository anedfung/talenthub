import type { PropsWithChildren } from "react";

import { SidebarMenu } from "./SidebarMenu";

export function AppLayout({
  children
}: PropsWithChildren) {
  return (
    <div
      style={{
        display: "flex",
        minHeight: "100vh",
        backgroundColor: "#f5f5f5"
      }}
    >
      <SidebarMenu />

      <main
        style={{
          flex: 1,
          padding: "1.5rem",
          overflow: "auto"
        }}
      >
        {children}
      </main>
    </div>
  );
}