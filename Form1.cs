using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MathGame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private Random random = new Random();
        enum enGameLevel {NotDefined=0, Easy=1,Middle=2,Hard=3,Mix=4};
        enum enOperationType { NotDefined = 0, Add =1,Subtract=2,Multiply=3,Division=4,Mix=5};
        enGameLevel GameLevel=0;
        enOperationType OperationType=0;
        byte NumberOfQuestions;
        byte NumberOfRightAnswers=0;
        bool IsOperationMixed = false;
        private void btnHard_Click(object sender, EventArgs e)
        {
            GameLevel = enGameLevel.Hard;
        }

        private void btnMiddle_Click(object sender, EventArgs e)
        {
            GameLevel = enGameLevel.Middle;
        }

        private void btnEasy_Click(object sender, EventArgs e)
        {
            GameLevel = enGameLevel.Easy;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            NumberOfQuestions =Convert.ToByte(numericUpDown1.Value);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pnlGameSettings.Visible = true;
            PnlFinalResults.Visible = false;
        }

        private void btnMix_Click(object sender, EventArgs e)
        {
            GameLevel = enGameLevel.Mix;
        }
        void CheckOperationType()
        {
            IsOperationMixed = false;
            if (rbAdd.Checked)
                OperationType = enOperationType.Add;
            else if(rbSubtract.Checked)
                OperationType = enOperationType.Subtract;
            else if(rbMultiply.Checked)
                OperationType = enOperationType.Multiply;
            else if(rbDivision.Checked)
                OperationType = enOperationType.Division;
            else if(rbMix.Checked)
            {
                OperationType = enOperationType.Mix;
                IsOperationMixed = true;
            }
        }
        void GenerateRandomNumber(ref int Number1,ref int Number2)
        {
            switch (GameLevel)
            {
                case enGameLevel.Easy:
                    Number1= random.Next(1,10);
                    Number2 = random.Next(1, 10);
                    break;
                case enGameLevel.Middle:
                    Number1= random.Next(11,20);
                    Number2 = random.Next(11, 20);
                    break;
                case enGameLevel.Hard:
                    Number1 = random.Next(21, 100);
                    Number2 = random.Next(21, 100);
                    break;
                case enGameLevel.Mix:
                    Number1 = random.Next(1, 100);
                    Number2 = random.Next(1, 100);
                    break;
                default:
                    Number1 = random.Next(1, 100);
                    Number2 = random.Next(1, 100);
                    break;
            }
        }
        int Result;
        string GameLevelAsText()
        {
            switch (GameLevel)
            {
                case enGameLevel.Easy:
                    return "Easy";
                case enGameLevel.Middle:
                    return "Middle";
                case enGameLevel.Hard:
                    return "Hard";
                case enGameLevel.Mix:
                    return "Mix";
                default: return "";
            }
        }

        string OperationsTypeAsText()
        {
            if (IsOperationMixed)
                return "Mix";
            switch(OperationType)
            {
                case enOperationType.Add:
                    return "Addition";
                case enOperationType.Subtract:
                    return "Subtraction";
                case enOperationType.Multiply:
                    return "Multiplication";
                case enOperationType.Division:
                    return "Division";
                default: return "";
            }
        }
        void ShowExpression(int Number1,int Number2)
        {
            switch (OperationType)
            {
                case enOperationType.Add:
                    lbQuestionBox.Text = Number1.ToString()+"+"+Number2.ToString()+"=";
                    Result= Number1+ Number2;
                    break;
                case enOperationType.Subtract:
                    lbQuestionBox.Text = Number1.ToString() + "-" + Number2.ToString() + "=";
                    Result = Number1 - Number2;
                    break;
                case enOperationType.Multiply:
                    lbQuestionBox.Text = Number1.ToString() + "×" + Number2.ToString() + "=";
                    Result = Number1 * Number2;
                    break;
                case enOperationType.Division:
                    lbQuestionBox.Text = Number1.ToString() + "/" + Number2.ToString() + "=";
                    Result = Number1 / Number2;
                    break;
                
            }
        }
        byte QuestionIndicator=1;

        void ShowTotalResults()
        {
            PnlFinalResults.Visible = true;
            lbFinalResults.Text = "Final Results is ";
            if (NumberOfRightAnswers >= (NumberOfQuestions / 2.0))
                pbxFinalResult.Image = Properties.Resources.Pass ;
            else
                pbxFinalResult.Image = Properties.Resources.Fail;
            lbFinalResults.Text += "\n\n\n\n Questions Level: " +
             GameLevelAsText() + " \nOperations Type: " + OperationsTypeAsText() + 
             "\nNumber of right answers: "+NumberOfRightAnswers.ToString()+
             "\nNumber of wrong answers: "+(NumberOfQuestions-NumberOfRightAnswers);
        }

        void ShowQuestion()
        {
            btnNext.Enabled = false;
            if (QuestionIndicator <= NumberOfQuestions)
            {
                lbProgressIndicator.Text = "Question : "+QuestionIndicator.ToString() + "/" + numericUpDown1.Value.ToString();
                int Number1 = 0,Number2 = 0;
                if (IsOperationMixed)
                    OperationType = (enOperationType)random.Next(1, 5);
                GenerateRandomNumber(ref Number1,ref Number2);
                ShowExpression(Number1,Number2);
                 
            }
           

        }
        void CheckAnswer()
        {
            int Answer = 0;
            if (!int.TryParse(txtAnswer.Text.Trim(), out Answer))
            {
                MessageBox.Show("Invalid entry,you must enter a number","Invalid entry",MessageBoxButtons.OK,MessageBoxIcon.Error);
                txtAnswer.Enabled = true;
                return;
            }
            if (Result == Answer)
            {
                NumberOfRightAnswers++;
                lbCheckAnswer.ForeColor = Color.Green;
                lbCheckAnswer.Text = "True";
            }
            else
            {
                lbCheckAnswer.ForeColor = Color.Red;
                lbCheckAnswer.Text = "False,the right answer is:"+Result.ToString();
               
            }

            if (QuestionIndicator == NumberOfQuestions)
            {
                btnNext.Enabled = false;
                ShowTotalResults();
                return;
            }
            btnNext.Enabled = true;
        }
        private void btnStartGame_Click(object sender, EventArgs e)
        {

            if (numericUpDown1.Value > 0 &&
                  GameLevel != 0 && OperationType != 0)
            {
                pnlGameSettings.Visible = false;
                ShowQuestion();
            }
            else
                MessageBox.Show("Please complete game settings!");
            
            
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            lbCheckAnswer.Text = "";
            txtAnswer.Text = "";
            txtAnswer.Enabled = true;
            QuestionIndicator++;
            ShowQuestion();
        }

        private void rbAdd_CheckedChanged(object sender, EventArgs e)
        {
            CheckOperationType();
        }

        private void rbSubtract_CheckedChanged(object sender, EventArgs e)
        {
            CheckOperationType();
        }

        private void rbMultiply_CheckedChanged(object sender, EventArgs e)
        {
            CheckOperationType();
        }

        private void rbDivision_CheckedChanged(object sender, EventArgs e)
        {
            CheckOperationType();
        }

        private void rbMix_CheckedChanged(object sender, EventArgs e)
        {
            CheckOperationType();
        }

        private void btnCheckAnswer_Click(object sender, EventArgs e)
        {
            txtAnswer.Enabled = false;
            CheckAnswer();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            PnlFinalResults.Visible = false;
            OperationType = 0;
            GameLevel = 0;
            NumberOfQuestions = 0;
            NumberOfRightAnswers = 0;
            numericUpDown1.Value = 0;
            pnlGameSettings.Visible = true;
            IsOperationMixed = false;
            QuestionIndicator = 1;
            btnNext.Enabled = false;
            txtAnswer.Enabled = true;
            txtAnswer.Clear();
            lbQuestionBox.Text = "";

            rbAdd.Checked = false;
            rbSubtract.Checked = false;
            rbMultiply.Checked = false;
            rbDivision.Checked = false;
            rbMix.Checked = false;
            lbCheckAnswer.Text = "";
        }
    }
}
