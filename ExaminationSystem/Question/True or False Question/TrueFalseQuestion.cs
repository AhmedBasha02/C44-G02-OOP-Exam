using ExaminationSystem.Answers;

namespace ExaminationSystem.Question.True_or_False_Question
{
    public class TrueFalseQuestion : QuestionBase
    {

        #region Constructors
        public TrueFalseQuestion(string header, string body, double mark, Answer[] answers, Answer correct)
       : base(header, body, mark, answers, correct) { }
        #endregion



        #region Methods
        public override void ShowQuestion()
        {
            Console.WriteLine($"\n{Header}: {Body} ({Mark} Marks)");
            Console.WriteLine("1. True\n2. False");
        } 
        #endregion


    }
}
