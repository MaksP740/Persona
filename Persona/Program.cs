namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ages = { 25, -5, 130, 50, 0, 120 };

            Console.WriteLine("========== ПЕРЕВІРКА ВІКУ ==========\n");

            foreach (int age in ages)
            {
                try
                {
                    Person person = new Person(age);
                    Console.WriteLine(person);
                }
                catch (InvalidAgeException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message} (введено {age})");
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }

    class InvalidAgeException : ArgumentException
    {
        public InvalidAgeException(string message)
            : base(message)
        {
        }
    }

    class Person
    {
        private int age;

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 0 || value > 120)
                {
                    throw new InvalidAgeException(
                        "Вік повинен бути в діапазоні від 0 до 120 років.");
                }

                age = value;
            }
        }

        public Person(int age)
        {
            Age = age;
        }

        public override string ToString()
        {
            return $"Person -> Age: {Age}";
        }
    }
}