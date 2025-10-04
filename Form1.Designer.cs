namespace Space_Stone_Paper_Scissors
{
    partial class frmSpaceStonePaperScissors
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lblPlayerChoice = new System.Windows.Forms.Label();
            this.btnPaper = new System.Windows.Forms.Button();
            this.btnScissors = new System.Windows.Forms.Button();
            this.btnStone = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.lblComputerChoice = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblFinalResult = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblComputerScore = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPlayerScore = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblRoundNumber = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.pbComputerChoice = new System.Windows.Forms.PictureBox();
            this.pbPlayerChoice = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbComputerChoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerChoice)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkKhaki;
            this.label1.Location = new System.Drawing.Point(32, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(272, 45);
            this.label1.TabIndex = 5;
            this.label1.Text = "Player Choice";
            // 
            // lblPlayerChoice
            // 
            this.lblPlayerChoice.AutoSize = true;
            this.lblPlayerChoice.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayerChoice.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayerChoice.ForeColor = System.Drawing.Color.DarkKhaki;
            this.lblPlayerChoice.Location = new System.Drawing.Point(61, 250);
            this.lblPlayerChoice.Name = "lblPlayerChoice";
            this.lblPlayerChoice.Size = new System.Drawing.Size(197, 45);
            this.lblPlayerChoice.TabIndex = 7;
            this.lblPlayerChoice.Text = "Unknown";
            // 
            // btnPaper
            // 
            this.btnPaper.BackColor = System.Drawing.Color.Transparent;
            this.btnPaper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPaper.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaper.FlatAppearance.BorderSize = 0;
            this.btnPaper.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaper.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaper.ForeColor = System.Drawing.Color.Navy;
            this.btnPaper.Location = new System.Drawing.Point(137, 516);
            this.btnPaper.Name = "btnPaper";
            this.btnPaper.Size = new System.Drawing.Size(100, 100);
            this.btnPaper.TabIndex = 2;
            this.btnPaper.Tag = "Paper";
            this.btnPaper.UseVisualStyleBackColor = false;
            this.btnPaper.Click += new System.EventHandler(this.btnPaper_Click);
            // 
            // btnScissors
            // 
            this.btnScissors.BackColor = System.Drawing.Color.Transparent;
            this.btnScissors.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnScissors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnScissors.FlatAppearance.BorderSize = 0;
            this.btnScissors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScissors.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScissors.ForeColor = System.Drawing.Color.Navy;
            this.btnScissors.Location = new System.Drawing.Point(252, 516);
            this.btnScissors.Name = "btnScissors";
            this.btnScissors.Size = new System.Drawing.Size(100, 100);
            this.btnScissors.TabIndex = 1;
            this.btnScissors.Tag = "Scissors";
            this.btnScissors.UseVisualStyleBackColor = false;
            this.btnScissors.Click += new System.EventHandler(this.btnScissors_Click);
            // 
            // btnStone
            // 
            this.btnStone.BackColor = System.Drawing.Color.Transparent;
            this.btnStone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStone.FlatAppearance.BorderSize = 0;
            this.btnStone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStone.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStone.ForeColor = System.Drawing.Color.Navy;
            this.btnStone.Location = new System.Drawing.Point(18, 516);
            this.btnStone.Name = "btnStone";
            this.btnStone.Size = new System.Drawing.Size(100, 100);
            this.btnStone.TabIndex = 0;
            this.btnStone.Tag = "Stone";
            this.btnStone.UseVisualStyleBackColor = false;
            this.btnStone.Click += new System.EventHandler(this.btnStone_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkKhaki;
            this.label3.Location = new System.Drawing.Point(902, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(339, 45);
            this.label3.TabIndex = 8;
            this.label3.Text = "Computer Choice";
            // 
            // lblComputerChoice
            // 
            this.lblComputerChoice.AutoSize = true;
            this.lblComputerChoice.BackColor = System.Drawing.Color.Transparent;
            this.lblComputerChoice.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComputerChoice.ForeColor = System.Drawing.Color.DarkKhaki;
            this.lblComputerChoice.Location = new System.Drawing.Point(943, 250);
            this.lblComputerChoice.Name = "lblComputerChoice";
            this.lblComputerChoice.Size = new System.Drawing.Size(197, 45);
            this.lblComputerChoice.TabIndex = 9;
            this.lblComputerChoice.Text = "Unknown";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe Print", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label5.Location = new System.Drawing.Point(427, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 65);
            this.label5.TabIndex = 10;
            this.label5.Text = "Final";
            // 
            // lblFinalResult
            // 
            this.lblFinalResult.AutoSize = true;
            this.lblFinalResult.BackColor = System.Drawing.Color.Transparent;
            this.lblFinalResult.Font = new System.Drawing.Font("Segoe Print", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalResult.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblFinalResult.Location = new System.Drawing.Point(424, 352);
            this.lblFinalResult.Name = "lblFinalResult";
            this.lblFinalResult.Size = new System.Drawing.Size(0, 65);
            this.lblFinalResult.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkKhaki;
            this.label2.Location = new System.Drawing.Point(902, 341);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(342, 45);
            this.label2.TabIndex = 14;
            this.label2.Text = "Computer Score :";
            // 
            // lblComputerScore
            // 
            this.lblComputerScore.AutoSize = true;
            this.lblComputerScore.BackColor = System.Drawing.Color.Transparent;
            this.lblComputerScore.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComputerScore.ForeColor = System.Drawing.Color.DarkKhaki;
            this.lblComputerScore.Location = new System.Drawing.Point(1239, 344);
            this.lblComputerScore.Name = "lblComputerScore";
            this.lblComputerScore.Size = new System.Drawing.Size(40, 42);
            this.lblComputerScore.TabIndex = 15;
            this.lblComputerScore.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkKhaki;
            this.label4.Location = new System.Drawing.Point(32, 341);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(275, 45);
            this.label4.TabIndex = 16;
            this.label4.Text = "Player Score :";
            // 
            // lblPlayerScore
            // 
            this.lblPlayerScore.AutoSize = true;
            this.lblPlayerScore.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayerScore.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayerScore.ForeColor = System.Drawing.Color.DarkKhaki;
            this.lblPlayerScore.Location = new System.Drawing.Point(303, 345);
            this.lblPlayerScore.Name = "lblPlayerScore";
            this.lblPlayerScore.Size = new System.Drawing.Size(40, 42);
            this.lblPlayerScore.TabIndex = 17;
            this.lblPlayerScore.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkKhaki;
            this.label6.Location = new System.Drawing.Point(32, 435);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(180, 45);
            this.label6.TabIndex = 18;
            this.label6.Text = "Choose :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe Print", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label7.Location = new System.Drawing.Point(484, 245);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(157, 65);
            this.label7.TabIndex = 19;
            this.label7.Text = "Results";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe Print", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label8.Location = new System.Drawing.Point(418, 298);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(244, 65);
            this.label8.TabIndex = 20;
            this.label8.Text = "---------";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkKhaki;
            this.label9.Location = new System.Drawing.Point(503, 623);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(165, 45);
            this.label9.TabIndex = 22;
            this.label9.Text = "Round :";
            // 
            // lblRoundNumber
            // 
            this.lblRoundNumber.AutoSize = true;
            this.lblRoundNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblRoundNumber.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoundNumber.ForeColor = System.Drawing.Color.DarkKhaki;
            this.lblRoundNumber.Location = new System.Drawing.Point(665, 623);
            this.lblRoundNumber.Name = "lblRoundNumber";
            this.lblRoundNumber.Size = new System.Drawing.Size(44, 45);
            this.lblRoundNumber.TabIndex = 23;
            this.lblRoundNumber.Text = "1";
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.Transparent;
            this.btnRestart.FlatAppearance.BorderSize = 0;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRestart.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestart.ForeColor = System.Drawing.Color.DarkKhaki;
            this.btnRestart.Location = new System.Drawing.Point(1124, 578);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(137, 46);
            this.btnRestart.TabIndex = 24;
            this.btnRestart.Text = "Restart";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // pbComputerChoice
            // 
            this.pbComputerChoice.BackColor = System.Drawing.Color.Transparent;
            this.pbComputerChoice.Image = global::Space_Stone_Paper_Scissors.Properties.Resources.Unknown;
            this.pbComputerChoice.Location = new System.Drawing.Point(910, 99);
            this.pbComputerChoice.Name = "pbComputerChoice";
            this.pbComputerChoice.Size = new System.Drawing.Size(264, 119);
            this.pbComputerChoice.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbComputerChoice.TabIndex = 13;
            this.pbComputerChoice.TabStop = false;
            // 
            // pbPlayerChoice
            // 
            this.pbPlayerChoice.BackColor = System.Drawing.Color.Transparent;
            this.pbPlayerChoice.Image = global::Space_Stone_Paper_Scissors.Properties.Resources.Unknown;
            this.pbPlayerChoice.Location = new System.Drawing.Point(40, 99);
            this.pbPlayerChoice.Name = "pbPlayerChoice";
            this.pbPlayerChoice.Size = new System.Drawing.Size(264, 119);
            this.pbPlayerChoice.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPlayerChoice.TabIndex = 12;
            this.pbPlayerChoice.TabStop = false;
            // 
            // frmSpaceStonePaperScissors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkKhaki;
            this.ClientSize = new System.Drawing.Size(1310, 702);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.lblRoundNumber);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblPlayerScore);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblComputerScore);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pbComputerChoice);
            this.Controls.Add(this.pbPlayerChoice);
            this.Controls.Add(this.lblFinalResult);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblComputerChoice);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPlayerChoice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnPaper);
            this.Controls.Add(this.btnScissors);
            this.Controls.Add(this.btnStone);
            this.ForeColor = System.Drawing.Color.Transparent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmSpaceStonePaperScissors";
            this.Text = "Space Stone-Paper-Scissors";
            this.Load += new System.EventHandler(this.frmSpaceStonePaperScissors_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbComputerChoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerChoice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStone;
        private System.Windows.Forms.Button btnScissors;
        private System.Windows.Forms.Button btnPaper;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPlayerChoice;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblComputerChoice;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblFinalResult;
        private System.Windows.Forms.PictureBox pbPlayerChoice;
        private System.Windows.Forms.PictureBox pbComputerChoice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblComputerScore;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPlayerScore;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblRoundNumber;
        private System.Windows.Forms.Button btnRestart;
    }
}

