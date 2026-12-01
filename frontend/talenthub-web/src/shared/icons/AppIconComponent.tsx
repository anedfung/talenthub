import { AppIcon } from "./AppIcon";
import type { AppIconType } from "./AppIcon";

interface AppIconComponentProps {
  icon: AppIconType;
}

export function AppIconComponent({
  icon
}: AppIconComponentProps) {
  const className = (() => {
    switch (icon) {
      case AppIcon.Courses:
        return "pi pi-book";

      case AppIcon.Skills:
        return "pi pi-star";

      case AppIcon.Employees:
        return "pi pi-users";

      case AppIcon.Departments:
        return "pi pi-sitemap";

      case AppIcon.Jobs:
        return "pi pi-briefcase";

      case AppIcon.Create:
        return "pi pi-plus";

      case AppIcon.Edit:
        return "pi pi-pencil";

      case AppIcon.Delete:
        return "pi pi-trash";

      case AppIcon.Save:
        return "pi-plus";

      case AppIcon.Cancel:
        return "pi-times";

      default:
        return "pi pi-circle";

    }
  })();

  return <i className={className} />;
}