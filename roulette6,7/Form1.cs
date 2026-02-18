using System.Windows.Forms;
using System;

namespace roulette6_7
{
    public partial class Form1 : Form
    {
        private delegate void UpdateUI(String txt);
        private UpdateUI updateUI;

        int Balance = 1000;
        string amountBet = "";
        string chosenBet = "";
        bool betting = false;
        public Form1()
        {
            InitializeComponent();

            foreach (Control control in this.panel1.Controls)
            {
                if (control.GetType() == typeof(Button) && control.Tag == "NumberBet")
                {
                    control.Click += NumberBet_Click;

                    int num = Convert.ToInt32(control.Text);

                    if ((num <= 10 && num >= 1 && num % 2 != 0) || (num <= 18 && num >= 11 && num % 2 == 0) || (num <= 28 && num >= 19 && num % 2 != 0) || (num <= 36 && num >= 29 && num % 2 == 0))
                    {
                        control.BackColor = Color.Red;
                        control.ForeColor = Color.White;
                    }
                    else
                    {
                        control.BackColor = Color.Black;
                        control.ForeColor = Color.White;
                    }
                }
            }

            updateUI = new UpdateUI(updateUiFunction);
        }

        private void updateUiFunction(String txt)
        {
            int num = Convert.ToInt32(txt);

            this.BetResult.Text = num.ToString();

            if ((num <= 10 && num >= 1 && num % 2 != 0) || (num <= 18 && num >= 11 && num % 2 == 0) || (num <= 28 && num >= 19 && num % 2 != 0) || (num <= 36 && num >= 29 && num % 2 == 0))
            {
                this.panel2.BackColor = Color.Red;
            }
            else
            {
                this.panel2.BackColor = Color.Black;
            }
        }

        private void NumberBet_Click(object sender, EventArgs e)
        {
            try
            {
                if (!betting)
                {
                    Button but = (Button)sender;
                    betting = true;
                    chosenBet = but.Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EvenButton_Click(object sender, EventArgs e)
        {
            if (!betting)
            {
                chosenBet = "e";
                betting = true;
            }
        }

        private void BetFunction()
        {
            Random rand = new Random();

            int result = rand.Next(0, 37);
            int waitTime = 2;

            for (int i = 0; i < 45; i++)
            {
                if (result >= 36)
                {
                    result = 0;
                }
                else
                {
                    result++;
                }

                Invoke(updateUiFunction, result.ToString());

                waitTime += 4;
                Thread.Sleep(waitTime);
            }

            switch (chosenBet)
            {
                case "e":
                    if (result % 2 == 0)
                    {
                        Balance += Convert.ToInt32(amountBet) * 2;
                        MessageBox.Show("You won!");
                    }
                    else
                    {
                        MessageBox.Show("You lost!");
                    }

                    break;

                case "o":
                    if (result % 2 != 0)
                    {
                        Balance += Convert.ToInt32(amountBet) * 2;
                        MessageBox.Show("You won!");
                    }
                    else
                    {
                        MessageBox.Show("You lost!");
                    }

                    break;

                case "b":
                    if ((result <= 10 && result >= 1 && result % 2 != 0) || (result <= 18 && result >= 11 && result % 2 == 0) || (result <= 28 && result >= 19 && result % 2 != 0) || (result <= 36 && result >= 29 && result % 2 == 0))
                    {
                        MessageBox.Show("You lost!");
                    }
                    else
                    {
                        Balance += Convert.ToInt32(amountBet) * 2;
                        MessageBox.Show("You won!");
                    }

                    break;

                case "r":
                    if ((result <= 10 && result >= 1 && result % 2 != 0) || (result <= 18 && result >= 11 && result % 2 == 0) || (result <= 28 && result >= 19 && result % 2 != 0) || (result <= 36 && result >= 29 && result % 2 == 0))
                    {
                        Balance += Convert.ToInt32(amountBet) * 2;
                        MessageBox.Show("You won!");
                    }
                    else
                    {
                        MessageBox.Show("You lost!");
                    }

                    break;

                default:
                    int chosen = Convert.ToInt32(chosenBet);

                    if (chosen == result)
                    {
                        Balance += Convert.ToInt32(amountBet) * 36;
                        MessageBox.Show("You won!");
                    }
                    else
                    {
                        MessageBox.Show("You lost!");
                    }

                    break;
            }

            chosenBet = string.Empty;
            betting = false;
        }
        private void BetButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(chosenBet) && betting)
                {
                    if (Balance >= Convert.ToInt32(BetAmount.Text))
                    {
                        amountBet = BetAmount.Text;
                        Balance -= Convert.ToInt32(BetAmount.Text);

                        Thread thread = new Thread(BetFunction);

                        thread.Start();
                    }
                    else
                    {
                        MessageBox.Show("You don't have enough balance to place that bet.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button38_Click(object sender, EventArgs e)
        {
            if (!betting)
            {
                chosenBet = "r";
                betting = true;
            }
        }

        private void button39_Click(object sender, EventArgs e)
        {
            if (!betting)
            {
                chosenBet = "b";
                betting = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!betting)
            {
                chosenBet = "o";
                betting = true;
            }
        }

        private void ZeroButton_Click(object sender, EventArgs e)
        {
            if (!betting)
            {
                chosenBet = "0";
                betting = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            BalanceText.Text = $"Balance: ${Balance.ToString()}";
        }

        private void SellKid_Click(object sender, EventArgs e)
        {
            Balance += 2000;
        }

        private void SellMalte_Click(object sender, EventArgs e)
        {
            Balance += 2;
        }

        private void SellHouse_Click(object sender, EventArgs e)
        {
            Balance += 20000;
        }
    }
}
