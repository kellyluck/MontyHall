namespace MontyHall
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            numTrials = new NumericUpDown();
            lstLog = new ListBox();
            btnGo = new Button();
            btnQuit = new Button();
            lblTotalWins = new Label();
            lblPercentageWins = new Label();
            ((System.ComponentModel.ISupportInitialize)numTrials).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 28);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "# of trials";
            // 
            // numTrials
            // 
            numTrials.Location = new Point(119, 26);
            numTrials.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numTrials.Name = "numTrials";
            numTrials.Size = new Size(79, 27);
            numTrials.TabIndex = 2;
            numTrials.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(40, 78);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(329, 244);
            lstLog.TabIndex = 3;
            // 
            // btnGo
            // 
            btnGo.Location = new Point(294, 23);
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(75, 30);
            btnGo.TabIndex = 4;
            btnGo.Text = "Go";
            btnGo.UseVisualStyleBackColor = true;
            btnGo.Click += btnGo_Click;
            // 
            // btnQuit
            // 
            btnQuit.Location = new Point(294, 408);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(75, 30);
            btnQuit.TabIndex = 5;
            btnQuit.Text = "Quit";
            btnQuit.UseVisualStyleBackColor = true;
            btnQuit.Click += btnQuit_Click;
            // 
            // lblTotalWins
            // 
            lblTotalWins.AutoSize = true;
            lblTotalWins.Location = new Point(44, 339);
            lblTotalWins.Name = "lblTotalWins";
            lblTotalWins.Size = new Size(81, 20);
            lblTotalWins.TabIndex = 6;
            lblTotalWins.Text = "Total Wins:";
            // 
            // lblPercentageWins
            // 
            lblPercentageWins.AutoSize = true;
            lblPercentageWins.Location = new Point(44, 373);
            lblPercentageWins.Name = "lblPercentageWins";
            lblPercentageWins.Size = new Size(125, 20);
            lblPercentageWins.TabIndex = 7;
            lblPercentageWins.Text = "Percentage Wins: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(407, 450);
            Controls.Add(lblPercentageWins);
            Controls.Add(lblTotalWins);
            Controls.Add(btnQuit);
            Controls.Add(btnGo);
            Controls.Add(lstLog);
            Controls.Add(numTrials);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Monty Hall Problem simulator";
            ((System.ComponentModel.ISupportInitialize)numTrials).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numTrials;
        private ListBox lstLog;
        private Button btnGo;
        private Button btnQuit;
        private Label lblTotalWins;
        private Label lblPercentageWins;
    }
}
