import { Menu } from "primereact/menu";
import { useNavigate } from "react-router-dom";

import { AppIcon } from "../../shared/icons/AppIcon";
import { AppIconComponent } from "../../shared/icons/AppIconComponent";

export function SidebarMenu() {
  const navigate = useNavigate();

  const items = [
    {
      label: "Organization",
      items: [
        {
          label: "Departments",
          icon: (
            <AppIconComponent
              icon={AppIcon.Departments}
            />
          ),
          command: () => navigate("/orgDepartments")
        },
        {
          label: "Jobs",
          icon: (
            <AppIconComponent
              icon={AppIcon.Jobs}
            />
          ),
          command: () => navigate("/orgJobs")
        },
        {
          label: "Employees",
          icon: (
            <AppIconComponent
              icon={AppIcon.Employees}
            />
          ),
          command: () => navigate("/orgEmployees")
        }
      ]
    },
    {
      label: "Learning",
      items: [
        {
          label: "Courses",
          icon: (
            <AppIconComponent
              icon={AppIcon.Courses}
            />
          ),
          command: () => navigate("/courses")
        },
        {
          label: "Skills",
          icon: (
            <AppIconComponent
              icon={AppIcon.Skills}
            />
          ),
          command: () => navigate("/skills")
        }
      ]
    }
  ];

  return (
    <aside
      style={{
        width: "280px",
        backgroundColor: "#ffffff",
        borderRight: "1px solid #e5e7eb",
        padding: "1rem"
      }}
    >
      <div
        style={{
          fontSize: "1.5rem",
          fontWeight: 700,
          marginBottom: "2rem"
        }}
      >
        TalentHub
      </div>

      <Menu model={items} />
    </aside>
  );
}