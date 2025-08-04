using ExaminationSystem.Student;
using ExaminationSystem.Subject;
using ExaminationSystem.Instructor;

namespace ExaminationSystem.Exam
{
    internal class ExamSystem
    {
        #region Attributes or Properties
        private Instructorr? instructor;
        private Studentt? student;
        private Subjectt[]? subjects;
        private int subjectCount;
        #endregion

        #region Methods
        public void Run()
        {
            CreateInstructorAndSubjects();
            ShowSubjects();
            TakeStudentAndStartExam();
        }

        private void CreateInstructorAndSubjects()
        {
            string? insName;

            do
            {
                Console.Write("Enter Instructor Name: ");
                insName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(insName))
                    Console.WriteLine("InsName cannot be empty. Please try again.");

            } while (string.IsNullOrWhiteSpace(insName));

            int insId;
            bool isInsIdParsed;

            do
            {
                Console.Write("Enter Instructor ID: ");
                isInsIdParsed = int.TryParse(Console.ReadLine(), out insId);
                if (!isInsIdParsed || insId <= 0)
                {
                    Console.WriteLine($"Enter Correct Number for Instructor ID ");
                }

            } while (!isInsIdParsed || insId <= 0);

            instructor = new Instructorr(insId, insName);


            bool isSubjectCountParsed;

            do
            {
                Console.Write("How many subjects to create? ");
                isSubjectCountParsed = int.TryParse(Console.ReadLine(), out subjectCount);
                if (!isSubjectCountParsed || subjectCount <= 0)
                {
                    Console.WriteLine($"Enter Correct Number for Number of Subjects ");
                }
            } while (!isSubjectCountParsed || subjectCount <= 0);

            subjects = new Subjectt[subjectCount];

            for (int i = 0; i < subjectCount; i++)
            {
                Console.WriteLine($"\nCreating Subject {i + 1}");
                subjects[i] = Subjectt.CreateSubject();

            }

            instructor.SetSubjects(subjects);
            Console.Clear();
        }

        private void ShowSubjects()
        {
            Console.WriteLine($"\nSubjects created by {instructor?.Name} with ID {instructor?.Id}:");
            for (int i = 0; i < subjects?.Length; i++)
            {
                Console.WriteLine($"ID: {subjects[i].SubjectId}, Name: {subjects[i].SubjectName}");
            }
        }

        private void TakeStudentAndStartExam()
        {
            student = Studentt.CreateStudent();
            Subjectt? selectedSubject = null;

            do
            {
                Console.Write("\nEnter Subject ID to take exam: ");
                if (!int.TryParse(Console.ReadLine(), out int chosenId))
                    continue;

                selectedSubject = FindSubjectById(chosenId);

                if (selectedSubject == null)
                    Console.WriteLine("No exam found for this subject ID.");
            } while (selectedSubject == null);

            Console.Clear();
            Console.WriteLine($"\nStarting Exam for {student.Name} in subject \"{selectedSubject.SubjectName}\"...");
            selectedSubject.StartExam();
        }

        private Subjectt? FindSubjectById(int id)
        {
            for (int i = 0; i < subjects?.Length; i++)
            {
                if (subjects[i].SubjectId == id)
                    return subjects[i];
            }
            return null;
        } 
        #endregion

    }
}
