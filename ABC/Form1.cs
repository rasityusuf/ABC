using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ABC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int colonySize = (int)nudColonySize.Value;
            int maxIter = (int)nudMaxIterations.Value;
            int limit = (int)nudLimit.Value;
            int dimension = 2;
            double lowerBound = -5;
            double upperBound = 5;

            ABCAlgorithm abc = new ABCAlgorithm(colonySize, dimension, maxIter, limit, lowerBound, upperBound);
            abc.Run();

            // Grafik çizimi
            chartConvergence.Series.Clear();
            chartConvergence.Series.Add("f(x)");
            chartConvergence.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

            for (int i = 0; i < abc.ConvergenceHistory.Count; i++)
            {
                chartConvergence.Series[0].Points.AddXY(i + 1, abc.ConvergenceHistory[i]);
            }

            // En iyi sonucu göster
            lblBestResult.Text = $"En iyi f(x): {abc.BestSolution.FunctionValue:F4}";
            lblBestVariables.Text = "x = [" + string.Join(", ", abc.BestSolution.Position.Select(p => p.ToString("F4"))) + "]";

        }
    }
}
