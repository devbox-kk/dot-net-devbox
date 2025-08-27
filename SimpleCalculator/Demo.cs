using System;

namespace SimpleCalculator
{
    /// <summary>
    /// MathUtilsクラスとPersonクラスの機能をデモンストレーションするクラス
    /// </summary>
    public static class Demo
    {
        /// <summary>
        /// MathUtilsクラスの各機能をデモンストレーションします
        /// </summary>
        public static void RunMathUtilsDemo()
        {
            Console.WriteLine("=== MathUtils クラスのデモンストレーション ===");
            Console.WriteLine();

            try
            {
                // 基本的な数学関数
                Console.WriteLine("【基本的な数学関数】");
                Console.WriteLine($"16 の平方根: {MathUtils.SquareRoot(16)}");
                Console.WriteLine($"2 の 3 乗: {MathUtils.Power(2, 3)}");
                Console.WriteLine($"-5 の絶対値: {MathUtils.Absolute(-5)}");
                Console.WriteLine();

                // パーセンテージ計算
                Console.WriteLine("【パーセンテージ計算】");
                Console.WriteLine($"25 / 100 = {MathUtils.CalculatePercentage(25, 100)}%");
                Console.WriteLine();

                // 階乗計算
                Console.WriteLine("【階乗計算】");
                Console.WriteLine($"5! = {MathUtils.Factorial(5)}");
                Console.WriteLine($"0! = {MathUtils.Factorial(0)}");
                Console.WriteLine();

                // 最大公約数と最小公倍数
                Console.WriteLine("【最大公約数・最小公倍数】");
                int a = 12, b = 8;
                Console.WriteLine($"{a} と {b} の最大公約数: {MathUtils.GreatestCommonDivisor(a, b)}");
                Console.WriteLine($"{a} と {b} の最小公倍数: {MathUtils.LeastCommonMultiple(a, b)}");
                Console.WriteLine();

                // 面積計算
                Console.WriteLine("【面積計算】");
                Console.WriteLine($"半径 5 の円の面積: {MathUtils.CircleArea(5):F2}");
                Console.WriteLine($"底辺 6、高さ 4 の三角形の面積: {MathUtils.TriangleArea(6, 4)}");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"エラーが発生しました: {ex.Message}");
            }
        }

        /// <summary>
        /// Personクラスの機能をデモンストレーションします
        /// </summary>
        public static void RunPersonDemo()
        {
            Console.WriteLine("=== Person クラスのデモンストレーション ===");
            Console.WriteLine();

            try
            {
                // Personオブジェクトの作成
                var person = new Person("田中太郎", 25);
                Console.WriteLine("【Person オブジェクトの作成】");
                person.DisplayInfo();
                Console.WriteLine();

                // 趣味の追加
                Console.WriteLine("【趣味の管理】");
                person.AddHobby("読書");
                person.AddHobby("映画鑑賞");
                person.AddHobby("プログラミング");
                person.AddHobby("読書"); // 重複追加のテスト
                Console.WriteLine();

                // 情報の再表示
                Console.WriteLine("【更新された情報】");
                person.DisplayInfo();
                Console.WriteLine();

                // 誕生日
                Console.WriteLine("【誕生日】");
                person.HaveBirthday();
                Console.WriteLine();

                // 年齢グループ
                Console.WriteLine($"年齢グループ: {person.GetAgeGroup()}");
                Console.WriteLine($"成人かどうか: {(person.IsAdult() ? "はい" : "いいえ")}");
                Console.WriteLine();

                // Studentクラスのデモ
                Console.WriteLine("=== Student クラス（継承）のデモンストレーション ===");
                var student = new Student("佐藤花子", 20, "東京大学", "コンピュータサイエンス");
                student.DisplayInfo();
                Console.WriteLine();

                student.AddHobby("数学");
                student.Study("アルゴリズム");
                student.UpdateGPA(3.8);
                Console.WriteLine();

                Console.WriteLine("【Student の最終情報】");
                student.DisplayInfo();
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"エラーが発生しました: {ex.Message}");
            }
        }

        /// <summary>
        /// デモプログラム全体を実行します
        /// </summary>
        public static void RunAllDemos()
        {
            RunMathUtilsDemo();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine();
            RunPersonDemo();
            
            Console.WriteLine("デモンストレーションが完了しました。");
            Console.WriteLine("Enterキーを押して終了してください...");
            Console.ReadLine();
        }
    }
}
