using ExaminationSystem.Answers;

namespace ExaminationSystem.Question.MCQ_Question
{
    public class MCQQuestion : QuestionBase
    {

        #region Constructors
        public MCQQuestion(string header, string body, double mark, Answer[] answers, Answer correct)
        : base(header, body, mark, answers, correct) { }
        #endregion



        #region Methods
        public override void ShowQuestion()
        {
            Console.WriteLine($"\n{Header}: {Body} ({Mark} Marks)");
            foreach (var ans in AnswerList)
                Console.WriteLine(ans);
        } 
        #endregion



    }
}
