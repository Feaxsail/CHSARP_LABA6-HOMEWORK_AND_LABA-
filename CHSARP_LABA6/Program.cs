//try {
//    Console.WriteLine("Введите первое число");
//    int x = Convert.ToInt32(Console.ReadLine());
//    Console.WriteLine("Введите второе число");
//    int y = int.Parse(Console.ReadLine());
//    Console.WriteLine(x/y);
//} catch (DivideByZeroException ex){
//    Console.WriteLine($"Ошибкa: {ex}");
//} catch (FormatException ex) {
//    Console.WriteLine($"Ошибкa: {ex}");
//}catch (Exception ex) {
//    Console.WriteLine($"Ошибкa: {ex}");
//}

//try {
//    Console.Write("Введите первое число: ");
//    double num1 = Convert.ToInt32(Console.ReadLine());
//    Console.Write("Введите второе число: ");
//    double num2 = Convert.ToInt32(Console.ReadLine());
//    Console.Write("Введите знак опреации (*, /, -, +): ");
//    string? znak = Console.ReadLine();
//    double res = 0;
//    switch (znak) {
//    case "+": res = num1 + num2; break;
//    case "-": res = num1 - num2; break;
//    case "*": res = num1 * num2; break;
//    case "/": 
//            if(num2 == 0) {
//                throw new DivideByZeroException ("Нельзя делить на 0");
//            }
//            res = num1 / num2; break;
//    default: Console.WriteLine("Не известная операция"); break;
//    }
//    Console.WriteLine($"result = {res}");
//} catch (FormatException ex) { Console.WriteLine(ex.Message); 
//}  catch (DivideByZeroException ex) { Console.WriteLine(ex.Message); 
//} catch (Exception ex) { Console.WriteLine(ex.Message); }

//int num = 12;
//Console.WriteLine(num.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());

//int age = int.Parse("27");
//DateTime birthday = DateTime.Parse("4 July 1980");
//Console.WriteLine($"I was born {age} years ago.");
//Console.WriteLine($"My birthday is {birthday}.");
//Console.WriteLine($"My birthday is {birthday:D}.");

//int count = int.Parse("abc");

//using System.Threading.Channels;

//Console.Write("какой макс. балл по дисциплинам? ");
//string? input = Console.ReadLine();
//if(int.TryParse(input, out int count)) {
//    Console.WriteLine($"Это {count} баллов.");
//}
//else {
//    Console.WriteLine("Некорректный ввод.");
//}

//Console.Write("Введите сумму: ");
//string? amount = Console.ReadLine();
//try {
//    decimal amountValue = decimal.Parse(amount);
//} catch(FormatException) when (amount.Contains("$")) {
//    Console.WriteLine("В суммах нельзя использовать знак доллора!");
//} catch(FormatException) {
//    Console.WriteLine("Суммы должны содержать только цифры!");
//}

//int x = int.MaxValue - 1;
//Console.WriteLine($"Initial value: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");

//checked {
//    int x = int.MaxValue - 1;
//    Console.WriteLine($"Initial value: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//}

//try {
//    checked {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//    }
//}catch(OverflowException ex) {
//    Console.WriteLine("The code overflowed.......");
//}

//static double Add(double a, double b) {
//    return a + b; //Преднамеренная ошибка!
//}
//double a = 4.5;
//double b = 2.5;
//double answer = Add(a, b);
//Console.WriteLine($"{a}+{b} = {answer}");
//Console.WriteLine("Нажмите ENTER чтобы продолжить");
//Console.ReadLine();

