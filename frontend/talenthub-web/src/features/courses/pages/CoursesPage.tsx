import { useState } from "react";

import { Card } from "primereact/card";

import { CrudDialog } from "../../../shared/components/crud/CrudDialog";
import { CrudTable } from "../../../shared/components/crud/CrudTable";
import { CrudToolbar } from "../../../shared/components/crud/CrudToolbar";

import { useCourses } from "../hooks/useCourses";

export function CoursesPage() {
  const [dialogVisible, setDialogVisible] =
    useState(false);

  const { listQuery } = useCourses();

  const courses = Array.isArray(listQuery.data)
    ? listQuery.data
    : [];

  return (
    <Card title="Courses">
      <CrudToolbar
        onCreate={() => setDialogVisible(true)}
      />

      <CrudTable
        value={courses}
        loading={listQuery.isLoading}
        columns={[
          {
            field: "id",
            header: "Id"
          },
          {
            field: "courseName",
            header: "Course"
          },
          {
            field: "courseDescription",
            header: "Description"
          },
          {
            field: "durationMinutes",
            header: "Minutes"
          }
        ]}
      />

      <CrudDialog
        visible={dialogVisible}
        title="Course"
        onHide={() => setDialogVisible(false)}
        onSave={() => setDialogVisible(false)}
      >
        <div>Course form goes here</div>
      </CrudDialog>
    </Card>
  );
}