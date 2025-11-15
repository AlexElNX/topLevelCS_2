namespace dz4
{
    internal class WordToDigit
    {
        public string number_ { get; set; }
        int result_ { get; set; }

        void Transfer(string number)
        {
            if (number == "zero" || number == "Zero") result_ = 0;
            else if(number == "one" || number == "One") result_ = 1;
            else if (number == "two" || number == "Two") result_ = 2;
            else if (number == "three" || number == "Three") result_ = 3;
            else if (number == "four" || number == "Four") result_ = 4;
            else if (number == "five" || number == "Five") result_ = 5;
            else if (number == "six" || number == "Six") result_ = 6;
            else if (number == "seven" || number == "Seven") result_ = 7;
            else if (number == "eight" || number == "Eight") result_ = 8;
            else if (number == "nine" || number == "Nine") result_ = 9;
            else throw new Exception("Uknown number! Try again");
        }

        public WordToDigit()
        {
            Console.Write("Enter number in words from 0 to 9: ");
            number_ = Console.ReadLine();
            Transfer(number_);
        }
        public override string ToString()
        {
            return $"Result: {result_}\n";
        }


    }
}
