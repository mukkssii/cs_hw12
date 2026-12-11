namespace cs11_hw
{
    internal class Program
    {
        //1
        static bool IsPrime(int num)
        {
            if (num < 2)
            {
                return false;
            }
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static bool IsFibonachi(int num)
        {
            int num1 = 0;
            int num2 = 1;
            while (num1 < num)
            {
                int temp = num1 + num2;
                num1 = num2;
                num2 = temp;
            }
            return num1 == num;
        }
        static void Main(string[] args)
        {

            //1
            /*Random random = new Random();
            string prime = "";
            string fibonachi = "";
            int primeCount = 0;
            int fibonachiCount = 0;

            for (int i = 0; i < 100; i++)
            {
                int num = random.Next(1, 101);

                if (IsPrime(num))
                {
                    prime += num + "\n";
                    primeCount++;
                }

                if (IsFibonachi(num))
                {
                    fibonachi += num + "\n";
                    fibonachiCount++;
                }
            }
            File.WriteAllText("primes.txt", prime);
            File.WriteAllText("fibonacci.txt", fibonachi);
            Console.WriteLine($"Prime nums: {primeCount}");
            Console.WriteLine($"Fibonachi nums: {fibonachiCount}");*/


            //2
            /*File.WriteAllText("text.txt", "Hy my name is Sayso");
            string path = "text.txt";
            if (File.Exists(path))
            {
                string text = File.ReadAllText(path);
                Console.Write("Enter word to find: ");
                string word1 = Console.ReadLine();
                Console.Write("Enter word to replace: ");
                string replace = Console.ReadLine();
                if (word1 != "")
                {
                    int count = 0;
                    int index = 0;
                    while ((index = text.IndexOf(word1, index)) != -1) 
                    {
                        count++;
                        index += word1.Length;
                    }
                    text = text.Replace(word1, replace);
                    File.WriteAllText(path, text);
                    Console.WriteLine($"Replacements: {count}");
                }
                else
                {
                    Console.WriteLine("Search word cannot be empty");
                }
            }
            else
            {
                Console.WriteLine("File does not exist");
            }*/


            //3
            /*File.WriteAllText("task3.txt", "Hy my name is Tusik, woof");
            File.WriteAllText("task3_words.txt", "Tusik, woof");
            Console.Write("Enter text file path: "); //E:\ProjectsCs\cs11_hw\cs11_hw\bin\Debug\net10.0\task3.txt
            string path = Console.ReadLine();
            Console.Write("Enter words file path: "); //E:\ProjectsCs\cs11_hw\cs11_hw\bin\Debug\net10.0\task3_words.txt
            string path2 = Console.ReadLine();
            if (File.Exists(path) && File.Exists(path2))
            {
                string text = File.ReadAllText(path);
                string[] words = File.ReadAllText(path2).Split(new char[] { ' ', '\n', '\r', '\t' , ','}, StringSplitOptions.RemoveEmptyEntries);
                int count = 0;
                foreach (string word in words)
                {
                    int oldLength = text.Length;
                    string stars = new string('*', word.Length);
                    text = text.Replace(word, stars);
                    if (text.Length == oldLength)
                    {
                        continue;
                    }
                    count += (oldLength - text.Length) / (word.Length - stars.Length + word.Length);
                }
                File.WriteAllText(path, text); 
                Console.WriteLine("Moderation completed");
                Console.WriteLine("Result:");
                Console.WriteLine(text);
            }
            else
            {
                Console.WriteLine("File does not exist");
            }*/


            //4
            /*File.WriteAllText("task4.txt", "H?uoy era woh olleH");
            Console.Write("Enter file path: "); //E:\ProjectsCs\cs11_hw\cs11_hw\bin\Debug\net10.0\task4.txt
            string path = Console.ReadLine();
            if (File.Exists(path))
            {
                string text = File.ReadAllText(path);
                char[] chars = text.ToCharArray();
                Array.Reverse(chars);
                string reversed = new string(chars);
                File.WriteAllText("reversed.txt", reversed);
                Console.WriteLine("reverse.txt created");
            }
            else
            {
                Console.WriteLine("File does not exist");
            }*/


            //5
            string path = "numbers.txt"; // 100k is takes too much space
                        if (File.Exists(path))
            {
                int positiveCount = 0;
                int negativeCount = 0;
                int twoDigitCount = 0;
                int fiveDigitCount = 0;
                int totalCount = 0;
                using(StreamReader reader = new StreamReader(path))
                using(StreamWriter positive = new StreamWriter("positive.txt"))
                using(StreamWriter negative = new StreamWriter("negative.txt"))
                using(StreamWriter twoDigit = new StreamWriter("twoDigit.txt"))
                using(StreamWriter fiveDigit = new StreamWriter("fiveDigit.txt"))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        int num = int.Parse(line);
                        totalCount++;
                        if (num > 0)
                        {
                            positive.WriteLine(num);
                            positiveCount++;
                        }
                        if (num < 0)
                        {
                            negative.WriteLine(num);
                            negativeCount++;
                        }
                        double absNum = Math.Abs((double)num);

                        if (absNum >= 10 && absNum <= 99)
                        {
                            twoDigit.WriteLine(num);
                            twoDigitCount++;
                        }
                        if (absNum >= 10000 && absNum <= 99999)
                        {
                            fiveDigit.WriteLine(num);
                            fiveDigitCount++;
                        }
                    }
                }
                Console.WriteLine($"Total: {totalCount}");
                Console.WriteLine($"Positive: {positiveCount}");
                Console.WriteLine($"Negative: {negativeCount}");
                Console.WriteLine($"Two-digit: {twoDigitCount}");
                Console.WriteLine($"Five-digit: {fiveDigitCount}");
            }
            else
            {
                Console.WriteLine("File does not exist");
            }
        }
    }
}
