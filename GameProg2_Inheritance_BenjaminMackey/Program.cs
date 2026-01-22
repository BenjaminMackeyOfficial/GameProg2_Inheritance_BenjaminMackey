using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Inheritance_BenjaminMackey
{
    public class Question
    {
        public string _questionText {  get; private set;}
        public string _answerText { get; private set; }

        public Question(string questionText, string answerText)
        {
            _questionText = questionText;
            _answerText = answerText;
        }
        public void Ask(bool firstQuestion)
        {
            if (firstQuestion) Console.Write($"\nYour first question is: {_questionText}");
            else Console.Write($"\nYour next question is: {_questionText}");

        }
        public void Ask()
        {
            Console.Write($"\nYour next question is: {_questionText}");
        }
        public virtual bool CheckAnswer()
        {
            bool outcome = false;
            Console.Write($"\n What is your answer?:");
            string answer = Console.ReadLine();
            
            return outcome; 
        }
        

    }
    public class MultipleChoiceQuestion : Question
    {
        private string[] _answerOptions;
        private int _correctAnswer;
        public MultipleChoiceQuestion(string questionText, string answerText, string[] alternativeAnswers) : base(questionText, answerText)
        {
            

        }
        public override bool CheckAnswer()
        {
            string answer = Console.ReadLine().Trim();
        }

    }
    public class  TrueOrFalseQuestion : Question
    {

        public TrueOrFalseQuestion(string questionText, bool answerAsBool) : base(questionText, answerAsBool.ToString())
        {


        }
    }
    internal class Program
    {
        
        static Question[] buildQuestions(int numberOfQuestions, bool scrambleResults, bool scrambleAnswers)
        {
            List<Question> questions = new List<Question>();

            return questions.ToArray();
        }
        static void Main(string[] args)
        {
            Question[] questions = buildQuestions(10, true, true);
            for (int i = 0; i < questions.Length; i++)
            {
                
            }

        }
    }
}
