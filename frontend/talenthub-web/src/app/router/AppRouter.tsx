import {
  BrowserRouter,
  Navigate,
  Route,
  Routes
} from "react-router-dom";

import { AppLayout } from "../layouts/AppLayout";
import { CoursePage } from "../../features/courses2/CoursePage";

export function AppRouter() {
  return (
    <BrowserRouter>
      <AppLayout>
        <Routes>
          <Route
            path="/"
            element={
              <Navigate
                to="/courses"
                replace
              />
            }
          />

          <Route
            path="/courses"
            element={<CoursePage />}
          />
        </Routes>
      </AppLayout>
    </BrowserRouter>
  );
}