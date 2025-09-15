namespace WEEK4_IT11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // THIS IS A TEST CHANGE TO BE PUSHED ON A NEW BRANCH
            // IGNORE THIS COMMENT
            
            // ფერს უცვლის ფონს, ოღონდ მხოლოდ აკრეფილი ტექსტის უკან - დანარჩენი ფონი შავია
            // note: როგორც ჩანს, ფერი მხოლოდ შესრულებულ მოქმედებას მიყვება
            Console.BackgroundColor = ConsoleColor.Blue;

            // ეს ბრძანება ჭირდება, რომ მთლიანი ფონის ფერი შეცვალოს
            // note: როგორც ვხვდები, ეს ბრძანება მთელ კონსოლს გადაუვლის და ფერიც ბოლომდე მიყვება
            Console.Clear();

            // მომხმარებელს სთხოვს სახელის შეყვანას
            Console.WriteLine("Please, enter your NAME");
            // ქმნის ობიექტს, რომელიც მომხმარებლის აკრეფილ ტექსტს შეინახავს
            string name = Console.ReadLine();

            // მომხმარებელს სთხოვს გვარის შეყვანას
            Console.WriteLine("Please, enter your SURNAME");
            // ქმნის ობიექტს, რომელიც მომხმარებლის აკრეფილ ტექსტს შეინახავს
            string surname = Console.ReadLine();

            // წერს ფრაზას, რომელიც მომხმარებლის აკრეფილ ტექსტებს შეიცავს
            Console.WriteLine($"Hello {name} {surname}!");

            // აჩერებს კონსოლის ფანჯარას, მოქმედების დასრულების შემდეგ პირდაპირ რომ არ დაიხუროს
            // note: მეორე კომპიუტერზე მემგონი ოპციებში მაქვს რაღაც შეცვლილი და ეს ბრძანება არ ჭირდება ხოლმე
            Console.ReadKey();
        }
    }
}
