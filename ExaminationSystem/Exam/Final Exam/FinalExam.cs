namespace ExaminationSystem.Exam.Final_Exam
{
    public class FinalExam : ExamBase
    {


        #region Constructors
        public FinalExam(int time, int numberOfQuestions, string? examType) : base(time, numberOfQuestions, examType)
        {
        }
        #endregion

        #region Methods
        public override void ShowExam()
        {
            DisplayExam();
        } 
        #endregion


    }
}
