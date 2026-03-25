namespace ClassWinFormsApp1
{
    public partial class Form1 : Form
    {
        private int number = 0;
        private int storedNumber = 0;
        private string operation = "";
        private bool isNewEntry = true;

        public Form1()
        {
            InitializeComponent();

            Button[] buttons = new Button[10];

            for (int i = 0; i < 10; i++)
            {
                buttons[i] = new Button();
                buttons[i].Text = i.ToString();
                buttons[i].Location = new Point(
                    button1.Location.X,
                    button1.Location.Y - i * 30 - 40
                );
                buttons[i].Click += new EventHandler(numbers_Clicked);
                
                Controls.Add(buttons[i]);
            }

            label1.Text = number.ToString();
        }

        private void numbers_Clicked(object sender, EventArgs e)
        {
            Button button = sender as Button;

            if (isNewEntry) {
                label1.Text = button.Text;
                isNewEntry = false;
            } else {
                label1.Text += button.Text;
            }

            number = int.Parse(label1.Text);
        }

        private void PerformOperation(string op)
        {
            if (operation != "")
            {
                CalculateResult();
            }

            storedNumber = number;
            operation = op;
            isNewEntry = true;
        }

        private void CalculateResult()
        {
            switch (operation)
            {
                case "+":
                    number = storedNumber + number;
                    break;
                case "-":
                    number = storedNumber - number;
                    break;
                case "*":
                    number = storedNumber * number;
                    break;
                case "/":
                    if (number != 0)
                        number = storedNumber / number;
                    else
                        number = 0;
                    break;
            }

            label1.Text = number.ToString();
            operation = "";
        }

        // +
        private void button1_Click(object sender, EventArgs e)
        {
            PerformOperation("+");
        }

        // -
        private void button2_Click(object sender, EventArgs e)
        {
            PerformOperation("-");
        }

        // *
        private void button3_Click(object sender, EventArgs e)
        {
            PerformOperation("*");
        }

        // /
        private void button4_Click(object sender, EventArgs e)
        {
            PerformOperation("/");
        }

        // =
        private void button5_Click(object sender, EventArgs e)
        {
            CalculateResult();
            isNewEntry = true;
        }
    }
}
