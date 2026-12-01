export interface CourseDto {
  id: number;
  courseName: string;
  courseDescription?: string;
  durationMinutes: number;
}

export interface CourseSaveDto {
  courseName: string;
  courseDescription?: string;
  durationMinutes: number;
}