using System;

namespace SchoolCourses
{
	// -------------------------------------------------
	// Derived Class: DaytimeCourse
	// Inherits from Course class
	// -------------------------------------------------
	class DaytimeCourse : Course
	{
		// Property for section number
		public int SectionNumber { get; set; }

		// Property for block number
		public string BlockNumber { get; set; }

		// Property for certificate ID
		public string CertificateID { get; set; }

		// Override the CourseType method
		// Returns "Daytime"
		public override string CourseType()
		{
			return "Daytime";
		}
	}
}