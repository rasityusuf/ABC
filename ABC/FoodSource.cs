using System;

namespace ABC
{
    public class FoodSource
    {
        /// Karar değişkenlerinin pozisyonları (x1, x2, ..., xn)
        public double[] Position { get; private set; }

        /// Fonksiyon değeri (Objective Function Value)
        public double FunctionValue { get; private set; }

        /// Uygunluk (fitness) değeri
        public double Fitness { get; private set; }

        /// Geliştirilemediği deneme sayısı
        public int TrialCount { get; set; }

        public FoodSource(int dimension)
        {
            Position = new double[dimension];
            TrialCount = 0;
        }
        /// Pozisyonu günceller ve fonksiyon ile fitness hesaplarını yapar
        public void Evaluate()
        {
            FunctionValue = ObjectiveFunction.Calculate(Position);
            Fitness = ObjectiveFunction.CalculateFitness(FunctionValue);
        }
        /// Yeni bir pozisyon atar ve istersek Evaluate çağırırız
        public void SetPosition(double[] newPosition)
        {
            if (newPosition.Length != Position.Length)
                throw new ArgumentException("Yeni pozisyon, boyutla uyuşmuyor.");

            Array.Copy(newPosition, Position, newPosition.Length);
        }
        /// Bu FoodSource'un derin kopyasını alır
        public FoodSource Clone()
        {
            var clone = new FoodSource(Position.Length);
            clone.SetPosition(this.Position);
            clone.Evaluate();
            clone.TrialCount = this.TrialCount;
            return clone;
        }
    }
}
