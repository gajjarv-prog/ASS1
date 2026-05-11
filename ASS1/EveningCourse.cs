using System;

namespace SchoolCourses
{
	// -------------------------------------------------
	// Derived Class: EveningCourse
	// Inherits from Course class
	// -------------------------------------------------
	class EveningCourse : Course
	{
		// Property for contractor ID
		public string ContractorID { get; set; }

		// Property for contract end date
		public DateTime ContractEndDate { get; set; }

		// Override the CourseType method
		// Returns "Evening"
		public override string CourseType()
		{
			return "Evening";
		}
	}
}