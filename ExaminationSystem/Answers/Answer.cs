namespace ExaminationSystem.Answers
{
    public class Answer
    {

        #region Attributes or Properties
        public int AnswerId;
        public string AnswerText;
        #endregion

        #region Constructors
        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"[{AnswerId}] {AnswerText}";
        } 
        #endregion

    }
}
