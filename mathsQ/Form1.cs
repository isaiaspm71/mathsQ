using System;
using System.Windows.Forms;

namespace mathsQ
{
    public partial class Form1 : Form
    {
        Random randomizer = new Random();

        int addNun1;
        int addNun2;

        int minusNum1;
        int minusNum2;

        int multiplyNum1;
        int multiplyNum2;

        int dividedNum1;
        int dividedNum2;

        int clock;

        private bool ChekcAnswer()
        {
            if ((((addNun1 + addNun2 == sum.Value)
                && (minusNum1 - minusNum2 == difference.Value))
                && (multiplyNum1 * multiplyNum2 == product.Value))
                && (dividedNum1 / dividedNum2 == quotient.Value))

                return true;
            else
                return false;


        }
        public Form1()
        {
            InitializeComponent();
        }

        public void StarQuiz()
        {
            // Suma
            addNun1 = randomizer.Next(51);
            addNun2 = randomizer.Next(51);
            plusLeftLabel.Text = addNun1.ToString();
            plusRightLabel.Text = addNun2.ToString();
            sum.Value = 0;

            // Resta
            minusNum1 = randomizer.Next(1, 101);
            minusNum2 = randomizer.Next(1, minusNum1);
            minusLeftLabel.Text = minusNum1.ToString();   
            minusRightLabel.Text = minusNum2.ToString();
            difference.Value = 0;

            // Multiplicación
            multiplyNum1 = randomizer.Next(2, 11);
            multiplyNum2 = randomizer.Next(2, 11);
            timesLeftLabel.Text = multiplyNum1.ToString();
            timesRightLabel.Text = multiplyNum2.ToString();
            product.Value = 0;

            // División (entera)
            dividedNum2 = randomizer.Next(2, 11);
            int temporaryQuotient = randomizer.Next(2, 11);
            dividedNum1 = dividedNum2 * temporaryQuotient;
            dividedLeftLabel.Text = dividedNum1.ToString();
            dividedRightLabel.Text = dividedNum2.ToString();
            quotient.Value = 0;

            // Temporizador
            clock = 30;
            timeLabel.Text = "30 seconds";
            timer1.Start();

            

        }

        private void starButton_Click(object sender, EventArgs e)
        {
            StarQuiz();
            starButton.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (clock > 0)
            {
                clock = clock - 1;
                timeLabel.Text = clock + " seconds";
            }
            else
            {
                timer1.Stop();

                // Importante: actualizar el label del tiempo,
                // NO el label de la multiplicación.
                timeLabel.Text = "Time's up!";

                MessageBox.Show("You didn't finish in time.", "Sorry!");

                // Rellenar respuestas correctas con las mismas variables mostradas
                sum.Value = addNun1 + addNun2;
                difference.Value = minusNum1 - minusNum2;
                product.Value = multiplyNum1 * multiplyNum2;
                quotient.Value = dividedNum1 / dividedNum2;

                starButton.Enabled = true;
            }
        }

        private void answer_Enter(object sender, EventArgs e)
        {
            // Select this whole answer in the NumericUpDonw control
            NumericUpDown answerBox = sender as NumericUpDown;

            if (answerBox != null)
            {
                int lengthOfAnswer = answerBox.Value.ToString().Length;
                answerBox.Select(0, lengthOfAnswer);
            }
        }
    }
}
