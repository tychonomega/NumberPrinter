using NumberPrinter.Services;

namespace NumberPrinter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length != 3)
            {
                Console.WriteLine("Incorrect number of parameters, specify lower bound(int), upper bound(int), name (string)");
            }

            bool lowerBoundParsed = Int32.TryParse(args[0], out int lowerBound);
            bool upperboundParsed = Int32.TryParse(args[1], out int upperBound);
            string name = args[2];

            //Create a instance to generate text from number
            NumericOutputGenerator _generator = new NumericOutputGenerator(name);

            if (!(lowerBoundParsed && upperboundParsed))
            {
                Console.WriteLine("Invalid Parameters, check your values");
                Environment.Exit(1337);
            }

            for (int i = lowerBound; i <= upperBound; i++)
            {
                Console.WriteLine(_generator.GenerateOutputForNumber(i));
            }
        }
    }
}
