using ExaminationSystem.Exam;
using ExaminationSystem.Exam.ExamBuilder;
namespace ExaminationSystem.Subject
{
    public class Subjectt
    {

        #region Attributes or Properties
        public int SubjectId;
        public string SubjectName;
        public ExamBase SubjectExam;
        #endregion

        #region Constructors
        public Subjectt(int id, string name, ExamBase exam)
        {
            SubjectId = id;
            SubjectName = name;
            SubjectExam = exam;
        }
        #endregion

        #region Methods
        public void StartExam()
        {
            SubjectExam.ShowExam();
        }

        public static Subjectt CreateSubject()
        {
            string? subjectName;
            int subjectId;
            bool isSubjectIdParsed;

            do
            {
                Console.Write("Enter Subject name: ");
                subjectName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(subjectName))
                    Console.WriteLine("subjectName cannot be empty. Please try again.");

            } while (string.IsNullOrWhiteSpace(subjectName));

            do
            {
                Console.Write("Enter Subject ID: ");
                isSubjectIdParsed = int.TryParse(Console.ReadLine(), out subjectId);
                if (!isSubjectIdParsed || subjectId <= 0)
                {
                    Console.WriteLine($"Enter Correct Number for Subject ID");
                }
            } while (!isSubjectIdParsed || subjectId <= 0);

            Console.WriteLine("\nNow creating exam for this subject...");
            ExamBase exam = ExamBuilderr.CreateExam();


            return new Subjectt(subjectId, subjectName, exam);
        }

        public override string ToString()
        {
            return $"SubjectName : {SubjectName} , (ID : {SubjectId})";
        } 
        #endregion


    }
}
