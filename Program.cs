namespace test
{
    internal class Program
    {

        static void Main(string[] args)
        {

            Student s1 = new Student("Gamal", 1, "cairo", 29, -5);
            Console.WriteLine($"Welcom : {s1.Name}");
            Console.WriteLine("------------------------------------------------------");
            s1.Name = "Khaled"; // set new name  --> I can Edit on Name Becaue it is not private 

            Console.WriteLine(s1.Name); // get current name
            Console.WriteLine(s1.Id);
            Console.WriteLine(s1.Address);
            Console.WriteLine(s1.Grade);
            Console.WriteLine(s1.Age);
            //------------------------------------------------------//
            if (s1.Name == "ali")
            {
                Console.WriteLine("Done");
            }
            //------------------------------------------------------//
            Console.WriteLine("------------------------------------------------------");
            Student s2 = new Student("Ali", 2, "alex", 25, 3.9);
            Console.WriteLine($"Welcom : {s2.Name}");
            Console.WriteLine(s2.Name);
            Console.WriteLine(s2.Id);
            Console.WriteLine(s2.Address);
            Console.WriteLine(s2.Grade);
            Console.WriteLine(s2.Age);

        }

    }
}
