namespace BackwardsTranslator
{
    internal class Program
    {


        
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string to reverse: ");

            string input = Console.ReadLine();

            string reversedString = "";

            for (int i = input.Length - 1; i >= 0; i--) {

                reversedString += input[i];

            }
                Console.WriteLine($"The reversed string of '{input}' is '{reversedString}'. ");


            
        }
    }
}
