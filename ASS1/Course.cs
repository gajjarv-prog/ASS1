using System;

namespace SchoolCourses
{
	// -------------------------------------------------
	// Base Class: Course
	// This class contains common properties
	// shared by all courses
	// -------------------------------------------------
	class Course
	{
		// Property for course name
		public string CourseName { get; set; }

		// Property for course code
		public string CourseCode { get; set; }

		// Property for course description
		public string Description { get; set; }

		// Property for instructor name
		public string InstructorName { get; set; }

		// Property for number of students
		public int NumberOfStudents { get; set; }

		// Virtual method that returns the course type
		// This can be overridden in derived classes
		public virtual string CourseType()
		{
			return "Base Course";
		}
	}
}