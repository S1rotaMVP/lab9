using System.IO;
using System.Linq;
namespace lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string gradesInput = "";
            string subject = "";

           
            if (rbMath.Checked) subject = "Ìàòåìàòèêà";
            else if (rbPhysics.Checked) subject = "Ô³çèêà";
            else if (rbProgramming.Checked) subject = "Ïğîãğàìóâàííÿ";
            else
            {
                MessageBox.Show("Áóäü ëàñêà, îáåğ³òü ïğåäìåò!", "Ïîìèëêà", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

          
            if (chbReadFromFile.Checked)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Òåêñòîâ³ ôàéëè (*.txt)|*.txt";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        gradesInput = File.ReadAllText(openFileDialog.FileName);
                        txtGrades.Text = gradesInput;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ïîìèëêà ÷èòàííÿ ôàéëó: {ex.Message}", "Ïîìèëêà", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                gradesInput = txtGrades.Text;
            }

            if (string.IsNullOrWhiteSpace(gradesInput))
            {
                MessageBox.Show("Ïîëå ç îö³íêàìè ïîğîæíº!", "Ïîìèëêà", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

          
            try
            {
                var separators = new char[] { ' ', ',', ';', '\r', '\n' };
                var grades = gradesInput.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                                       .Select(double.Parse)
                                       .ToList();

                if (grades.Count == 0)
                {
                    MessageBox.Show("Íå çíàéäåíî ÷èñëîâèõ îö³íîê!", "Ïîìèëêà", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double sum = 0;
                foreach (var g in grades) sum += g;
                double average = sum / grades.Count;

               
                string verdict = "";
                if (average >= 90 && average <= 100) verdict = "Â³äì³ííî";
                else if (average >= 75 && average <= 89) verdict = "Äîáğå";
                else if (average >= 60 && average <= 74) verdict = "Çàäîâ³ëüíî";
                else verdict = "Íåçàäîâ³ëüíî";

                lblResult.Text = $"Ïğåäìåò: {subject}\nÊ³ëüê³ñòü îö³íîê: {grades.Count}\nÑåğåäí³é áàë: {average:F2}\nÂèñíîâîê: \"{verdict}\"";
            }
            catch (FormatException)
            {
                MessageBox.Show("Ââîäü îö³íêè ëèøå ÷èñëàìè ÷åğåç ïğîá³ë!", "Ïîìèëêà", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chbReadFromFile_CheckedChanged(object sender, EventArgs e)
        {
            if (chbReadFromFile.Checked)
            {
                txtGrades.Enabled = false;
                lblResult.Text = "Îö³íêè áóäóòü ç÷èòàí³ ç ôàéëó ïğè íàòèñêàíí³ êíîïêè.";
            }
            else
            {
                txtGrades.Enabled = true;
                txtGrades.Clear();
                lblResult.Text = "Òóò áóäå ğåçóëüòàò...";
            }
        }
    }
}
