using System.Diagnostics;
using System.Xml.Linq;

namespace AssemblyStartExample
{
    public partial class Form1 : Form
    {
        Dictionary<string, string> programs = new Dictionary<string, string>();
        Dictionary<string, string> processNames = new Dictionary<string, string>();
        Dictionary<string, List<Process>> runningProcesses = new Dictionary<string, List<Process>>();
        public Form1()
        {
            InitializeComponent();

            dgvPrograms.Columns.Add("Name", "Program");
            dgvPrograms.Columns.Add("Path", "Path");
            dgvPrograms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrograms.MultiSelect = false;

            AddProgram("Notepad", "notepad.exe", "notepad");
            AddProgram("Calculator", "calc.exe", "CalculatorApp");
            AddProgram("Paint", "mspaint.exe", "mspaint");
        }

        private void AddProgram(string name, string path, string processName)
        {
            if (programs.ContainsKey(name))
            {
                MessageBox.Show("Program already exists!");
                return;
            }

            programs[name] = path;
            processNames[name] = processName;

            dgvPrograms.Rows.Add(name, path);
        }

        private void dgvPrograms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string name = dgvPrograms.Rows[e.RowIndex].Cells[0].Value.ToString();
            string path = dgvPrograms.Rows[e.RowIndex].Cells[1].Value.ToString();

            lblName.Text = $"Name: {name}";
            lblPath.Text = $"Path: {path}";

            string procName = processNames[name];
            int count = Process.GetProcessesByName(procName).Length;

            lblCount.Text = $"Running: {count}";

            if (runningProcesses.ContainsKey(name) &&
                runningProcesses[name].Any(p => !p.HasExited))
                lblStatus.Text = "Status: Running";
            else
                lblStatus.Text = "Status: Stopped";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (dgvPrograms.CurrentRow == null)
            {
                MessageBox.Show("Select a program!");
                return;
            }

            string name = dgvPrograms.CurrentRow.Cells[0].Value.ToString();
            string path = dgvPrograms.CurrentRow.Cells[1].Value.ToString();

            if (runningProcesses.ContainsKey(name) &&
                runningProcesses[name].Any(p => !p.HasExited))
            {
                MessageBox.Show("Already running!");
                return;
            }

            try
            {
                Process p = Process.Start(new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });

                if (p == null)
                {
                    MessageBox.Show("Failed to start process.");
                    return;
                }

                if (!runningProcesses.ContainsKey(name))
                    runningProcesses[name] = new List<Process>();

                runningProcesses[name].Add(p);

                lblStatus.Text = "Status: Running";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            if (dgvPrograms.CurrentRow == null)
            {
                MessageBox.Show("Select a program!");
                return;
            }

            string name = dgvPrograms.CurrentRow.Cells[0].Value.ToString();
            string procName = processNames[name];

            var processes = Process.GetProcessesByName(procName);

            if (processes.Length == 0)
            {
                MessageBox.Show("No running processes!");
                return;
            }

            foreach (var p in processes)
            {
                try
                {
                    p.Kill();
                }
                catch { }
            }

            if (runningProcesses.ContainsKey(name))
                runningProcesses[name].Clear();

            lblStatus.Text = "Status: Stopped";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string path = txtPath.Text.Trim();
            string procName = txtProcessName.Text.Trim();

            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(path) ||
                string.IsNullOrEmpty(procName))
            {
                MessageBox.Show("Fill all fields!");
                return;
            }

            try
            {
                AddProgram(name, path, procName);

                txtName.Clear();
                txtPath.Clear();
                txtProcessName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
