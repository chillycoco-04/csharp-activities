internal class Program
{
    private static void Main(string[] args)
    { 
        bool exitFlag=false;
        while (exitFlag == false)
        {
            Console.Write("Input Number:");
            string input = Console.ReadLine();
            if (input.Contains("-"))
            {
                Console.WriteLine("Invalid Input");
            }
            else
            {
                int inputNum = Convert.ToInt16(input);
                for (int i = 1; i <= 10; i++)
                {
                    int result = i * inputNum;
                    Console.WriteLine(input + "x" + i + "=" + result);
                }
                exitFlag = true;
            }
                
        }
        Console.Write("Press any Key to exit");
        Console.ReadLine();

    }
}