using IntroGameProg_TriviaGame_BenjaminMackey;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using System.Text;
using System.Threading.Tasks;

namespace GameProg2_Inheritance_BenjaminMackey
{
    public class Question
    {
        public string _questionText {  get; private set;}
        public string _answerText { get; private set; }

        protected void adjustTextColor(string text, int sPos, bool curOrFal)
        {
            if (curOrFal) Console.ForegroundColor = ConsoleColor.Green;
            else Console.ForegroundColor = ConsoleColor.Red;

            Console.CursorTop -= 1;
            Console.CursorLeft = sPos;
            Console.Write($"{text}                                                                                                          \n");
            Console.ForegroundColor = ConsoleColor.Gray;
        }


        public Question(string questionText, string answerText)
        {
            _questionText = questionText;
            _answerText = answerText;
        }
        public virtual void Ask(bool firstQuestion)
        {
            if (firstQuestion) Console.Write($"\nYour first question is: {_questionText}");
            else Console.Write($"\nYour next question is: {_questionText}");

        }
        public virtual void Ask()
        {
            Console.Write($"\nYour next question is: {_questionText}");
        }
        public virtual bool CheckAnswer()
        {
            
            bool outcome = false;
            Console.Write("\n");
            int sPos = Console.CursorLeft;
            string answer = Console.ReadLine();
            if(answer.ToLower().Trim() == _answerText.ToLower().Trim()) outcome = true;
            adjustTextColor(answer, sPos, outcome);
            return outcome; 
        }
        

    }
    public class MultipleChoiceQuestion : Question
    {
        private string[] _answerOptions;
        private int _correctAnswer;

        
        public MultipleChoiceQuestion(string questionText, string answerText, string[] alternativeAnswers) : base(questionText, answerText)
        {
            Random random = new Random();
            int corNum = random.Next(0, alternativeAnswers.Length + 1);

            List<string> answers = alternativeAnswers.ToList();
            answers.Insert(corNum, answerText);

            _answerOptions = answers.ToArray();
            _correctAnswer = corNum + 1;

        }
        public override bool CheckAnswer()
        {
            Console.Write("\n");
            int sPos = Console.CursorLeft;
            string answer;
            while(true)
            {
                answer = Console.ReadLine().Trim();
                if (int.TryParse(answer, out int result)) break;
            }

            if (_correctAnswer.ToString() == answer)
            {
                adjustTextColor(answer,sPos,true);
                return true;
            }
            adjustTextColor(answer, sPos, false);
            return false;
        }
        public override void Ask()
        {
            base.Ask();
            for (int i = 0; i < _answerOptions.Length; i++)
            {
                Console.Write($"\n{i + 1}: {_answerOptions[i]}");
            }
        }
        public override void Ask(bool firstQuestion)
        {
            base.Ask(firstQuestion);
            for (int i = 0; i < _answerOptions.Length; i++)
            {
                Console.Write($"\n{i + 1}: {_answerOptions[i]}");
            }
        }

    }
    public class  TrueOrFalseQuestion : Question
    {

        public TrueOrFalseQuestion(string questionText, bool answerAsBool) : base(questionText, answerAsBool.ToString())
        {

        }
        public override bool CheckAnswer()
        {
            string answer;
            Console.Write("\n");
            int sPos = Console.CursorLeft;
            while (true)
            {
                answer = Console.ReadLine().Trim().ToLower();
                if (answer == "true" || answer == "false") break;
            }

            if (answer == _answerText.ToLower().Trim())
            {
                adjustTextColor(answer, sPos, true);
                return true;
            }
            adjustTextColor(answer, sPos, false);
            return false;
            
        }
        public override void Ask()
        {
            Console.Write($"\nTrue or False: {_questionText}?");
            
        }
        public override void Ask(bool firstQuestion)
        {
            if (firstQuestion) Console.Write($"\nAnd now, True or False: {_questionText}");
            else Console.Write($"\nTrue or False: {_questionText}");

        }

    }
    internal class Program
    {
        static Question[] _quizQuestions = buildQuestions(9, true);
        static int _score = 0;
        static Question[] buildQuestions(int numberOfQuestions, bool scrambleQuestions)
        {
            string[] rawQuestions = File.ReadAllLines("Questions.txt");
            List<Question> questions = new List<Question>();
            for (int i = 0; i < rawQuestions.Length; i++)
            {
                List<string> curQuestion = rawQuestions[i].Split('|').ToList();
                string questionText = curQuestion[1].Trim();
                string questionType = curQuestion[0].Trim();
                string answer = curQuestion[2].Trim();

                
                curQuestion.RemoveAt(0);
                curQuestion.RemoveAt(0);
                curQuestion.RemoveAt(0);

                
                   
                for (int j = 0; j < curQuestion.Count; j++)
                {
                    curQuestion[j] = curQuestion[j].Trim();
                }

                switch (questionType)
                {
                    case "T": //should probably be in the constructor
                        bool ans = false;
                        if (answer.ToLower() == "true") ans = true;
                        questions.Add(new TrueOrFalseQuestion(questionText, ans));
                        break;
                    case "N":
                        questions.Add(new Question(questionText, answer));
                        break;
                    case "M":
                        questions.Add(new MultipleChoiceQuestion(questionText, answer, curQuestion.ToArray()));
                        break;
                }
            }
            if (scrambleQuestions) questions.Randomize();

            return questions.ToArray();
        }
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Gettings! Welcome to bens quiz on miscelaneous data!!\n\nPress any key to play...");
            Console.ReadKey();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
     
            _quizQuestions[0].Ask(true);
            if (_quizQuestions[0].CheckAnswer()) _score++;

            for (int i = 1; i < _quizQuestions.Length; i++)
            {
                _quizQuestions[i].Ask();
                if(_quizQuestions[i].CheckAnswer()) _score++;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\n \n \nCongradulations! you got {_score} questions correct!\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
