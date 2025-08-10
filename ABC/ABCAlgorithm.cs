using System;
using System.Collections.Generic;
using System.Linq;

namespace ABC
{
    public class ABCAlgorithm
    {
        private int foodNumber; // CS/2
        private int dimension;
        private int maxIterations;
        private int limit;
        private double lowerBound;
        private double upperBound;
        private FoodSource[] foodSources;
        private double[] probabilities;
        private Random random;

        public FoodSource BestSolution { get; private set; }
        public List<double> ConvergenceHistory { get; private set; }

        public ABCAlgorithm(int colonySize, int dimension, int maxIterations, int limit, double lowerBound, double upperBound)
        {
            this.foodNumber = colonySize / 2;
            this.dimension = dimension;
            this.maxIterations = maxIterations;
            this.limit = limit;
            this.lowerBound = lowerBound;
            this.upperBound = upperBound;

            foodSources = new FoodSource[foodNumber];
            probabilities = new double[foodNumber];
            ConvergenceHistory = new List<double>();
            random = new Random();
        }
        /// Başlangıç pozisyonlarını oluştur ve değerlendir
        public void Initialize()
        {
            for (int i = 0; i < foodNumber; i++)
            {
                foodSources[i] = new FoodSource(dimension);
                for (int j = 0; j < dimension; j++)
                {
                    foodSources[i].Position[j] = lowerBound + random.NextDouble() * (upperBound - lowerBound);
                }
                foodSources[i].Evaluate();
            }
            BestSolution = foodSources.OrderBy(f => f.FunctionValue).First().Clone();
        }
        public void SendEmployedBees()
        {
            for (int i = 0; i < foodNumber; i++)
            {
                // Yeni çözüm oluştur
                double[] newPosition = new double[dimension];
                Array.Copy(foodSources[i].Position, newPosition, dimension);

                int j = random.Next(dimension);

                int k;
                do
                {
                    k = random.Next(foodNumber);
                } while (k == i);
                double phi = (random.NextDouble() * 2) - 1;

                newPosition[j] = foodSources[i].Position[j] +
                                 phi * (foodSources[i].Position[j] - foodSources[k].Position[j]);

                // Sınır kontrolü
                newPosition[j] = Math.Max(lowerBound, Math.Min(upperBound, newPosition[j]));

                // Yeni pozisyonu değerlendirme
                double newFunctionValue = ObjectiveFunction.Calculate(newPosition);
                double newFitness = ObjectiveFunction.CalculateFitness(newFunctionValue);

                // Greedy Selection
                if (newFitness > foodSources[i].Fitness)
                {
                    foodSources[i].SetPosition(newPosition);
                    foodSources[i].Evaluate();
                    foodSources[i].TrialCount = 0;

                    // Best solution güncelle
                    if (foodSources[i].FunctionValue < BestSolution.FunctionValue)
                        BestSolution = foodSources[i].Clone();
                }
                else
                {
                    foodSources[i].TrialCount++;
                }
            }
        }
        public void CalculateProbabilities()
        {
            double totalFitness = foodSources.Sum(f => f.Fitness);

            for (int i = 0; i < foodNumber; i++)
            {
                probabilities[i] = foodSources[i].Fitness / totalFitness;
            }
        }
        public void SendOnlookerBees()
        {
            int i = 0;
            int t = 0;

            while (t < foodNumber)
            {
                double r = random.NextDouble(); // [0,1] aralığında rastgele sayı
                if (r < probabilities[i])
                {
                    t++;

                    double[] newPosition = new double[dimension];
                    Array.Copy(foodSources[i].Position, newPosition, dimension);

                    int j = random.Next(dimension);

                    int k;
                    do
                    {
                        k = random.Next(foodNumber);
                    } while (k == i);

                    double phi = (random.NextDouble() * 2) - 1;

                    newPosition[j] = foodSources[i].Position[j] +
                                     phi * (foodSources[i].Position[j] - foodSources[k].Position[j]);

                    newPosition[j] = Math.Max(lowerBound, Math.Min(upperBound, newPosition[j]));

                    double newFunctionValue = ObjectiveFunction.Calculate(newPosition);
                    double newFitness = ObjectiveFunction.CalculateFitness(newFunctionValue);

                    if (newFitness > foodSources[i].Fitness)
                    {
                        foodSources[i].SetPosition(newPosition);
                        foodSources[i].Evaluate();
                        foodSources[i].TrialCount = 0;

                        if (foodSources[i].FunctionValue < BestSolution.FunctionValue)
                            BestSolution = foodSources[i].Clone();
                    }
                    else
                    {
                        foodSources[i].TrialCount++;
                    }
                }

                i++;
                if (i >= foodNumber)
                    i = 0;
            }
        }
        public void SendScoutBees()
        {
            for (int i = 0; i < foodNumber; i++)
            {
                if (foodSources[i].TrialCount >= limit)
                {
                    // Yeni rastgele pozisyon üret
                    for (int j = 0; j < dimension; j++)
                    {
                        foodSources[i].Position[j] = lowerBound + random.NextDouble() * (upperBound - lowerBound);
                    }

                    foodSources[i].Evaluate();
                    foodSources[i].TrialCount = 0;

                    // Best çözüm güncelle
                    if (foodSources[i].FunctionValue < BestSolution.FunctionValue)
                        BestSolution = foodSources[i].Clone();
                }
            }
        }
        public void Run()
        {
            Initialize();
            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                SendEmployedBees();
                CalculateProbabilities();
                SendOnlookerBees();
                SendScoutBees();

                ConvergenceHistory.Add(BestSolution.FunctionValue);
            }
        }
    }
}
