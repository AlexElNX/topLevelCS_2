using System.Data;

namespace dz4
{
    internal class InternationalPassport
    {
        string fullName_ { get; set; }
        string dateOfBirth_ { get; set; }
        string passportNumber_ {get; set;}
        string issueDate_ {get; set;}
        string nationality_ { get; set;} 
        public InternationalPassport()
        {
            enter();
        }

        void enter()
        {
            Console.Write("Enter your full name: ");
            fullName_ = Console.ReadLine();
            Console.Write("Enter your date of birth: ");
            dateOfBirth_ = Console.ReadLine();
            if (DateTime.TryParse(dateOfBirth_, out DateTime dateOfBirth))
            {
                if (dateOfBirth > DateTime.Today) throw new Exception("The date of birth cannot be later than today! Try again");
                else if(dateOfBirth.Year < 1900) throw new Exception("Date of birth is too old! Try again");
            }
            else throw new Exception("Date must look like this: \"dd.mm.yyyy\"");
            Console.Write("Enter your nationality: ");
            nationality_ = Console.ReadLine();
            Console.Write("Enter passport number: ");
            passportNumber_ = Console.ReadLine();
            passportNumber_.ToUpper();
            if(passportNumber_.Length > 9) throw new Exception("The passport number cannot be that long! Try again");
            Console.Write("Enter issue date: ");
            issueDate_ = Console.ReadLine();
            if (DateTime.TryParse(issueDate_, out DateTime issueDate))
            {
                if (issueDate > DateTime.Today) throw new Exception("The issue date cannot be later than today! Try again");
                else if (issueDate.Year < 2015) throw new Exception("Issue date is too old! Try again");
            }
            else throw new Exception("Date must look like this: \"dd.mm.yyyy\"");
        }

        public override string ToString()
        {
            return $"InternationalPassport: \nFull name: {fullName_}\tDate of birth: {dateOfBirth_}\tNationality: {nationality_}\n" +
                $"Passport number: {passportNumber_}\tIssue date: {issueDate_}\n";
        }

    }
}
