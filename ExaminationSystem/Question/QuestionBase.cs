using ExaminationSystem.Answers;

namespace ExaminationSystem.Question
{
    public abstract class QuestionBase
    {

        #region Attributes or Properties
        public string Header;
        public string Body;
        public double Mark;
        public Answer[] AnswerList;
        public Answer CorrectAnswer;
        #endregion

        #region Constructors
        public QuestionBase(string header, string body, double mark, Answer[] answers, Answer correct)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = answers;
            CorrectAnswer = correct;
        }
        #endregion

        #region Methods
        public abstract void ShowQuestion();
        public bool CheckAnswer(int userInput)
        {
            return userInput == CorrectAnswer.AnswerId;
        } 
        #endregion




    }
}
