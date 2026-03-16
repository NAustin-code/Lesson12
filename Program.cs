namespace Lesson12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //12.1 Pick the type
            // Choose the best type for each piece of data:

            //string customerName = "Ava";
            //int itemsInCart = 3;
            //decimal priceOfItem = 199.99m;  // decimal is best for money
            //bool isUserLoggedIn = true;

            //Console.WriteLine("Customer Name: " + customerName);
            //Console.WriteLine("Items In Cart: " + itemsInCart);
            //Console.WriteLine("Price Of Item: " + priceOfItem);
            //Console.WriteLine("Is User Logged In: " + isUserLoggedIn);

            //Console.WriteLine();
            //Console.WriteLine("Press Enter to exit...");
            //Console.ReadKey();




            //12.2 Variables drill
            //Console.Write("Enter your first name: ");
            //string firstName = Console.ReadLine();

            //Console.Write("Enter your last name: ");
            //string lastName = Console.ReadLine();

            //Console.Write("Enter your age: ");
            //int age = int.Parse(Console.ReadLine());

            //Console.Write("Enter your height in meters (e.g., 1.82): ");
            //double height = double.Parse(Console.ReadLine());

            //Console.WriteLine();
            //Console.WriteLine("---- Your Details ----");
            //Console.WriteLine("First Name: " + firstName);
            //Console.WriteLine("Last Name: " + lastName);
            //Console.WriteLine("Age: " + age);
            //Console.WriteLine("Height: " + height + "m");

            //Console.WriteLine();
            //Console.WriteLine("Press Enter to exit...");
            //Console.ReadLine();





            //12.3 Simple calculator (no validation yet)
            //Console.Write("Enter the first number: ");
            //double num1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter the second number: ");
            //double num2 = double.Parse(Console.ReadLine());

            //double sum = num1 + num2;
            //double difference = num1 - num2;
            //double product = num1 * num2;
            //double quotient = num1 / num2; // assumes num2 isn't zero (validation comes later)

            //Console.WriteLine();
            //Console.WriteLine("---- Results ----");
            //Console.WriteLine("Sum: " + sum);
            //Console.WriteLine("Difference: " + difference);
            //Console.WriteLine("Product: " + product);
            //Console.WriteLine("Quotient: " + quotient);

            //Console.WriteLine();
            //Console.WriteLine("Press Enter to exit...");
            //Console.ReadLine();




            //12.4 BMI calculator
            //Console.Write("Enter your weight in kg: ");
            //double weight = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter your height in meters: ");
            //double height = Convert.ToDouble(Console.ReadLine());

            //double bmi = weight / (height * height);

            //Console.WriteLine();
            //Console.WriteLine($"Your BMI is: {bmi:F2}");

            //Console.WriteLine();
            //Console.WriteLine("Press Enter to exit...");
            //Console.ReadLine();







            //12.5 calculate final mark
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();

            Console.Write("Enter Test 1 mark: ");
            double test1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Test 2 mark: ");
            double test2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Exam mark: ");
            double exam = Convert.ToDouble(Console.ReadLine());

            double finalMark = (test1 * 0.25) + (test2 * 0.25) + (exam * 0.50);

            Console.WriteLine();
            Console.WriteLine("--- Student Details ---");
            Console.WriteLine($"Name: {studentName}");
            Console.WriteLine($"Test 1: {test1:F2}");
            Console.WriteLine($"Test 2: {test2:F2}");
            Console.WriteLine($"Exam: {exam:F2}");
            Console.WriteLine($"Final Mark: {finalMark:F2}");

            Console.WriteLine();
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();

        }
    }
}
