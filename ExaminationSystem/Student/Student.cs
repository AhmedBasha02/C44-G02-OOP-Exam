namespace ExaminationSystem.Student
{
    public class Studentt
    {
        #region Attributes or Properties
        public int StudentId;
        public string Name;
        #endregion

        #region Constrcutors
        public Studentt(int id, string name)
        {
            StudentId = id;
            Name = name;
        }
        #endregion

        #region Methods
        public static Studentt CreateStudent()
        {
            string? studentName;
            int studentId;
            bool isStudentIdParsed;

            do
            {
                Console.Write("Enter student name: ");
                studentName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(studentName))
                    Console.WriteLine("studentName cannot be empty. Please try again.");

            } while (string.IsNullOrWhiteSpace(studentName));

            do
            {
                Console.Write("Enter student ID: ");
                isStudentIdParsed = int.TryParse(Console.ReadLine(), out studentId);
                if (!isStudentIdParsed || studentId <= 0)
                {
                    Console.WriteLine($"Enter Correct Number for Student ID ");
                }
            } while (!isStudentIdParsed || studentId <= 0);

            return new Studentt(studentId, studentName);
        }

        public override string ToString()
        {
            return $"StudentName : {Name} , (ID: {StudentId})";
        } 
        #endregion

    }
}
