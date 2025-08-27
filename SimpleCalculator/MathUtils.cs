using System;

namespace SimpleCalculator
{
    /// <summary>
    /// 数学的な計算を行うユーティリティクラス
    /// 静的メソッドを使用して様々な計算機能を提供
    /// </summary>
    public static class MathUtils
    {
        /// <summary>
        /// 数値の平方根を計算します
        /// </summary>
        /// <param name="number">平方根を求める数値</param>
        /// <returns>平方根の値</returns>
        public static double SquareRoot(double number)
        {
            if (number < 0)
            {
                throw new ArgumentException("負の数の平方根は計算できません");
            }
            return Math.Sqrt(number);
        }

        /// <summary>
        /// 数値の累乗を計算します
        /// </summary>
        /// <param name="baseNumber">底</param>
        /// <param name="exponent">指数</param>
        /// <returns>累乗の結果</returns>
        public static double Power(double baseNumber, double exponent)
        {
            return Math.Pow(baseNumber, exponent);
        }

        /// <summary>
        /// 数値の絶対値を返します
        /// </summary>
        /// <param name="number">対象の数値</param>
        /// <returns>絶対値</returns>
        public static double Absolute(double number)
        {
            return Math.Abs(number);
        }

        /// <summary>
        /// パーセンテージを計算します
        /// </summary>
        /// <param name="part">部分</param>
        /// <param name="whole">全体</param>
        /// <returns>パーセンテージ</returns>
        public static double CalculatePercentage(double part, double whole)
        {
            if (whole == 0)
            {
                throw new ArgumentException("全体の値がゼロの場合、パーセンテージは計算できません");
            }
            return (part / whole) * 100;
        }

        /// <summary>
        /// 階乗を計算します（再帰を使用）
        /// </summary>
        /// <param name="n">階乗を計算する数値</param>
        /// <returns>階乗の結果</returns>
        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("負の数の階乗は計算できません");
            }
            if (n == 0 || n == 1)
            {
                return 1;
            }
            return n * Factorial(n - 1);
        }

        /// <summary>
        /// 最大公約数を計算します（ユークリッドの互除法）
        /// </summary>
        /// <param name="a">最初の数値</param>
        /// <param name="b">2番目の数値</param>
        /// <returns>最大公約数</returns>
        public static int GreatestCommonDivisor(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        /// <summary>
        /// 最小公倍数を計算します
        /// </summary>
        /// <param name="a">最初の数値</param>
        /// <param name="b">2番目の数値</param>
        /// <returns>最小公倍数</returns>
        public static int LeastCommonMultiple(int a, int b)
        {
            if (a == 0 || b == 0)
            {
                return 0;
            }
            return Math.Abs(a * b) / GreatestCommonDivisor(a, b);
        }

        /// <summary>
        /// 円の面積を計算します
        /// </summary>
        /// <param name="radius">半径</param>
        /// <returns>円の面積</returns>
        public static double CircleArea(double radius)
        {
            if (radius < 0)
            {
                throw new ArgumentException("半径は負の値にできません");
            }
            return Math.PI * radius * radius;
        }

        /// <summary>
        /// 三角形の面積を計算します（底辺と高さから）
        /// </summary>
        /// <param name="baseLength">底辺</param>
        /// <param name="height">高さ</param>
        /// <returns>三角形の面積</returns>
        public static double TriangleArea(double baseLength, double height)
        {
            if (baseLength < 0 || height < 0)
            {
                throw new ArgumentException("底辺と高さは負の値にできません");
            }
            return 0.5 * baseLength * height;
        }
    }
}
