using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Personality_test
{
    internal class Program
    {
        class Question
        {
            public string Text { get; set; }
            public List<(char key, string mbti, string description)> Choices { get; set; }
        }


        class Question1
        {
            public string Text { get; set; }
            public List<(char key, string types, string Description)> Choices { get; set; }
        }

        class mbti
        {
            public string Text { get; set; }
            public List<(char key ,string mbti, string description)> Choices { get; set; }
        }

       

        //types 
        private List<(string types, int score)> scores;

        //personality type
        private List<Question1> MacroPerosnality;
        private string macroType;

        //final personality type
        private List<mbti> ExtrovertAnalyst;


        private string topType;

        //question and score

        private List<(string mbti, int score)> Scores;
        private List<Question> Questions;
        //stored password and notes

        private string storedUsername = null;
        private string storedPassword = null;
        private List<string> StoredNotes = new List<string>();


        //StoredMoods
        private List<string> Depressed = new List<string>();
        private List<string> sad = new List<string>();
        private List<string> neutral = new List<string>();
        private List<string> happy = new List<string>();
        private List<string> VeryHappy = new List<string>();

        //Mood

        
        void types()
        {
            scores = new List<(string types, int score)>
            {
                (" Extrovert Analyst", 0),
                (" Extrovert Diplomat", 0),
                (" Introverted Analyst", 0),
                ("Introvert Diplomats", 0)
                
            };

            MacroPerosnality = new List<Question1>
            {
                new Question1
                {
                    Text = "[1] How do you usually respond when meeting new people?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", " I take initiative and lead the conversation.\r\n"),
                        ('b', " Extrovert Diplomat", "I smile, connect, and try to make everyone feel comfortable.\r\n"),
                        ('c', " Introverted Analyst", " I observe first and only speak when needed.\r\n"),
                        ('d', "Introvert Diplomats", " I stay quiet and respond thoughtfully and gently.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[2] When solving a problem, what’s your natural method?\r\n",
                    Choices = new List<(char, string , string)>
                    {
                        ('a', " Extrovert Analyst", " Break it down logically and create a strategy.\r\n"),
                        ('b', " Extrovert Diplomat", "Understand how people feel about it and collaborate.\r\n"),
                        ('c', " Introverted Analyst", "Analyze quietly and focus on details and accuracy.\r\n"),
                        ('d', "Introvert Diplomats", "  Reflect on meanings, values, and intuition.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[3]Where do you prefer to spend most of your time?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", "Busy, productive environments where things get done.\r\n"),
                        ('b', " Extrovert Diplomat", "Social places where I can connect with others\r\n"),
                        ('c', " Introverted Analyst", "In organized, quiet spaces where I can think.\r\n"),
                        ('d', "Introvert Diplomats", ". In peaceful, creative spaces where I can reflect.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[4] What influences your decisions most?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", "Effectiveness and long-term goals.\r\n"),
                        ('b', " Extrovert Diplomat", "Harmony and how it affects people."),
                        ('c', " Introverted Analyst", "Logic, correctness, and proof.\r\n"),
                        ('d', "Introvert Diplomats", "Personal values, feelings, and inner meaning.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[5] What type of task energizes you the most?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", "Leading, planning, or initiating a challenge.\r\n"),
                        ('b', " Extrovert Diplomat", " Encouraging others or working in a team.\r\n"),
                        ('c', " Introverted Analyst", "  Working alone with structure and clarity.\r\n"),
                        ('d', "Introvert Diplomats", "  Helping quietly or working creatively in your own flow.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[6] How do you prefer to approach new challenges?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", " Create a plan and take charge immediately.\r\n"),
                        ('b', " Extrovert Diplomat", "Work with others and keep everyone motivated.\r\n"),
                        ('c', " Introverted Analyst", " Study quietly first, then move step-by-step.\r\n"),
                        ('d', "Introvert Diplomats", " . Reflect internally and approach at your own pace.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[7]Which statement sounds most like you?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", "I enjoy leading and improving systems.”\r\n"),
                        ('b', " Extrovert Diplomat", "I enjoy connecting with people and uplifting them.”\r\n"),
                        ('c', " Introverted Analyst", " “I enjoy analyzing how things work.”\r\n"),
                        ('d', "Introvert Diplomats", " “I enjoy understanding people’s emotions and inner worlds.”\r\n")
                    }
                },
                new Question1
                {
                    Text = "[8] When you're overwhelmed, what helps you regain balance?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", " Focusing on goals and regaining control.\r\n"),
                        ('b', " Extrovert Diplomat", "Talking to someone and seeking emotional connection.\r\n"),
                        ('c', " Introverted Analyst", " Organizing tasks or thinking logically.\r\n"),
                        ('d', "Introvert Diplomats", " Retreating into quiet reflection or creativity.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[9] What type of conversations do you prefer?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", " A. Debates, ideas, and productivity topics.\r\n"),
                        ('b', " Extrovert Diplomat", " Personal stories, shared energy, and lively discussions.\r\n"),
                        ('c', " Introverted Analyst", "Technical, logical, or informational topics.\r\n"),
                        ('d', "Introvert Diplomats", " Deep emotional or imaginative conversations.\r\n")
                    }
                },
                new Question1
                {
                    Text = "[10] Which environment fits you best?\r\n",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', " Extrovert Analyst", " Fast-paced, competitive, driven to achieve results.\r\n"),
                        ('b', " Extrovert Diplomat", " Friendly, collaborative, full of social energy.\r\n"),
                        ('c', " Introverted Analyst", " Calm, structured, focused on precision and tasks.\r\n"),
                        ('d', "Introvert Diplomats", " Peaceful, reflective, emotionally comfortable.\r\n")

                    }

                }
            };

            foreach (var q in MacroPerosnality)
            {
                Console.WriteLine(q.Text);
                foreach (var choice in q.Choices)
                {
                    Console.WriteLine($"{choice.key}: {choice.Description}");
                }
                char ans;
                while (true)
                {
                    Console.Write("Your choice (A, B, C, D): ");
                    string input = Console.ReadLine();
                    if (!string.IsNullOrEmpty(input))
                    {
                        ans = char.ToLower(input[0]);
                        if ("abcd".Contains(ans)) break;
                    }
                    Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
                }
                var selected = q.Choices.First(c => c.key == ans);
                int index = scores.FindIndex(s => s.types == selected.types);
                if (index != -1)
                {
                    var item = scores[index];
                    scores[index] = (item.types, item.score + 1);
                }
                Console.WriteLine();
            }
            var top = scores.OrderByDescending(s => s.score).First();
            macroType = top.types;
            Console.WriteLine("========Macro==========");
            foreach (var s in scores)
            {
                Console.WriteLine($"{s.types}: {s.score}");
            }
            Console.WriteLine($"Your Macro type is {macroType}");

            if(macroType == " Extrovert Analyst")
            {
                A();
            }
            else if (macroType == " Extrovert Diplomat")
            {
                B();
            }
            else if (macroType == " Introverted Analyst")
            {
                C();
            }
            else if (macroType == "Introvert Diplomats")
            {
                D();
            }
        }

        void A()
        {
            Scores = new List<(string mbti, int score)>
            {
                ("S", 0),
                ("N", 0),
                ("T", 0),
                ("P", 0),
            };
            ExtrovertAnalyst = new List<mbti>
            {
                new mbti
                {
                    Text = "[1]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "I trust facts and real examples ("),
                        ('b', "N", " I trust facts and real examples "),
                        ('c', "T", ". I compare systems and frameworks"),
                        ('d', "P", " I act spontaneously based on ideas ")
                    }
                },
                new mbti
                {
                    Text = "[2] ",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "I prefer detailed instructions "),
                        ('b', "N", "I imagine different outcomes "),
                        ('c', "T", " I decide based on logic"),
                        ('d', "P", " I stay flexible with final decisions")
                    }
                },
                new mbti
                {
                    Text = "[3]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "Practical and hands-on "),
                        ('b', "N", " Innovative and abstract"),
                        ('c', "T", " Objective and firm"),
                        ('d', "P", " Adaptive and exploratory ")
                    }
                },
                new mbti
                {
                    Text = "[4]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", " Notice small details "),
                        ('b', "N", " See the bigger picture "),
                        ('c', "T", "Apply rules and systems"),
                        ('d', "P", "Keep things open-ended")
                    }
                },
                new mbti
                {
                    Text = "[5]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", " Prefer proven methods"),
                        ('b', "N", "Prefer unique approaches"),
                        ('c', "T", "Value correctness"),
                        ('d', "P", " Value experimentation")
                    }
                }

            };
            foreach (var q in ExtrovertAnalyst)
            {
                Console.WriteLine(q.Text);
                foreach (var choice in q.Choices)
                {
                    Console.WriteLine($"{choice.key}: {choice.description}");
                }
                char ans;
                while (true)
                {
                    Console.Write("Your choice (A, B, C, D): ");
                    string input = Console.ReadLine();
                    if (!string.IsNullOrEmpty(input))
                    {
                        ans = char.ToLower(input[0]);
                        if ("abcd".Contains(ans)) break;
                    }
                    Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
                }
                var selected = q.Choices.First(c => c.key == ans);
                int index = Scores.FindIndex(s => s.mbti == selected.mbti);
                if (index != -1)
                {
                    var item = Scores[index];
                    Scores[index] = (item.mbti, item.score + 1);
                }

                Console.WriteLine();

            }
            // Determine top personality type
            var top = Scores.OrderByDescending(s => s.score).First();
            topType = top.mbti;
            Console.WriteLine("=== Personality Test Results ===");
            foreach (var s in Scores)
            {
                Console.WriteLine($"{s.mbti}: {s.score}");
            }
            if (topType == "S")
            {
                Console.WriteLine("Your Mbti type is --> ESTJ or ESTP   ");
                HomePage();
            }
            else if (topType == "N")
            {
                Console.WriteLine("Your Mbti type is --> ENTJ or ENTP   ");
                HomePage();
            }
            else if (topType == "T")
            {
                Console.WriteLine("Your Mbti type is --> ENTJ/ESTJ   ");
                HomePage();
            }
            else if (topType == "P")
            {
                Console.WriteLine("Your Mbti type is --> ENTP/ESTP  ");
                HomePage();
            }
        }
        void B()
        {
            Scores = new List<(string mbti, int score)>
            {
                ("S", 0),
                ("N", 0),
                ("F", 0),
                ("P", 0),
            };
            ExtrovertAnalyst = new List<mbti>
            {
                new mbti
                {
                    Text = "[1]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "I like practical tasks"),
                        ('b', "N", " I enjoy exploring ideas "),
                        ('c', "F", " I rely on empathy "),
                        ('d', "P", "I adapt quickly")
                    }
                },
                new mbti
                {
                    Text = "[2] ",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "I follow proven methods"),
                        ('b', "N", " I focus on possibilities "),
                        ('c', "F", " I help others decide emotionally "),
                        ('d', "P", " I stay open and spontaneous ")
                    }
                },
                new mbti
                {
                    Text = "[3]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "Down-to-earth "),
                        ('b', "N", "Imaginative."),
                        ('c', "F", ". Compassionate"),
                        ('d', "P", "Flexible (")
                    }
                },
                new mbti
                {
                    Text = "[4]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "Detail-focused"),
                        ('b', "N", " Big-picture"),
                        ('c', "F", " Value-driven"),
                        ('d', "P", "Easygoing")
                    }
                },
                new mbti
                {
                    Text = "[5]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", " Practical"),
                        ('b', "N", " Intuitive "),
                        ('c', "F", " Feeling-oriented."),
                        ('d', "P", ". Adaptable ")
                    }
                }

            };
            foreach (var q in ExtrovertAnalyst)
            {
                Console.WriteLine(q.Text);
                foreach (var choice in q.Choices)
                {
                    Console.WriteLine($"{choice.key}: {choice.description}");
                }
                char ans;
                while (true)
                {
                    Console.Write("Your choice (A, B, C, D): ");
                    string input = Console.ReadLine();
                    if (!string.IsNullOrEmpty(input))
                    {
                        ans = char.ToLower(input[0]);
                        if ("abcd".Contains(ans)) break;
                    }
                    Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
                }
                var selected = q.Choices.First(c => c.key == ans);
                int index = Scores.FindIndex(s => s.mbti == selected.mbti);
                if (index != -1)
                {
                    var item = Scores[index];
                    Scores[index] = (item.mbti, item.score + 1);
                }

                Console.WriteLine();

            }
            // Determine top personality type
            var top = Scores.OrderByDescending(s => s.score).First();
            topType = top.mbti;
            Console.WriteLine("=== Personality Test Results ===");
            foreach (var s in Scores)
            {
                Console.WriteLine($"{s.mbti}: {s.score}");
            }
            if (topType == "S")
            {
                Console.WriteLine("Your Mbti type is --> ESFJ/ESFFP   ");
                HomePage();
            }
            else if (topType == "N")
            {
                Console.WriteLine("Your Mbti type is --> ENFJ/ENFP   ");
                HomePage();
            }
            else if (topType == "F")
            {
                Console.WriteLine("Your Mbti type is --> ENFJ/ESFJ   ");
                HomePage();
            }
            else if (topType == "P")
            {
                Console.WriteLine("Your Mbti type is --> ENFP/ESFP  ");
                HomePage();
            }
        }
        void C()
        {
            Scores = new List<(string mbti, int score)>
            {
                ("S", 0),
                ("N", 0),
                ("T", 0),
                ("P", 0),
            };
            ExtrovertAnalyst = new List<mbti>
            {
                new mbti
                {
                    Text = "[1]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "I rely on facts"),
                        ('b', "N", ". I rely on ideas"),
                        ('c', "T", ". I decide logically"),
                        ('d', "P", "I keep options open ")
                    }
                },
                new mbti
                {
                    Text = "[2] ",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "I follow proven steps"),
                        ('b', "N", "I look for future possibilities ("),
                        ('c', "T", ". I choose objectivity"),
                        ('d', "P", " I experiment")
                    }
                },
                new mbti
                {
                    Text = "[3]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "Detail-oriented "),
                        ('b', "N", "Conceptua"),
                        ('c', "T", "Structured thinking"),
                        ('d', "P", "Spontaneous")
                    }
                },
                new mbti
                {
                    Text = "[4]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", " Practical ("),
                        ('b', "N", " Visionary."),
                        ('c', "T", "Firm decisions"),
                        ('d', "P", "Flexible plans ")
                    }
                },
                new mbti
                {
                    Text = "[5]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "ENTJ", "Trust experience "),
                        ('b', "ENFP", " Trust imagination."),
                        ('c', "INTJ", ". Logic first"),
                        ('d', "ISTJ", ". Adaptable ")
                    }
                }

            };
            foreach (var q in ExtrovertAnalyst)
            {
                Console.WriteLine(q.Text);
                foreach (var choice in q.Choices)
                {
                    Console.WriteLine($"{choice.key}: {choice.description}");
                }
                char ans;
                while (true)
                {
                    Console.Write("Your choice (A, B, C, D): ");
                    string input = Console.ReadLine();
                    if (!string.IsNullOrEmpty(input))
                    {
                        ans = char.ToLower(input[0]);
                        if ("abcd".Contains(ans)) break;
                    }
                    Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
                }
                var selected = q.Choices.First(c => c.key == ans);
                int index = Scores.FindIndex(s => s.mbti == selected.mbti);
                if (index != -1)
                {
                    var item = Scores[index];
                    Scores[index] = (item.mbti, item.score + 1);
                }

                Console.WriteLine();

            }
            // Determine top personality type
            var top = Scores.OrderByDescending(s => s.score).First();
            topType = top.mbti;
            Console.WriteLine("=== Personality Test Results ===");
            foreach (var s in Scores)
            {
                Console.WriteLine($"{s.mbti}: {s.score}");
            }
            if (topType == "S")
            {
                Console.WriteLine("Your Mbti type is --> ISTJ/ISTP  ");
                HomePage();
            }
            else if (topType == "N")
            {
                Console.WriteLine("Your Mbti type is --> INTJ/INTP  ");
                HomePage();
            }
            else if (topType == "T")
            {
                Console.WriteLine("Your Mbti type is --> ENTJ/ESTJ   ");
                HomePage();
            }
            else if (topType == "P")
            {
                Console.WriteLine("Your Mbti type is --> ENTP/ESTP  ");
                HomePage();
            }
        }
        void D()
        {
            Scores = new List<(string mbti, int score)>
            {
                ("S", 0),
                ("N", 0),
                ("F", 0),
                ("P", 0),
            };
            ExtrovertAnalyst = new List<mbti>
            {
                new mbti
                {
                    Text = "[1]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "Notice real details ."),
                        ('b', "N", "Focus on meanings"),
                        ('c', "T", " Rely on feelings "),
                        ('d', "P", ". Prefer flexibility ")
                    }
                },
                new mbti
                {
                    Text = "[2] ",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "Stick to what works"),
                        ('b', "N", "Seek deeper symbolism"),
                        ('c', "T", "Empathy first"),
                        ('d', "P", "Go with the flow (")
                    }
                },
                new mbti
                {
                    Text = "[3]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", " Practical helper"),
                        ('b', "N", " Idealistic dreamer"),
                        ('c', "T", " Warm and considerate"),
                        ('d', "P", "Adaptive and gentle")
                    }
                },
                new mbti
                {
                    Text = "[4]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "S", "Down-to-earth"),
                        ('b', "N", ". Future-oriented "),
                        ('c', "T", " Emotion-conscious"),
                        ('d', "P", " Free-spirited")
                    }
                },
                new mbti
                {
                    Text = "[5]",
                    Choices = new List<(char, string, string)>
                    {
                        ('a', "ENTJ", ". Stable and grounded"),
                        ('b', "ENFP", ". Imaginative"),
                        ('c', "INTJ", "Values-driven"),
                        ('d', "ISTJ", " Flexible and relaxed ")
                    }
                }

            };
            foreach (var q in ExtrovertAnalyst)
            {
                Console.WriteLine(q.Text);
                foreach (var choice in q.Choices)
                {
                    Console.WriteLine($"{choice.key}: {choice.description}");
                }
                char ans;
                while (true)
                {
                    Console.Write("Your choice (A, B, C, D): ");
                    string input = Console.ReadLine();
                    if (!string.IsNullOrEmpty(input))
                    {
                        ans = char.ToLower(input[0]);
                        if ("abcd".Contains(ans)) break;
                    }
                    Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
                }
                var selected = q.Choices.First(c => c.key == ans);
                int index = Scores.FindIndex(s => s.mbti == selected.mbti);
                if (index != -1)
                {
                    var item = Scores[index];
                    Scores[index] = (item.mbti, item.score + 1);
                }

                Console.WriteLine();

            }
            // Determine top personality type
            var top = Scores.OrderByDescending(s => s.score).First();
            topType = top.mbti;
            Console.WriteLine("=== Personality Test Results ===");
            foreach (var s in Scores)
            {
                Console.WriteLine($"{s.mbti}: {s.score}");
            }
            if (topType == "S")
            {
                Console.WriteLine("Your Mbti type is --> ISFJ/ESTP   ");
                HomePage();
            }
            else if (topType == "N")
            {
                Console.WriteLine("Your Mbti type is --> INFJ/INFP  ");
                HomePage();
            }
            else if (topType == "T")
            {
                Console.WriteLine("Your Mbti type is --> all the four types  ");
                HomePage();
            }
            else if (topType == "P")
            {
                Console.WriteLine("Your Mbti type is --> ISFP ");
                HomePage();
            }
        }

        static void Main(string[] args)
        {

            var app = new Program();
            app.LogIn();



        }

        //----------login---------
        void LogIn()
        {

            Console.WriteLine("\n=== Log In ===");

            Console.WriteLine("[1] LogIn");
            Console.WriteLine("[2] Register");
            Console.Write("Your choice: ");
            string ch = Console.ReadLine();

            if (ch == "1")
            {
                Console.Write("Enter your username: ");
                string username = Console.ReadLine();

                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (storedUsername == null || storedPassword == null)
                {
                    Console.WriteLine("No account found. Please register first.");
                    LogIn();
                    return;
                }

                if (username == storedUsername && password == storedPassword)
                {
                    Console.WriteLine("Login successful!");
                    types();
                }
                else
                {
                    Console.WriteLine("Invalid username or password.");
                    LogIn();
                }
            }
            else if (ch == "2")
            {
                Register();
            }

            if (string.IsNullOrEmpty(ch))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                LogIn();
            }


        }

        //-----------register-----------
        void Register()
        {
            Console.WriteLine("\n=== Register ===");
            if (storedUsername != null)
            {
                Console.Write("UserName: ");
                string newUsername = Console.ReadLine();
                if (newUsername == storedUsername)
                {
                    Console.WriteLine("Username already exists. Please choose a different username.");
                    LogIn();
                    return;
                }
                Console.WriteLine("Password: ");
                string newPassword = Console.ReadLine();

                storedUsername = newUsername;
                storedPassword = newPassword;
                Console.WriteLine("Account Updated Successfully");
                LogIn();
            }

            while (true)
            {



                Console.Write("Choose a username: ");
                string user = Console.ReadLine();

                Console.Write("Choose a Password: ");
                string pass = Console.ReadLine();



                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                {

                    Console.WriteLine("Username And Password Cannot Be Empty");
                    continue;
                }
                else

                    storedUsername = user;
                storedPassword = pass;
                Console.WriteLine("Account Created succefully");
                LogIn();
                return;


            }





            //----------------homePAGE-----------



        }
        void HomePage()
        {
            Console.WriteLine("\n=== Home Page ===");
            Console.WriteLine("[1] Daily Mood Entry");
            Console.WriteLine("[2] Notes History");
            Console.WriteLine("[3] Mood Summary");
            Console.WriteLine("[4] Log Out");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DailyMood();
                    break;
                case "2":
                    viewNotes();
                    break;
                case "3":
                    MoodCounter();
                    break;
                case "4":
                    Console.WriteLine("Logging out...");
                    LogIn();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Returning to Home Page.");
                    HomePage();
                    break;
            }
        }

        void MoodCounter()
        {
            Console.WriteLine("\n=== Mood Counter ===");
            Console.WriteLine($"Very Sad: {Depressed.Count}");
            Console.WriteLine($"Sad: {sad.Count}");
            Console.WriteLine($"Neutral: {neutral.Count}");
            Console.WriteLine($"Happy: {happy.Count}");
            Console.WriteLine($"Very Happy: {VeryHappy.Count}");
            Console.WriteLine("[1] Mood Summary");
            Console.WriteLine("[2] Back to Home Page");
            string choice = Console.ReadLine(); 
            
            if(choice == "1")
            {
                Console.WriteLine("\n=== Mood Summary ===");

                if (Depressed.Count > sad.Count || Depressed.Count > neutral.Count || Depressed.Count > happy.Count || Depressed.Count > VeryHappy.Count)
                {
                    Console.WriteLine("First, please read this slowly. It’s okay if you can only manage a few words at a time.\r\n\r\nWhat you are feeling is real. It is heavy, and it is hard. This note isn’t here to tell you to “just be happy” or that “it’s all in your head.” It’s here to sit with you in the dark for a moment.\r\n\r\nYou might feel like a burden. Please hear this: The world is better with you in it. Your presence matters, even if you can't feel it right now. The way depression lies to you is by making you believe you are alone and that this feeling is permanent. It is not. It is a state, not a destiny.\r\n\r\nYou don't have to do anything big right now. You don't have to \"fix\" yourself today. Just for this moment, see if you can lower the impossible expectations you have for yourself.");
                    MoodCounter();
                }
                else if (sad.Count > Depressed.Count || sad.Count > neutral.Count || sad.Count > happy.Count || sad.Count > VeryHappy.Count)
                {
                    Console.WriteLine("A Note for When You're Sad\r\n\r\nIt’s okay to be sad.\r\n\r\nSometimes, sadness doesn't need a big, dramatic reason. It can just be a quiet visitor, sitting in the corner of your heart, making everything feel heavy and gray.\r\n\r\nYou don't have to fight it right now. You don't have to explain it or justify it. Just let it be. Acknowledge its presence. Say to yourself, \"Hello, sadness. I feel you there.\"\r\n\r\nThis feeling, as deep and vast as it seems, is a part of being human. It means you care. It means you feel. It means you are alive, even when it hurts.\r\n\r\nBe gentle with yourself, the way you would be with a dear friend. Wrap yourself in a soft blanket. Make a warm drink. Put on a movie that feels like a hug. There is no \"right\" way to get through this. Just get through it moment by moment. ");
                    MoodCounter();
                }
                else if (neutral.Count > Depressed.Count || neutral.Count > sad.Count || neutral.Count > happy.Count || neutral.Count > VeryHappy.Count)
                {
                    Console.WriteLine("This quiet, even space you're in—this neutrality—is not a problem to be solved. It is not a sign that something is wrong. In a world that constantly demands peak happiness or productivity, this flatline is a gift.\r\n\r\nYou are not \"meh.\" You are resting. You are processing. You are simply being.\r\n\r\nThere is no pressure here to feel anything else. You don't have to force joy or manufacture motivation. This is the emotional equivalent of a deep, steady breath. It is the calm water between the waves.\r\n\r\nNotice the peace in this. The lack of urgency. The gentle hum of existence without the sharp edges of high emotion.\r\n\r\nIt's okay to float here for a while. You don't always need to be climbing a mountain or diving into depths. Sometimes, the most profound thing you can do is just exist on the plain.\r\n\r\nUse this stillness. Let your mind wander without a destination. Let your body just be a body, breathing in and out. There is no need to perform.\r\n\r\nThis neutral ground is valid. It is a place of integration and quiet strength. It is the soil from which other feelings will eventually grow, in their own time.\r\n\r\nFor now, just be here. It is enough. ");
                    MoodCounter();
                }
                else if (happy.Count > Depressed.Count || happy.Count > sad.Count || happy.Count > neutral.Count || happy.Count > VeryHappy.Count)
                {
                    Console.WriteLine("Hello, wonderful feeling.\r\n\r\nSavor this. Soak in it. Let this warmth sink into your bones and this light fill you up. This moment of happiness is a gift you've given yourself, or that the universe has handed you—and you absolutely deserve to hold it, to feel it fully.\r\n\r\nNotice the details. The way your face easily forms a smile. The lightness in your chest. The sense that, right now, things are okay—more than okay, they are good. This is a real and valid state of being, just as much as any other.\r\n\r\nDon't question it or fear its end. Happiness is not a limited resource. It is a reminder of your own capacity for joy. It is proof that light follows dark, that peace can follow turmoil.\r\n\r\nLet this feeling connect you—to the world, to others, to your own vibrant spirit. Share it if you feel like it, in a kind word or a generous act. Or, keep it all for yourself, a secret treasure to hold close.\r\n\r\nThis happiness is a part of you. It always has been, even on the days it was hard to find. It is evidence of the resilience of your spirit.\r\n\r\nCelebrate it. You've earned this sunbeam.\r\n\r\nLet it fuel you, inspire you, and remind you of your own beautiful light. Store this feeling in your memory, not as a weapon against future sadness, but as a gentle promise that moments like this are always possible.\r\n\r\nKeep shining. The world needs your light. ");
                    MoodCounter();
                }
                else if (VeryHappy.Count > Depressed.Count || VeryHappy.Count > sad.Count || VeryHappy.Count > neutral.Count || VeryHappy.Count > happy.Count)
                {
                    Console.WriteLine("This is it! This is the feeling!\r\n\r\nLet it FLOOD you. Let it rise up like a brilliant, unstoppable sun inside your chest. Don't hold it back. Don't temper it. Don't you dare feel guilty for this radiant, magnificent joy.\r\n\r\nThis isn't just happiness; this is aliveness. It's your spirit doing a victory dance. It's your heart singing its favorite song at the top of its lungs.\r\n\r\nSavor the fizzy, electric buzz of it. Let the grin spread across your face until your cheeks ache. Laugh that deep, from-the-belly laugh that feels like medicine. Do a little dance in your kitchen. Throw your arms wide open to the sky.\r\n\r\nThis joy is a testament to you. It's proof that after everything, your capacity for wonder and delight is boundless and unbroken. It is a reward for all the times you endured, all the quiet moments you kept going.\r\n\r\nShare this light. It's too bright to keep to yourself. Let it spill out in your kindness, your enthusiasm, your goofy, unguarded self. Your joy might be the very thing that gives someone else hope.\r\n\r\nBask in this. Soak in every second. Memorize the texture of this feeling. Tuck it away in a special corner of your heart, not as a shield against harder days, but as absolute, irrefutable proof that moments of pure, unadulterated bliss are yours to have.\r\n\r\nThis is your soul celebrating itself. Let it roar.\r\n\r\nThe world is bright, and you are shining with it. Keep going.");
                    MoodCounter();
                }
                else
                {
                    Console.WriteLine("You have no dominant mood or equal moods recorded.");
                }
            }
            else if (choice == "2")
            {
                HomePage();
            }
            else
            {
                Console.WriteLine("Invalid choice. Returning to Home Page.");
                HomePage();
            }

           



           

             
        }
        void DailyMood()
        {

            Console.WriteLine("\n=== Mood Counter ===");
            Console.Write("How are you feeling today? ");
            Console.WriteLine("[1] (TwT) [2] (T-T) [3] (O-O) [4] (0u0) [5] (^W^)");
            Console.Write("Enter your mood: ");
            string moodChoice = Console.ReadLine();

            if (moodChoice == "1")
            {
                while (true)
                {
                    Console.WriteLine("You selected (TwT) - Depressed");
                    Console.WriteLine("Tell me about why you choose this Mood (0v0): ");
                    String notes = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(notes))
                    {
                        StoredNotes.Add(notes);
                        Console.WriteLine("Note Saved!");
                        Depressed.Add("(TwT) - deppressed");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Empty Note not Added.");

                        return;

                    }

                }

            }
            else if (moodChoice == "2")
            {
                Console.WriteLine("You selected (T-T) - V Sad");
                Console.WriteLine("Tell me about why you choose this Mood (0v0): ");
                String notes = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    StoredNotes.Add(notes);
                    Console.WriteLine("Note Saved!");
                }
                else
                {
                    Console.WriteLine("Empty Note not Added.");

                    return;

                }
                sad.Add("(T-T) - Very Sad");
            }
            else if (moodChoice == "3")
            {
                Console.WriteLine("You selected (O-O) - Neutral");
                Console.WriteLine("Tell me about why you choose this Mood (0v0): ");
                String notes = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    StoredNotes.Add(notes);
                    Console.WriteLine("Note Saved!");
                }
                else
                {
                    Console.WriteLine("Empty Note not Added.");

                    return;

                }
                neutral.Add("(O-O) - Neutral");
            }
            else if (moodChoice == "4")
            {
                Console.WriteLine("You selected (0u0) - Happy");
                Console.WriteLine("Tell me about why you choose this Mood (0v0): ");
                String notes = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    StoredNotes.Add(notes);
                    Console.WriteLine("Note Saved!");
                }
                else
                {
                    Console.WriteLine("Empty Note not Added.");

                    return;

                }
                happy.Add("(0u0) - Happy");
            }
            else if (moodChoice == "5")
            {
                Console.WriteLine("You selected (^W^) - Very Happy");
                Console.WriteLine("Tell me about why you choose this Mood (0v0): ");
                String notes = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    StoredNotes.Add(notes);
                    Console.WriteLine("Note Saved!");
                }
                else
                {
                    Console.WriteLine("Empty Note not Added.");

                    return;

                }
                VeryHappy.Add("(^W^) - Very Happy");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
                DailyMood();
                return;
            }
            Console.WriteLine("Mood Recorded and Notes");
            Console.WriteLine("[1] View Notes");
            Console.WriteLine("[2] Back to Home Page");
            string Chocs = Console.ReadLine();
            if (Chocs == "1")
            {
                viewNotes();
            }
            else if (Chocs == "2")
            {
                HomePage();
            }
            else
            {
                Console.WriteLine("Invalid choice. Returning to Mood Counter.");
            }



        }
        //-----------notes-----------

        void viewNotes()
        {
            Console.WriteLine("\n=== Your Notes ===");
            if (StoredNotes.Count == 0)
            {
                Console.WriteLine("No Notes Found.");

            }
            else
            {
                for (int i = 0; i < StoredNotes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {StoredNotes[i]}");
                }
            }
            Console.WriteLine("Press anyKey to go back");
            Console.ReadKey();
            HomePage();
        }






    }
}
