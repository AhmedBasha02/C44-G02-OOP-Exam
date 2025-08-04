namespace ExaminationSystem.Exam.Final_Exam
{
    public class FinalExam : ExamBase
    {


        #region Constructor
        public FinalExam(int time, int numberOfQuestions, string? examType) : base(time, numberOfQuestions, examType)
        {
        }
        #endregion

        #region Method
        public override void ShowExam()
        {
            DisplayExam();
        } 
        #endregion


    }
}
