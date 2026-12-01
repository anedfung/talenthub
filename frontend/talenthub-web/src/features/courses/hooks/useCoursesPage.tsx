import { useRef, useState } from "react";

import type { Toast } from "primereact/toast";

import { useCourses } from "./useCourses";

import type { CourseDto } from "../dto/CourseDto";
import type { CourseSaveDto } from "../dto/CourseSaveDto";

export function useCoursesPage() {
  const toastRef =
    useRef<Toast>(null);

  const {
    listQuery,
    createMutation,
    updateMutation,
    deleteMutation
  } = useCourses();

  const [
    dialogVisible,
    setDialogVisible
  ] = useState(false);

  const [
    deleteDialogVisible,
    setDeleteDialogVisible
  ] = useState(false);

  const [
    selectedCourse,
    setSelectedCourse
  ] =
    useState<CourseDto | null>(
      null
    );

  const [form, setForm] =
    useState<CourseSaveDto>({
      courseName: "",
      courseDescription: "",
      durationMinutes: 0
    });

  const create = () => {
    setSelectedCourse(null);

    setForm({
      courseName: "",
      courseDescription: "",
      durationMinutes: 0
    });

    setDialogVisible(true);
  };

  const edit = (
    course: CourseDto
  ) => {
    setSelectedCourse(course);

    setForm({
      courseName:
        course.courseName,
      courseDescription:
        course.courseDescription ??
        "",
      durationMinutes:
        course.durationMinutes
    });

    setDialogVisible(true);
  };

  const remove = (
    course: CourseDto
  ) => {
    setSelectedCourse(course);
    setDeleteDialogVisible(true);
  };

  const save =
    async () => {
      if (selectedCourse) {
        await updateMutation.mutateAsync(
          {
            id: selectedCourse.id,
            data: form
          }
        );
      } else {
        await createMutation.mutateAsync(
          form
        );
      }

      setDialogVisible(false);
    };

  const confirmDelete =
    async () => {
      if (!selectedCourse) {
        return;
      }

      await deleteMutation.mutateAsync(
        selectedCourse.id
      );

      setDeleteDialogVisible(
        false
      );
    };

  return {
    toastRef,

    form,
    setForm,

    selectedCourse,

    dialogVisible,
    deleteDialogVisible,

    listQuery,

    createMutation,
    updateMutation,
    deleteMutation,

    create,
    edit,
    remove,
    save,
    confirmDelete,

    closeDialog: () =>
      setDialogVisible(false),

    closeDeleteDialog:
      () =>
        setDeleteDialogVisible(
          false
        )
  };
}
