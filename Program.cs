namespace Topic7tasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int UserGuess, NumGuess;
            Random rnd = new Random();
            NumGuess = Convert.ToInt32(rnd.Next(1, 10 + 1));

            Console.WriteLine("Welcome to the guessing game!");
            Console.Write("Enter you're guess: ");
            int.TryParse(Console.ReadLine(), out UserGuess);
            Console.WriteLine();

            while (UserGuess != NumGuess)
            {
                Console.WriteLine("Guessed wrong");
                Console.Write("Guess again: ");
                int.TryParse( Console.ReadLine(), out UserGuess);
                Console.WriteLine();

                if (UserGuess > NumGuess)
                {
                    Console.WriteLine("Too high of a guess");
                    Console.WriteLine();

                }
                else if (UserGuess < NumGuess)
                {
                    Console.WriteLine("Too low of a guess");
                    Console.WriteLine();
                }
            }
            Console.WriteLine("U guessed it right!!");
        }
    }
}
