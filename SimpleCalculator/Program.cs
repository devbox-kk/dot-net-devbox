using System;

namespace SimpleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== .NET 練習用アプリケーション ===");
            Console.WriteLine("学習したい内容を選択してください:");
            Console.WriteLine("1. 対話型計算機");
            Console.WriteLine("2. クラス機能のデモンストレーション");
            Console.WriteLine("3. 終了");
            Console.Write("選択 (1-3): ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    RunCalculator();
                    break;
                case "2":
                    Demo.RunAllDemos();
                    break;
                case "3":
                    Console.WriteLine("アプリケーションを終了します。");
                    break;
                default:
                    Console.WriteLine("無効な選択です。");
                    break;
            }
        }

        static void RunCalculator()
        {
            Console.WriteLine();
            Console.WriteLine("=== シンプル計算機アプリ ===");
            Console.WriteLine("基本的な四則演算ができます");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("操作を選択してください:");
                Console.WriteLine("1. 足し算 (+)");
                Console.WriteLine("2. 引き算 (-)");
                Console.WriteLine("3. 掛け算 (*)");
                Console.WriteLine("4. 割り算 (/)");
                Console.WriteLine("5. 終了");
                Console.Write("選択 (1-5): ");

                string choice = Console.ReadLine() ?? "";

                if (choice == "5")
                {
                    Console.WriteLine("計算機を終了します。ありがとうございました！");
                    break;
                }

                if (!IsValidChoice(choice))
                {
                    Console.WriteLine("無効な選択です。1-5の数字を入力してください。");
                    Console.WriteLine();
                    continue;
                }

                // 数値の入力
                double num1 = GetNumber("最初の数値を入力してください: ");
                double num2 = GetNumber("2番目の数値を入力してください: ");

                // 計算の実行
                double result = PerformCalculation(choice, num1, num2);
                
                // 結果の表示
                string operation = GetOperationSymbol(choice);
                Console.WriteLine($"結果: {num1} {operation} {num2} = {result}");
                Console.WriteLine();
            }
        }

        static bool IsValidChoice(string choice)
        {
            return choice == "1" || choice == "2" || choice == "3" || choice == "4";
        }

        static double GetNumber(string prompt)
        {
            double number;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                
                if (double.TryParse(input, out number))
                {
                    return number;
                }
                
                Console.WriteLine("有効な数値を入力してください。");
            }
        }

        static double PerformCalculation(string choice, double num1, double num2)
        {
            switch (choice)
            {
                case "1":
                    return Add(num1, num2);
                case "2":
                    return Subtract(num1, num2);
                case "3":
                    return Multiply(num1, num2);
                case "4":
                    return Divide(num1, num2);
                default:
                    throw new ArgumentException("無効な操作です");
            }
        }

        static string GetOperationSymbol(string choice)
        {
            return choice switch
            {
                "1" => "+",
                "2" => "-",
                "3" => "*",
                "4" => "/",
                _ => "?"
            };
        }

        // 四則演算のメソッド
        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("警告: ゼロで割ることはできません。結果は無限大です。");
                return double.PositiveInfinity;
            }
            return a / b;
        }
    }
}
