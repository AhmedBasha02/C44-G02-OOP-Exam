using ExaminationSystem.Question.MCQ_Question;
namespace ExaminationSystem.Exam.Practical_Exam
{
    public class PracticalExam : ExamBase
    {

        #region Constructor
        public PracticalExam(int time, int numberOfQuestions, string? examType) : base(time, numberOfQuestions, examType) { }
        #endregion

        #region Method
        public override void ShowExam()
        {

            DisplayExam();
        } 
        #endregion
    }
}
