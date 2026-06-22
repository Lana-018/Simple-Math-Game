namespace MathGame
{
    partial class Form1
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
            this.btnEasy = new System.Windows.Forms.Button();
            this.btnMiddle = new System.Windows.Forms.Button();
            this.btnHard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.rbAdd = new System.Windows.Forms.RadioButton();
            this.rbSubtract = new System.Windows.Forms.RadioButton();
            this.rbMix = new System.Windows.Forms.RadioButton();
            this.rbDivision = new System.Windows.Forms.RadioButton();
            this.rbMultiply = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbProgressIndicator = new System.Windows.Forms.Label();
            this.lbQuestionBox = new System.Windows.Forms.Label();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.btnMix = new System.Windows.Forms.Button();
            this.btnStartGame = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lbCheckAnswer = new System.Windows.Forms.Label();
            this.btnCheckAnswer = new System.Windows.Forms.Button();
            this.pnlGameSettings = new System.Windows.Forms.Panel();
            this.lbFinalResults = new System.Windows.Forms.Label();
            this.pbxFinalResult = new System.Windows.Forms.PictureBox();
            this.PnlFinalResults = new System.Windows.Forms.Panel();
            this.btnRestart = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.pnlGameSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFinalResult)).BeginInit();
            this.PnlFinalResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnEasy
            // 
            this.btnEasy.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnEasy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEasy.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEasy.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnEasy.Location = new System.Drawing.Point(60, 152);
            this.btnEasy.Name = "btnEasy";
            this.btnEasy.Size = new System.Drawing.Size(160, 63);
            this.btnEasy.TabIndex = 0;
            this.btnEasy.Text = "Easy";
            this.btnEasy.UseVisualStyleBackColor = false;
            this.btnEasy.Click += new System.EventHandler(this.btnEasy_Click);
            // 
            // btnMiddle
            // 
            this.btnMiddle.BackColor = System.Drawing.Color.Gold;
            this.btnMiddle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMiddle.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMiddle.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnMiddle.Location = new System.Drawing.Point(269, 152);
            this.btnMiddle.Name = "btnMiddle";
            this.btnMiddle.Size = new System.Drawing.Size(160, 63);
            this.btnMiddle.TabIndex = 1;
            this.btnMiddle.Text = "Medium";
            this.btnMiddle.UseVisualStyleBackColor = false;
            this.btnMiddle.Click += new System.EventHandler(this.btnMiddle_Click);
            // 
            // btnHard
            // 
            this.btnHard.BackColor = System.Drawing.Color.DarkRed;
            this.btnHard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHard.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHard.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnHard.Location = new System.Drawing.Point(478, 152);
            this.btnHard.Name = "btnHard";
            this.btnHard.Size = new System.Drawing.Size(160, 63);
            this.btnHard.TabIndex = 2;
            this.btnHard.Text = "Hard";
            this.btnHard.UseVisualStyleBackColor = false;
            this.btnHard.Click += new System.EventHandler(this.btnHard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.GhostWhite;
            this.label1.Location = new System.Drawing.Point(26, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Select game level:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.GhostWhite;
            this.label2.Location = new System.Drawing.Point(40, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(399, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "How many questions do you want to answer?";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.ForeColor = System.Drawing.Color.Navy;
            this.numericUpDown1.Location = new System.Drawing.Point(44, 58);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(129, 20);
            this.numericUpDown1.TabIndex = 5;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // rbAdd
            // 
            this.rbAdd.AutoSize = true;
            this.rbAdd.Location = new System.Drawing.Point(16, 33);
            this.rbAdd.Name = "rbAdd";
            this.rbAdd.Size = new System.Drawing.Size(54, 23);
            this.rbAdd.TabIndex = 6;
            this.rbAdd.TabStop = true;
            this.rbAdd.Text = "Add";
            this.rbAdd.UseVisualStyleBackColor = true;
            this.rbAdd.CheckedChanged += new System.EventHandler(this.rbAdd_CheckedChanged);
            // 
            // rbSubtract
            // 
            this.rbSubtract.AutoSize = true;
            this.rbSubtract.Location = new System.Drawing.Point(16, 65);
            this.rbSubtract.Name = "rbSubtract";
            this.rbSubtract.Size = new System.Drawing.Size(84, 23);
            this.rbSubtract.TabIndex = 7;
            this.rbSubtract.TabStop = true;
            this.rbSubtract.Text = "Subtract";
            this.rbSubtract.UseVisualStyleBackColor = true;
            this.rbSubtract.CheckedChanged += new System.EventHandler(this.rbSubtract_CheckedChanged);
            // 
            // rbMix
            // 
            this.rbMix.AutoSize = true;
            this.rbMix.Location = new System.Drawing.Point(16, 134);
            this.rbMix.Name = "rbMix";
            this.rbMix.Size = new System.Drawing.Size(53, 23);
            this.rbMix.TabIndex = 8;
            this.rbMix.TabStop = true;
            this.rbMix.Text = "Mix";
            this.rbMix.UseVisualStyleBackColor = true;
            this.rbMix.CheckedChanged += new System.EventHandler(this.rbMix_CheckedChanged);
            // 
            // rbDivision
            // 
            this.rbDivision.AutoSize = true;
            this.rbDivision.Location = new System.Drawing.Point(16, 111);
            this.rbDivision.Name = "rbDivision";
            this.rbDivision.Size = new System.Drawing.Size(132, 23);
            this.rbDivision.TabIndex = 9;
            this.rbDivision.TabStop = true;
            this.rbDivision.Text = "Integer division";
            this.rbDivision.UseVisualStyleBackColor = true;
            this.rbDivision.CheckedChanged += new System.EventHandler(this.rbDivision_CheckedChanged);
            // 
            // rbMultiply
            // 
            this.rbMultiply.AutoSize = true;
            this.rbMultiply.Location = new System.Drawing.Point(16, 88);
            this.rbMultiply.Name = "rbMultiply";
            this.rbMultiply.Size = new System.Drawing.Size(84, 23);
            this.rbMultiply.TabIndex = 10;
            this.rbMultiply.TabStop = true;
            this.rbMultiply.Text = "Multiply";
            this.rbMultiply.UseVisualStyleBackColor = true;
            this.rbMultiply.CheckedChanged += new System.EventHandler(this.rbMultiply_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbAdd);
            this.groupBox1.Controls.Add(this.rbMultiply);
            this.groupBox1.Controls.Add(this.rbSubtract);
            this.groupBox1.Controls.Add(this.rbDivision);
            this.groupBox1.Controls.Add(this.rbMix);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.GhostWhite;
            this.groupBox1.Location = new System.Drawing.Point(44, 248);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(177, 181);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Select operation type:";
            // 
            // lbProgressIndicator
            // 
            this.lbProgressIndicator.AutoSize = true;
            this.lbProgressIndicator.BackColor = System.Drawing.Color.Transparent;
            this.lbProgressIndicator.Font = new System.Drawing.Font("Times New Roman", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProgressIndicator.ForeColor = System.Drawing.Color.Teal;
            this.lbProgressIndicator.Location = new System.Drawing.Point(287, 57);
            this.lbProgressIndicator.Name = "lbProgressIndicator";
            this.lbProgressIndicator.Size = new System.Drawing.Size(95, 24);
            this.lbProgressIndicator.TabIndex = 12;
            this.lbProgressIndicator.Text = "Question:";
            // 
            // lbQuestionBox
            // 
            this.lbQuestionBox.AutoSize = true;
            this.lbQuestionBox.BackColor = System.Drawing.Color.Transparent;
            this.lbQuestionBox.Font = new System.Drawing.Font("Times New Roman", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuestionBox.ForeColor = System.Drawing.Color.DarkRed;
            this.lbQuestionBox.Location = new System.Drawing.Point(287, 130);
            this.lbQuestionBox.Name = "lbQuestionBox";
            this.lbQuestionBox.Size = new System.Drawing.Size(95, 24);
            this.lbQuestionBox.TabIndex = 13;
            this.lbQuestionBox.Text = "Question:";
            // 
            // txtAnswer
            // 
            this.txtAnswer.Location = new System.Drawing.Point(234, 213);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Size = new System.Drawing.Size(148, 20);
            this.txtAnswer.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(69, 212);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 19);
            this.label3.TabIndex = 15;
            this.label3.Text = "Write your answer:";
            // 
            // btnMix
            // 
            this.btnMix.BackColor = System.Drawing.Color.DarkOrange;
            this.btnMix.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMix.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMix.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnMix.Location = new System.Drawing.Point(687, 152);
            this.btnMix.Name = "btnMix";
            this.btnMix.Size = new System.Drawing.Size(160, 63);
            this.btnMix.TabIndex = 16;
            this.btnMix.Text = "Mix";
            this.btnMix.UseVisualStyleBackColor = false;
            this.btnMix.Click += new System.EventHandler(this.btnMix_Click);
            // 
            // btnStartGame
            // 
            this.btnStartGame.BackColor = System.Drawing.Color.CadetBlue;
            this.btnStartGame.Font = new System.Drawing.Font("Times New Roman", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartGame.ForeColor = System.Drawing.Color.White;
            this.btnStartGame.Location = new System.Drawing.Point(349, 307);
            this.btnStartGame.Name = "btnStartGame";
            this.btnStartGame.Size = new System.Drawing.Size(224, 73);
            this.btnStartGame.TabIndex = 17;
            this.btnStartGame.Text = "Start Game";
            this.btnStartGame.UseVisualStyleBackColor = false;
            this.btnStartGame.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Gainsboro;
            this.btnNext.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.DarkRed;
            this.btnNext.Location = new System.Drawing.Point(62, 304);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(142, 44);
            this.btnNext.TabIndex = 18;
            this.btnNext.Text = "Next Question";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lbCheckAnswer
            // 
            this.lbCheckAnswer.AutoSize = true;
            this.lbCheckAnswer.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckAnswer.Font = new System.Drawing.Font("Times New Roman", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckAnswer.Location = new System.Drawing.Point(259, 250);
            this.lbCheckAnswer.Name = "lbCheckAnswer";
            this.lbCheckAnswer.Size = new System.Drawing.Size(0, 24);
            this.lbCheckAnswer.TabIndex = 19;
            // 
            // btnCheckAnswer
            // 
            this.btnCheckAnswer.BackColor = System.Drawing.Color.Gainsboro;
            this.btnCheckAnswer.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckAnswer.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCheckAnswer.Location = new System.Drawing.Point(62, 244);
            this.btnCheckAnswer.Name = "btnCheckAnswer";
            this.btnCheckAnswer.Size = new System.Drawing.Size(142, 41);
            this.btnCheckAnswer.TabIndex = 20;
            this.btnCheckAnswer.Text = "Check answer";
            this.btnCheckAnswer.UseVisualStyleBackColor = false;
            this.btnCheckAnswer.Click += new System.EventHandler(this.btnCheckAnswer_Click);
            // 
            // pnlGameSettings
            // 
            this.pnlGameSettings.BackColor = System.Drawing.Color.Teal;
            this.pnlGameSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pnlGameSettings.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlGameSettings.Controls.Add(this.groupBox1);
            this.pnlGameSettings.Controls.Add(this.numericUpDown1);
            this.pnlGameSettings.Controls.Add(this.label2);
            this.pnlGameSettings.Controls.Add(this.btnEasy);
            this.pnlGameSettings.Controls.Add(this.btnStartGame);
            this.pnlGameSettings.Controls.Add(this.btnMix);
            this.pnlGameSettings.Controls.Add(this.btnMiddle);
            this.pnlGameSettings.Controls.Add(this.btnHard);
            this.pnlGameSettings.Controls.Add(this.label1);
            this.pnlGameSettings.Location = new System.Drawing.Point(28, 57);
            this.pnlGameSettings.Name = "pnlGameSettings";
            this.pnlGameSettings.Size = new System.Drawing.Size(918, 488);
            this.pnlGameSettings.TabIndex = 21;
            // 
            // lbFinalResults
            // 
            this.lbFinalResults.AutoSize = true;
            this.lbFinalResults.BackColor = System.Drawing.Color.Transparent;
            this.lbFinalResults.Font = new System.Drawing.Font("Times New Roman", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFinalResults.ForeColor = System.Drawing.Color.Teal;
            this.lbFinalResults.Location = new System.Drawing.Point(65, 48);
            this.lbFinalResults.Name = "lbFinalResults";
            this.lbFinalResults.Size = new System.Drawing.Size(15, 24);
            this.lbFinalResults.TabIndex = 22;
            this.lbFinalResults.Text = ".";
            // 
            // pbxFinalResult
            // 
            this.pbxFinalResult.BackColor = System.Drawing.Color.Transparent;
            this.pbxFinalResult.Location = new System.Drawing.Point(125, 86);
            this.pbxFinalResult.Name = "pbxFinalResult";
            this.pbxFinalResult.Size = new System.Drawing.Size(100, 50);
            this.pbxFinalResult.TabIndex = 23;
            this.pbxFinalResult.TabStop = false;
            // 
            // PnlFinalResults
            // 
            this.PnlFinalResults.BackColor = System.Drawing.Color.Azure;
            this.PnlFinalResults.Controls.Add(this.btnRestart);
            this.PnlFinalResults.Controls.Add(this.pbxFinalResult);
            this.PnlFinalResults.Controls.Add(this.lbFinalResults);
            this.PnlFinalResults.Location = new System.Drawing.Point(465, 280);
            this.PnlFinalResults.Name = "PnlFinalResults";
            this.PnlFinalResults.Size = new System.Drawing.Size(467, 251);
            this.PnlFinalResults.TabIndex = 24;
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.Azure;
            this.btnRestart.BackgroundImage = global::MathGame.Properties.Resources.restart__;
            this.btnRestart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.Location = new System.Drawing.Point(345, 188);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(107, 47);
            this.btnRestart.TabIndex = 25;
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MathGame.Properties.Resources.math;
            this.ClientSize = new System.Drawing.Size(979, 557);
            this.Controls.Add(this.pnlGameSettings);
            this.Controls.Add(this.btnCheckAnswer);
            this.Controls.Add(this.lbCheckAnswer);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAnswer);
            this.Controls.Add(this.lbQuestionBox);
            this.Controls.Add(this.lbProgressIndicator);
            this.Controls.Add(this.PnlFinalResults);
            this.Name = "Form1";
            this.Text = "Math Game";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlGameSettings.ResumeLayout(false);
            this.pnlGameSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFinalResult)).EndInit();
            this.PnlFinalResults.ResumeLayout(false);
            this.PnlFinalResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEasy;
        private System.Windows.Forms.Button btnMiddle;
        private System.Windows.Forms.Button btnHard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.RadioButton rbAdd;
        private System.Windows.Forms.RadioButton rbSubtract;
        private System.Windows.Forms.RadioButton rbMix;
        private System.Windows.Forms.RadioButton rbDivision;
        private System.Windows.Forms.RadioButton rbMultiply;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbProgressIndicator;
        private System.Windows.Forms.Label lbQuestionBox;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button btnMix;
        private System.Windows.Forms.Button btnStartGame;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lbCheckAnswer;
        private System.Windows.Forms.Button btnCheckAnswer;
        private System.Windows.Forms.Panel pnlGameSettings;
        private System.Windows.Forms.Label lbFinalResults;
        private System.Windows.Forms.PictureBox pbxFinalResult;
        private System.Windows.Forms.Panel PnlFinalResults;
        private System.Windows.Forms.Button btnRestart;
    }
}

