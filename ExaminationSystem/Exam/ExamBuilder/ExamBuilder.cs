using ExaminationSystem.Answers;
using ExaminationSystem.Exam.Final_Exam;
using ExaminationSystem.Exam.Practical_Exam;
using ExaminationSystem.Question;
using ExaminationSystem.Question.MCQ_Question;
using ExaminationSystem.Question.True_or_False_Question;

namespace ExaminationSystem.Exam.ExamBuilder
{
    public static class ExamBuilderr
    {
        #region Methods
        public static ExamBase CreateExam()
        {
            int examType;
            int numQuestions;
            int examTime;
            bool isExamTypeParsed;
            bool isNumQuestionsParsed;
            bool isExamTimeParsed;

            do
            {
                Console.Write("Choose exam type (1. Final, 2. Practical): ");
                isExamTypeParsed = int.TryParse(Console.ReadLine(), out examType);
                if (!isExamTypeParsed || (examType != 1 && examType != 2))
                {
                    Console.WriteLine($"Enter Correct Number for Exam Type like 1 or 2 ");
                }
            } while (!isExamTypeParsed || (examType != 1 && examType != 2));

            do
            {
                Console.Write("Enter Time For Exam in Seconds : ");
                isExamTimeParsed = int.TryParse(Console.ReadLine(), out examTime);
                if (!isExamTimeParsed || examTime <= 0)
                {
                    Console.WriteLine($"Enter Correct Number for Exam Time in Seconds ");
                }
            } while (!isExamTimeParsed || examTime <= 0);

            do
            {
                Console.Write("Enter number of questions: ");
                isNumQuestionsParsed = int.TryParse(Console.ReadLine(), out numQuestions);
                if (!isNumQuestionsParsed || numQuestions <= 0)
                {
                    Console.WriteLine($"Enter Correct Number for number of questions ");
                }
            } while (!isNumQuestionsParsed || numQuestions <= 0);


            ExamBase exam = examType == 1 ? new FinalExam(examTime, numQuestions, "Final") : new PracticalExam(examTime, numQuestions, "Practical");

            for (int i = 0; i < numQuestions; i++)
            {
                string? header;
                string? body;
                double mark;
                int questionType;

                bool isMarkParsed;
                bool isQuestionTypeParsed;

                do
                {
                    Console.Write($"Enter Question {i + 1} Header: ");
                    header = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(header))
                        Console.WriteLine("Header cannot be empty. Please try again.");

                } while (string.IsNullOrWhiteSpace(header));

                do
                {
                    Console.Write($"Enter Question {i + 1} Body: ");
                    body = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(body))
                        Console.WriteLine("Body cannot be empty. Please try again.");

                } while (string.IsNullOrWhiteSpace(body));


                do
                {
                    Console.Write($"Enter Question {i + 1} Mark: ");
                    isMarkParsed = double.TryParse(Console.ReadLine(), out mark);
                    if (!isMarkParsed || mark <= 0)
                    {
                        Console.WriteLine($"Enter Correct Number for Mark ");
                    }

                } while (!isMarkParsed || mark <= 0);

                do
                {
                    Console.Write("Choose Question Type (1. MCQ, 2. True/False): ");
                    isQuestionTypeParsed = int.TryParse(Console.ReadLine(), out questionType);
                    if (!isQuestionTypeParsed || (questionType != 1 && questionType != 2))
                    {
                        Console.WriteLine($"Enter Correct Number for Question Type like 1 or 2 ");
                    }

                } while (!isQuestionTypeParsed || (questionType != 1 && questionType != 2));

                exam.Questions[i] = questionType == 2
                ? CreateTrueFalseQuestion(header, body, mark)
                : CreateMCQQuestion(header, body, mark);


            }
            return exam;
        }

        private static QuestionBase CreateTrueFalseQuestion(string header, string body, double mark)
        {
            Answer[] answers;
            Answer correct;


            answers = new Answer[2];
            answers[0] = new Answer(1, "True");
            answers[1] = new Answer(2, "False");

            int correctId;
            bool isCorrecIDParsed;

            do
            {
                Console.Write("Enter correct answer id (1 or 2): ");
                isCorrecIDParsed = int.TryParse(Console.ReadLine(), out correctId);
                if (!isCorrecIDParsed || (correctId != 1 && correctId != 2))
                {
                    Console.WriteLine($"Enter Correct Number for Correct Answer like 1 or 2 ");
                }

            } while (!isCorrecIDParsed || (correctId != 1 && correctId != 2));

            correct = answers[correctId - 1];
            return new TrueFalseQuestion(header, body, mark, answers, correct);
        }


        private static QuestionBase CreateMCQQuestion(string header, string body, double mark)
        {
            Answer[] answers;
            Answer correct;
            int ansCount;
            bool isAnsCountParsed;
            do
            {
                Console.Write("Enter number of MCQ answers: ");
                isAnsCountParsed = int.TryParse(Console.ReadLine(), out ansCount);
                if (!isAnsCountParsed || ansCount <= 1)
                {
                    Console.WriteLine($"Enter Correct Number for number of MCQ answers ");
                }

            } while (!isAnsCountParsed || ansCount <= 1);


            answers = new Answer[ansCount];
            for (int j = 0; j < ansCount; j++)
            {
                string? text;
                do
                {
                    Console.Write($"Enter Answer {j + 1} Text: ");
                    text = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(text))
                        Console.WriteLine("text cannot be empty. Please try again.");

                } while (string.IsNullOrWhiteSpace(text));

                answers[j] = new Answer(j + 1, text);
            }

            int correctId;
            bool isCorrecIDParsed;

            do
            {
                Console.Write("Enter correct answer id : ");
                isCorrecIDParsed = int.TryParse(Console.ReadLine(), out correctId);
                if (!isCorrecIDParsed || correctId < 1 || correctId > ansCount)
                {
                    Console.WriteLine($"Enter Correct Number for correct answer id ");
                }

            } while (!isCorrecIDParsed || correctId < 1 || correctId > ansCount);
            correct = answers[correctId - 1];

            return new MCQQuestion(header, body, mark, answers, correct);

        } 
        #endregion


    }
}
