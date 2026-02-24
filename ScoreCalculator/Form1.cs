using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScoreCalculator
{
    public partial class frmScoreCalculator : Form
    {
        //Declare class-level variables
        int scoreTotal = 0;
        int scoreCount = 0;

        public frmScoreCalculator()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Get the user input
            int score; // Declare a variable to hold the score
            bool isValid = int.TryParse(txtScore.Text, out score); // Try to parse the input

            if (isValid)
            {
                // Update the total and count
                scoreTotal += score;  // Add the score to the total
                scoreCount++;         // Increment the score count

                // Calculate the average
                int average = (int)scoreTotal / scoreCount;

                // Display results to corresponding text boxes
                txtScoreTotal.Text = scoreTotal.ToString();
                txtScoreCount.Text = scoreCount.ToString();
                txtAverage.Text = average.ToString();

                // Clear the input field
                txtScore.Text = ""; // Clear the input text box
                txtScore.Focus();   // Move focus back to the input box
            }
            else
            {
                // Handle invalid input
                txtScore.Text = ""; // Clear the input text box
                txtScore.Focus(); // Move focus back to the input box
            }

        }

        private void btnClearScores_Click(object sender, EventArgs e)
        {
            txtScore.Text = "";
            txtScoreTotal.Text = "";
            txtScoreCount.Text = "";
            txtAverage.Text = "";
            txtScore.Focus();
        }
    }
}
