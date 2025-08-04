using ExaminationSystem.Question;
using System.Diagnostics;

namespace ExaminationSystem.Exam
{
    public abstract class ExamBase 
    {
        #region Attributes or Properties
        public int Time;
        public int NumberOfQuestions;
        public string? ExamType;
        public QuestionBase[] Questions;
        #endregion

        #region Constrcutors
        public ExamBase(int time, int numberOfQuestions, string? examType)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new QuestionBase[numberOfQuestions];
            ExamType = examType;
        }
        #endregion

        #region Methods
        public abstract void ShowExam();

        protected void DisplayExam()
        {
            double total = 0;
            Stopwatch sw = Stopwatch.StartNew();
            double totalMarkForQuestions = 0;
            double[] questionScores = new double[Questions.Length];

            Console.WriteLine($"\n********** {ExamType} Exam **********");

            for (int i = 0; i < Questions.Length; i++)
            {
                bool isAnswerParsed;
                int answer = 0;
                int maxValidAnswer = Questions[i].AnswerList.Length;

                Console.WriteLine($"\nQuestion {i + 1}:");

                Questions[i].ShowQuestion();

                if (!(sw.Elapsed.TotalSeconds > Time))
                {
                    do
                    {
                        Console.Write("Enter your answer: ");
                        isAnswerParsed = int.TryParse(Console.ReadLine(), out answer);
                        if (!isAnswerParsed || answer <= 0 || answer > maxValidAnswer)
                        {
                            Console.WriteLine($"Enter Correct Number for your Answer ");
                        }
                    } while (!isAnswerParsed || answer <= 0 || answer > maxValidAnswer);

                    Console.WriteLine();
                    Console.WriteLine($"Time Remaining: {Math.Max(0, Time - (int)sw.Elapsed.TotalSeconds)} seconds");
                    if ((sw.Elapsed.TotalSeconds > Time))
                    {
                        Console.WriteLine($"\nTime is up! You missed Question {i + 1}.");
                    }
                }
                else
                {
                    Console.WriteLine($"\nTime is up! You missed Question {i + 1}.");

                }

                bool isCorrect;
                if ((sw.Elapsed.TotalSeconds < Time))
                {
                    isCorrect = Questions[i].CheckAnswer(answer);
                }
                else
                {
                    isCorrect = false;
                }
                questionScores[i] = isCorrect ? Questions[i].Mark : 0;
                total += questionScores[i];
                totalMarkForQuestions += Questions[i].Mark;
            }


            Console.WriteLine($"\n{ExamType} Exam Summary:");

            for (int i = 0; i < questionScores.Length; i++)
            {
                Console.WriteLine($"Question {i + 1} Score: {questionScores[i]}/{Questions[i].Mark}");
            }
            Console.WriteLine();
            for (int i = 0; i < questionScores.Length; i++)
            {
                Console.WriteLine($"\nCorrect Answer is : {Questions[i].CorrectAnswer.AnswerText}");
            }



            sw.Stop();
            Console.WriteLine($"\nYour Total Grade: {total}/{totalMarkForQuestions}");
            Console.WriteLine($"Time Taken: {sw.Elapsed.TotalSeconds} seconds");
        }

        #endregion

    }
}

