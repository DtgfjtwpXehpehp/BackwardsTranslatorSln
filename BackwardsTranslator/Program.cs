namespace BackwardsTranslator
{
    internal class Program
    {
       static string reversed(string input)
        {


            string reversedString = "";

            for (int i = input.Length - 1; i >= 0; i--)
            {

                reversedString += input[i];

            }
            return reversedString;
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Type a string to be reversed: ");

            string input =  Console.ReadLine();

           
            Console.WriteLine($"The revesed string for '{input}' is '{reversed(input)}'");

        }
    }
}
