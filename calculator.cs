using System;

namespace ClassicCalculator
{
    class Calc
    {
        private double mem;

        public double Add(double a, double b) => a + b;
        public double Sub(double a, double b) => a - b;
        public double Mul(double a, double b) => a * b;
        public double Div(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Деление на ноль невозможно");
            return a / b;
        }

        public double Mod(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Деление на ноль невозможно");
            return a % b;
        }

        public double Reciprocal(double a)
        {
            if (a == 0) throw new DivideByZeroException("Невозможно вычислить 1/0");
            return 1 / a;
        }

        public double Pow(double a, double b) => Math.Pow(a, b);

        public double Sqrt(double a)
        {
            if (a < 0) throw new ArgumentException("Нельзя извлечь корень из отрицательного числа");
            return Math.Sqrt(a);
        }

        public void MPlus(double val) => mem += val;
        public void MMinus(double val) => mem -= val;
        public double MR() => mem;
        public void ClearMem() => mem = 0;
    }

    class Program
    {
        static void Main()
        {
            Calc calc = new Calc();
            
            Console.WriteLine("===Rалькулятор ===");
            Console.WriteLine("Операции: +, -, *, /, %, ^, sqrt, 1/x, M+, M-, MR, C, CE");
            Console.WriteLine("Примеры: 5 + 3 | 4 ^ 2 | sqrt 16 | 1/x 4 | M+ 100 | MR | C | CE");
            Console.WriteLine("----------------------------------");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input)) continue;
                if (input.ToLower() == "exit") break;

                try
                {
                    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length == 1)
                    {
                        string cmd = parts[0].ToUpper();
                        if (cmd == "C")
                        {
                            calc.ClearMem();
                            Console.WriteLine("Калькулятор сброшен (память = 0).");
                            continue;
                        }
                        else if (cmd == "CE")
                        {
                            Console.WriteLine("Текущий ввод сброшен.");
                            continue;
                        }
                        else if (cmd == "MR")
                        {
                            Console.WriteLine("= " + calc.MR());
                            continue;
                        }
                        throw new Exception("Неизвестная команда");
                    }

                    double res = 0;

                    if (parts.Length == 3)
                    {
                        double a = double.Parse(parts[0]);
                        string op = parts[1];
                        double b = double.Parse(parts[2]);

                        res = op switch
                        {
                            "+" => calc.Add(a, b),
                            "-" => calc.Sub(a, b),
                            "*" => calc.Mul(a, b),
                            "/" => calc.Div(a, b),
                            "%" => calc.Mod(a, b),
                            "^" => calc.Pow(a, b),
                            _ => throw new Exception("Неизвестная операция")
                        };
                        Console.WriteLine("= " + res);
                    }
                    else if (parts.Length == 2)
                    {
                        string op = parts[0];
                        double a = double.Parse(parts[1]);

                        if (op == "1/x")
                        {
                            res = calc.Reciprocal(a);
                            Console.WriteLine("= " + res);
                        }
                        else if (op.ToLower() == "sqrt")
                        {
                            res = calc.Sqrt(a);
                            Console.WriteLine("= " + res);
                        }
                        else if (op == "M+")
                        {
                            calc.MPlus(a);
                            Console.WriteLine("= " + calc.MR());
                        }
                        else if (op == "M-")
                        {
                            calc.MMinus(a);
                            Console.WriteLine("= " + calc.MR());
                        }
                        else
                        {
                            throw new Exception("Неизвестная операция");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Неверный формат ввода.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введено не число.");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }
    }
}