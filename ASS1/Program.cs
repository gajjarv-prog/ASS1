using System;

namespace SchoolCourses
{
	class Program
	{
		static void Main(string[] args)
		{
			// ---------------------------------------------
			// Create object for DaytimeCourse
			// ---------------------------------------------
			DaytimeCourse daytime = new DaytimeCourse();

			// Assign values to daytime course object
			daytime.CourseName = "Programming Fundamentals";
			daytime.CourseCode = "CMSK0200";
			daytime.Description = "Introduction to C# programming";
			daytime.InstructorName = "Dean Smith";
			daytime.NumberOfStudents = 25;
			daytime.SectionNumber = 1000787;
			daytime.BlockNumber = "B12A";
			daytime.CertificateID = "PP100-Y2";

			// Display daytime course information
			Console.WriteLine("----- Daytime Course -----");
			Console.WriteLine("Course Name: " + daytime.CourseName);
			Console.WriteLine("Course Code: " + daytime.CourseCode);
			Console.WriteLine("Description: " + daytime.Description);
			Console.WriteLine("Instructor Name: " + daytime.InstructorName);
			Console.WriteLine("Number Of Students: " + daytime.NumberOfStudents);
			Console.WriteLine("Section Number: " + daytime.SectionNumber);
			Console.WriteLine("Block Number: " + daytime.BlockNumber);
			Console.WriteLine("Certificate ID: " + daytime.CertificateID);
			Console.WriteLine("Course Type: " + daytime.CourseType());

			Console.WriteLine();

			// ---------------------------------------------
			// Create object for EveningCourse
			// ---------------------------------------------
			EveningCourse evening = new EveningCourse();

			// Assign values to evening course object
			evening.CourseName = "Web Development";
			evening.CourseCode = "CMSK0300";
			evening.Description = "Learn HTML, CSS, and JavaScript";
			evening.InstructorName = "Alan Zhang";
			evening.NumberOfStudents = 18;
			evening.ContractorID = "CVEN-9982";
			evening.ContractEndDate = new DateTime(2026, 12, 31);

			// Display evening course information
			Console.WriteLine("----- Evening Course -----");
			Console.WriteLine("Course Name: " + evening.CourseName);
			Console.WriteLine("Course Code: " + evening.CourseCode);
			Console.WriteLine("Description: " + evening.Description);
			Console.WriteLine("Instructor Name: " + evening.InstructorName);
			Console.WriteLine("Number Of Students: " + evening.NumberOfStudents);
			Console.WriteLine("Contractor ID: " + evening.ContractorID);
			Console.WriteLine("Contract End Date: " + evening.ContractEndDate.ToShortDateString());
			Console.WriteLine("Course Type: " + evening.CourseType());

			// Pause console screen
			Console.ReadLine();
		}
	}
}