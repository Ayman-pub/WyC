using System.Globalization;
using System.Windows.Forms;

namespace SampleApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        String course;
        float gp;
        float tcredits = 0;
        float grade = 0;

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //this.course = textBox1.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ThirdSelect();
            this.checkedListBox1.Items.Add(numericUpDown1.Value + "  " + textBox1.Text + "  " + numericUpDown2.Value + "  " + gp);

            this.tcredits += (float)numericUpDown2.Value;

            this.grade += (float)numericUpDown2.Value * (float)gp;

            //this.cgpa = CalculateCGPA();
            UpdateTotalCredits();
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is unfinished\n Selected only removed from this box");
            for (int i = checkedListBox1.CheckedIndices.Count - 1; i >= 0; i--)
            {
                int index = checkedListBox1.CheckedIndices[i];
                checkedListBox1.Items.RemoveAt(index);
            }
            UpdateTotalCredits();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            //this.credit = (float)numericUpDown2.Value;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        // Pseudocode / Plan (detailed):
        // 1. When tcredits value needs to be shown, set textBox5.Text to the string representation of tcredits.
        // 2. Avoid infinite recursion by only assigning when the displayed text differs from the desired value.
        // 3. Use a simple formatting (default ToString) or a numeric format if desired.
        // 4. Keep the TextChanged handler safe in case the user interacts with the control — the guard prevents repeated assignments.
        // 5. Prefer updating textBox5.Text at points where tcredits changes (e.g., after adding/removing items). This handler ensures the textbox shows the current value if the event fires.
        //
        // Implementation:
        // Replace the existing TextChanged handler with a guarded assignment that sets textBox5.Text to tcredits.ToString()
        // This minimal change ensures the textbox displays the current tcredits without causing recursion.

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            // Desired text representation of total credits
            //string desired = this.tcredits.ToString();

            //// Only set if different to avoid triggering unnecessary TextChanged events / recursion
            //if (textBox5.Text != desired)
            //{
            //    textBox5.Text = desired;
            //}
        }
        private void UpdateTotalCredits()
        {
            // Update UI
            textBox5.Text = this.tcredits.ToString(CultureInfo.CurrentCulture);
            textBox4.Text = CalculateCGPA().ToString(CultureInfo.CurrentCulture);
            // Explicit cast from float to decimal
        }
        private float CalculateCGPA()
        {
            if (this.tcredits == 0f)
                return 0f;
            else
            {
                return this.grade / this.tcredits;
            }
        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Remove all items from the second item (index 1) through the last item
            if (checkedListBox1.Items.Count > 1)
            {
                for (int i = checkedListBox1.Items.Count - 1; i >= 1; i--)
                {
                    checkedListBox1.Items.RemoveAt(i);
                }
            }

            // Reset accumulated values
            this.tcredits = 0f;
            this.grade = 0f;

            // Clear displayed values
            textBox4.Clear();
            textBox5.Clear();

            // Refresh UI to reflect cleared state
            UpdateTotalCredits();
        }

        private void button4_Click(object sender, EventArgs e) //semester wise
        {
            //text details
            this.checkedListBox1.Items.Add(numericUpDown1.Value + " Full Semester " + numericUpDown5.Value);
            this.tcredits += (float)numericUpDown4.Value;
            this.grade += (float)numericUpDown4.Value * (float)numericUpDown5.Value;
            UpdateTotalCredits();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ThirdSelect()
        {
            switch (comboBox1.SelectedItem.ToString())
            {
                case "Marks":
                    this.gp = CalculateGradefromRatio((float)(this.numericUpDown3.Value / (this.numericUpDown2.Value * 100)));
                    this.numericUpDown3.Value = (decimal)this.gp;
                    break;
                case "Percentage":
                    this.gp = CalculateGradefromRatio((float)this.numericUpDown3.Value / 100);
                    this.numericUpDown3.Value = (decimal)this.gp;
                    break;
                case "Grade Points":
                    this.gp = (float)this.numericUpDown3.Value;
                    break;
            }
        }
        private float CalculateGradefromRatio(float x)
        {
            if (x >= 0.8) return 4.0f;
            else if (x >= 0.75) return 3.75f;
            else if (x >= 0.7) return 3.5f;
            else if (x >= 0.65) return 3.25f;
            else if (x >= 0.6) return 3.0f;
            else if (x >= 0.55) return 2.75f;
            else if (x >= 0.5) return 2.5f;
            else if (x >= 0.45) return 2.25f;
            else if (x >= 0.4) return 2.0f;
            else
            // Default return value to satisfy all code paths
            return 0.0f;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
