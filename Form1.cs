using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        private readonly TextBox txtFirst = new TextBox();
        private readonly TextBox txtSecond = new TextBox();
        private readonly Button btnAdd = new Button();
        private readonly Button btnSubtract = new Button();
        private readonly Label lblResult = new Label();

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            SuspendLayout();

            // Positions below are for 100% scaling; Windows scales them on other displays.
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "SimpleCalculator";
            ClientSize = new Size(320, 200);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            var lblFirst = new Label { Text = "First number:", Location = new Point(20, 23), AutoSize = true };
            txtFirst.SetBounds(140, 20, 160, 27);

            var lblSecond = new Label { Text = "Second number:", Location = new Point(20, 63), AutoSize = true };
            txtSecond.SetBounds(140, 60, 160, 27);

            btnAdd.Text = "Add (+)";
            btnAdd.SetBounds(20, 105, 135, 35);
            btnAdd.Click += BtnAdd_Click;

            btnSubtract.Text = "Subtract (−)";
            btnSubtract.SetBounds(165, 105, 135, 35);
            btnSubtract.Click += BtnSubtract_Click;

            lblResult.Text = "Result:";
            lblResult.SetBounds(20, 160, 280, 25);

            // The order here also sets the Tab key order.
            Controls.AddRange(new Control[]
            {
                lblFirst, txtFirst, lblSecond, txtSecond, btnAdd, btnSubtract, lblResult
            });

            ResumeLayout(false);
            PerformLayout();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            Calculate(isAddition: true);
        }

        private void BtnSubtract_Click(object? sender, EventArgs e)
        {
            Calculate(isAddition: false);
        }

        private void Calculate(bool isAddition)
        {
            // Clear the old result so it is not shown next to invalid input.
            lblResult.Text = "Result:";

            if (!TryReadNumber(txtFirst, "first", out decimal first) ||
                !TryReadNumber(txtSecond, "second", out decimal second))
            {
                return;
            }

            try
            {
                decimal result = isAddition ? first + second : first - second;
                lblResult.Text = $"Result: {result}";
            }
            catch (OverflowException)
            {
                MessageBox.Show("The result is too large.", "Calculation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryReadNumber(TextBox box, string name, out decimal number)
        {
            if (decimal.TryParse(box.Text, out number))
            {
                return true;
            }

            MessageBox.Show($"Please enter a valid {name} number.", "Invalid Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            box.Focus();
            box.SelectAll();
            return false;
        }
    }
}
