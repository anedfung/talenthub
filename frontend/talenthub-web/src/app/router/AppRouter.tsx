import {
  BrowserRouter,
  Navigate,
  Route,
  Routes
} from "react-router-dom";

import { AppLayout } from "../layouts/AppLayout";

//
// AUTO-GENERATED IMPORTS START
import { SkillPage } from "../../features/skills/SkillPage";
import { OrgJobPage } from "../../features/orgJobs/OrgJobPage";
import { OrgEmployeePage } from "../../features/orgEmployees/OrgEmployeePage";
import { OrgDepartmentPage } from "../../features/orgDepartments/OrgDepartmentPage";








//
import { CoursePage } from "../../features/courses/CoursePage";
//
// AUTO-GENERATED IMPORTS END
//

export function AppRouter() {
  return (
    <BrowserRouter>
      <AppLayout>
        <Routes>
          <Route path="/" element={<Navigate to="/courses" replace />} />

          {/* AUTO-GENERATED ROUTES START */}

          <Route path="/courses" element={<CoursePage />} />

          <Route path="/orgDepartments" element={<OrgDepartmentPage />} />

          <Route path="/orgEmployees" element={<OrgEmployeePage />} />

          <Route path="/orgJobs" element={<OrgJobPage />} />

          <Route path="/skills" element={<SkillPage />} />

          {/* AUTO-GENERATED ROUTES END */}
        </Routes>
      </AppLayout>
    </BrowserRouter>
  );
}