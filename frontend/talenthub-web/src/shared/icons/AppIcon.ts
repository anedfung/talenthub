// Source - https://stackoverflow.com/a/79762129
// Posted by Tim König, modified by community. See post 'Timeline' for change history
// Retrieved 2026-11-29, License - CC BY-SA 4.0

const AppIcon = {
  Create: "Create",
  Edit: "Edit",
  Delete: "Delete",
  Save: "Save",
  Cancel: "Cancel",
  Courses: "Courses",
  Skills: "Skills",
  Employees: "Employees",
  Departments: "Departments",
  Jobs: "Jobs",
} as const;

type AppIconType = (typeof AppIcon)[keyof typeof AppIcon];

export { AppIcon, type AppIconType };
