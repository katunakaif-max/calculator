namespace КЖ_калькулятор
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool working = true;

            while (working)
            {
                Console.WriteLine("Введите первое число:");
                int a = int.Parse(Console.ReadLine());

                Console.WriteLine("Введите второе число:");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("Выберите операцию (+, -, *, /, %):");
                char op = Console.ReadKey().KeyChar;
                Console.WriteLine();

                switch (op)
                {
                    case '+':
                        PrintResult(a, b, op, Add(a, b));
                        break;
                    case '-':
                        PrintResult(a, b, op, Sub(a, b));
                        break;
                    case '*':
                        PrintResult(a, b, op, Mul(a, b));
                        break;
                    case '/':
                        if (b == 0)
                            Console.WriteLine("Ошибка: деление на ноль невозможно.");
                        else
                            Console.WriteLine($"Результат: {a} / {b} = {(double)a / b}");
                        break;
                    case '%':
                        if (b == 0)
                            Console.WriteLine("Ошибка: деление на ноль невозможно.");
                        else
                            PrintResult(a, b, op, Mod(a, b));
                        break;
                    default:
                        Console.WriteLine("Неизвестная операция.");
                        break;
                }

                Console.WriteLine("\nХотите выполнить еще одну операцию? (да / нет)");
                string answer = Console.ReadLine().ToLower();

                if (answer != "да")
                    working = false;

                Console.WriteLine();
            }

            Console.WriteLine("Работа завершена. До свидания!");
        }

        // Методы операций
        static int Add(int x, int y) => x + y;
        static int Sub(int x, int y) => x - y;
        static int Mul(int x, int y) => x * y;
        static int Mod(int x, int y) => x % y;

        // Метод вывода
        static void PrintResult(int x, int y, char op, double result)
        {
            Console.WriteLine($"Результат: {x} {op} {y} = {result}");
        }
    }
    
}
