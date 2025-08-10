namespace ABC
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.nudColonySize = new System.Windows.Forms.NumericUpDown();
            this.nudMaxIterations = new System.Windows.Forms.NumericUpDown();
            this.nudLimit = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new System.Windows.Forms.Button();
            this.chartConvergence = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblBestResult = new System.Windows.Forms.Label();
            this.lblBestVariables = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudColonySize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxIterations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartConvergence)).BeginInit();
            this.SuspendLayout();
            // 
            // nudColonySize
            // 
            this.nudColonySize.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudColonySize.Location = new System.Drawing.Point(151, 89);
            this.nudColonySize.Name = "nudColonySize";
            this.nudColonySize.Size = new System.Drawing.Size(169, 26);
            this.nudColonySize.TabIndex = 0;
            this.nudColonySize.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // nudMaxIterations
            // 
            this.nudMaxIterations.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudMaxIterations.Location = new System.Drawing.Point(151, 121);
            this.nudMaxIterations.Name = "nudMaxIterations";
            this.nudMaxIterations.Size = new System.Drawing.Size(169, 26);
            this.nudMaxIterations.TabIndex = 0;
            this.nudMaxIterations.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // nudLimit
            // 
            this.nudLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudLimit.Location = new System.Drawing.Point(151, 153);
            this.nudLimit.Name = "nudLimit";
            this.nudLimit.Size = new System.Drawing.Size(169, 26);
            this.nudLimit.TabIndex = 0;
            this.nudLimit.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnStart.Location = new System.Drawing.Point(653, 246);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(128, 51);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Başlat";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // chartConvergence
            // 
            chartArea2.Name = "ChartArea1";
            this.chartConvergence.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartConvergence.Legends.Add(legend2);
            this.chartConvergence.Location = new System.Drawing.Point(336, 12);
            this.chartConvergence.Name = "chartConvergence";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "f(x)";
            this.chartConvergence.Series.Add(series2);
            this.chartConvergence.Size = new System.Drawing.Size(300, 300);
            this.chartConvergence.TabIndex = 2;
            this.chartConvergence.Text = "chart1";
            // 
            // lblBestResult
            // 
            this.lblBestResult.AutoSize = true;
            this.lblBestResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBestResult.Location = new System.Drawing.Point(648, 86);
            this.lblBestResult.Name = "lblBestResult";
            this.lblBestResult.Size = new System.Drawing.Size(0, 25);
            this.lblBestResult.TabIndex = 3;
            // 
            // lblBestVariables
            // 
            this.lblBestVariables.AutoSize = true;
            this.lblBestVariables.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBestVariables.Location = new System.Drawing.Point(648, 156);
            this.lblBestVariables.Name = "lblBestVariables";
            this.lblBestVariables.Size = new System.Drawing.Size(0, 25);
            this.lblBestVariables.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(27, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Koloni Boyutu : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(13, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "İterasyon Sayısı : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(40, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Limit Değeri : ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 323);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblBestVariables);
            this.Controls.Add(this.lblBestResult);
            this.Controls.Add(this.chartConvergence);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.nudLimit);
            this.Controls.Add(this.nudMaxIterations);
            this.Controls.Add(this.nudColonySize);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudColonySize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxIterations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartConvergence)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudColonySize;
        private System.Windows.Forms.NumericUpDown nudMaxIterations;
        private System.Windows.Forms.NumericUpDown nudLimit;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartConvergence;
        private System.Windows.Forms.Label lblBestResult;
        private System.Windows.Forms.Label lblBestVariables;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

