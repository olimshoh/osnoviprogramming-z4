namespace ArrayProcessing
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnCompute;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.Label lblOutput;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnCompute = new System.Windows.Forms.Button();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.lblInput = new System.Windows.Forms.Label();
            this.lblOutput = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblInput
            this.lblInput.Text = "Введите целые числа (ненулевые, не менее 3-х) через пробел или запятую:";
            this.lblInput.Location = new System.Drawing.Point(12, 15);
            this.lblInput.Size = new System.Drawing.Size(460, 30);

            // txtInput
            this.txtInput.Location = new System.Drawing.Point(12, 50);
            this.txtInput.Size = new System.Drawing.Size(460, 23);

            // btnCompute
            this.btnCompute.Text = "Вычислить массив B";
            this.btnCompute.Location = new System.Drawing.Point(12, 85);
            this.btnCompute.Size = new System.Drawing.Size(150, 30);
            this.btnCompute.UseVisualStyleBackColor = true;
            this.btnCompute.Click += new System.EventHandler(this.BtnCompute_Click);

            // lblOutput
            this.lblOutput.Text = "Результирующий массив B:";
            this.lblOutput.Location = new System.Drawing.Point(12, 130);
            this.lblOutput.Size = new System.Drawing.Size(460, 20);

            // txtOutput
            this.txtOutput.Location = new System.Drawing.Point(12, 155);
            this.txtOutput.Size = new System.Drawing.Size(460, 60);
            this.txtOutput.Multiline = true;
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.BackColor = System.Drawing.Color.White;

            // Form1
            this.ClientSize = new System.Drawing.Size(484, 261);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.btnCompute);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblInput);
            this.Controls.Add(this.lblOutput);
            this.Text = "Обработка массива";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}