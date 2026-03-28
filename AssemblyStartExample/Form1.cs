using System.Diagnostics;
using System.Xml.Linq;

namespace AssemblyStartExample
{
    public partial class Form1 : Form
    {
        Dictionary<string, string> programs = new Dictionary<string, string>();
        Dictionary<string, List<Process>> runningProcesses = new Dictionary<string, List<Process>>();
        public Form1()
        {
            InitializeComponent();

            dgvPrograms.Columns.Add("Name", "Program");
            dgvPrograms.Columns.Add("Path", "Path");
            dgvPrograms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrograms.MultiSelect = false;

            AddProgram("Notepad", "notepad.exe");
            AddProgram("Calculator", "calc.exe");
            AddProgram("Paint", "mspaint.exe");
        }

        private void AddProgram(string name, string path)
        {

            programs[name] = path;
            dgvPrograms.Rows.Add(name, path);
        }

        private void dgvPrograms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string name = dgvPrograms.Rows[e.RowIndex].Cells[0].Value.ToString();
            string path = dgvPrograms.Rows[e.RowIndex].Cells[1].Value.ToString();

            lblName.Text = $"Name: {name}";
            lblPath.Text = $"Path: {path}";

            int count = Process.GetProcessesByName(
                Path.GetFileNameWithoutExtension(path)).Length;

            lblCount.Text = $"Running: {count}";

            if (runningProcesses.ContainsKey(name) && runningProcesses[name].Any(p => !p.HasExited))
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

            try
            {
                Process p = Process.Start(new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });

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

            string path = dgvPrograms.CurrentRow.Cells[1].Value.ToString();
            string processName = Path.GetFileNameWithoutExtension(path);

            var processes = Process.GetProcessesByName(processName);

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

            lblStatus.Text = "Status: Stopped";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
    }
}
