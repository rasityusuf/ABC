using System;

namespace ABC
{
    public static class ObjectiveFunction
    {
        /// Sphere fonksiyonu: f(x) = x1^2 + x2^2 + ... + xn^2
        public static double Calculate(double[] position)
        {
            double sum = 0;
            for (int i = 0; i < position.Length; i++)
            {
                sum += position[i] * position[i];
            }
            return sum;
        }
        /// Fitness değeri, minimizasyon için hesaplanır.
        public static double CalculateFitness(double functionValue)
        {
            if (functionValue >= 0)
                return 1.0 / (1.0 + functionValue);
            else
                return 1.0 + Math.Abs(functionValue); // negatif değer olursa (genelde olmaz ama güvenlik için)
        }
    }
}