// ============================= HOMEWORK =====================================================
// Задание 1: Консольный калькулятор
//try
//{
//    while (true)
//    {
//        Console.Write("Введите первое число или exit: ");
//        string num = Console.ReadLine().ToLower();
//        if (num == "exit")
//            break;
//        double num1 = Convert.ToDouble(num);
//        Console.Write("Введите второе число: ");
//        double num2 = Convert.ToDouble(Console.ReadLine());
//        Console.Write("Введите знак операции (+, -, *, /, ^): ");
//        string? znak = Console.ReadLine();
//        double res = 0;
//        switch (znak)
//        {
//            case "+":
//                res = num1 + num2;
//                Console.WriteLine($"Результат: {num1} + {num2} = {res}");
//                break;
//            case "-":
//                res = num1 - num2;
//                Console.WriteLine($"Результат: {num1} - {num2} = {res}");
//                break;
//            case "*":
//                res = num1 * num2;
//                Console.WriteLine($"Результат: {num1} * {num2} = {res}");
//                break;
//            case "/":
//                if (num2 == 0)
//                {
//                    throw new DivideByZeroException("Нельзя делить на 0");
//                }
//                res = num1 / num2;
//                Console.WriteLine($"Результат: {num1} / {num2} = {res}");
//                break;
//            case "^":
//                res = Math.Pow(num1, num2);
//                Console.WriteLine($"Результат: {num1} ^ {num2} = {res}");
//                break;
//            default:
//                Console.WriteLine("Неизвестная операция");
//                break;
//        }
//    }
//}
//catch (FormatException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);


//}
// Задание 3
//Console.Write("Введите первое число: ");
//double num1 = Convert.ToDouble(Console.ReadLine());
//double num2;
//do
//{
//    Console.Write("Введите второе число: ");
//    num2 = Convert.ToDouble(Console.ReadLine());
//    if (num2 == 0)
//    {
//        Console.Write("Делить на 0 нельзя. Повтори: ");
//    }
//} while (num2 == 0);
//Console.WriteLine($"{num1} / {num2} = {num1 / num2}");


// Задание 4
//double validNumber;
//while (true)
//{
//    try
//    {
//        Console.Write("Введите число: ");
//        string input = Console.ReadLine();
//        if (string.IsNullOrEmpty(input))
//        {
//            throw new FormatException("Пустая строка не допустима!");
//        }
//        validNumber = Convert.ToDouble(input);
//        break;
//    }
//    catch (FormatException ex)
//    {
//        Console.WriteLine($"Ошибка: {ex.Message}");
//        Console.WriteLine("Пожалуйста, введите корректное число.");
//    }
//}
//Console.WriteLine($"Вы ввели корректное число: {validNumber}");

// Задание 5: Отладка калькулятора с ошибками
//try
//{
//    Console.Write("Введите первое число: ");
//    double x = Convert.ToInt32(Console.ReadLine()); // Ошибка: Convert.ToInt32 вместо ToDouble
//    Console.Write("Введите второе число: ");
//    double y = Convert.ToInt32(Console.ReadLine()); // Ошибка: Convert.ToInt32 вместо ToDouble
//    Console.Write("Введите знак операции (+, -, *, /): ");
//    string? oper = Console.ReadLine();
//    double result = 0;
//    switch (oper)
//    {
//        case "+": result = x + y; break;
//        case "-": result = y - x; break; // Ошибка: неверный порядок переменных
//        case "*": result = x * y; break;
//        case "/":
//            result = x / y; // Ошибка: нет проверки на ноль
//            break;
//        default: Console.WriteLine("Не известная операция"); break;
//    }
//    Console.WriteLine($"result = {result}");
//}
//catch (FormatException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//// !!!ИСПРАВЛЕННАЯ ВЕРСИЯ!!! Задания 5 
//try
//{
//    Console.Write("Введите первое число: ");
//    double x = Convert.ToDouble(Console.ReadLine()); // ИСПРАВЛЕНО: ToDouble вместо ToInt32
//    Console.Write("Введите второе число: ");
//    double y = Convert.ToDouble(Console.ReadLine()); // ИСПРАВЛЕНО: ToDouble вместо ToInt32
//    Console.Write("Введите знак операции (+, -, *, /): ");
//    string? oper = Console.ReadLine();
//    double result = 0;
//    switch (oper)
//    {
//        case "+": result = x + y; break;
//        case "-": result = x - y; break; // ИСПРАВЛЕНО: правильный порядок x - y
//        case "*": result = x * y; break;
//        case "/":
//            if (y == 0) // ИСПРАВЛЕНО: добавлена проверка на ноль
//                throw new DivideByZeroException("Нельзя делить на ноль!");
//            result = x / y;
//            break;
//        default: Console.WriteLine("Не известная операция"); break;
//    }
//    Console.WriteLine($"result = {result}");
//}
//catch (FormatException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
        
    

        
    



