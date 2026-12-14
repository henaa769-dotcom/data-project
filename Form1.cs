namespace SmartClinic
{
    public partial class Form1 : Form
    {
        EmergencyQueue queue = new EmergencyQueue();
        PatientRegistry registry = new PatientRegistry();
        UndoManager undo = new UndoManager();
        Dictionary<int, VisitHistory> histories = new Dictionary<int, VisitHistory>();
        int registeredCount = 0;
        int servedCount = 0;
        string dataFile = Path.Combine(AppContext.BaseDirectory, "clinic_data.txt");
        System.Windows.Forms.Timer refreshTimer = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();

            SetupGrid();

            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.Add("Regular");
            cmbType.Items.Add("Emergency - Level 1 (Critical)");
            cmbType.Items.Add("Emergency - Level 2 (Urgent)");
            cmbType.SelectedIndex = 0;

            LoadData();
            RefreshAll();

            refreshTimer.Interval = 30000;
            refreshTimer.Tick += (s, e) => RefreshAll();
            refreshTimer.Start();
        }

        private void SetupGrid()
        {
            dgvQueue.AllowUserToAddRows = false;
            dgvQueue.AllowUserToDeleteRows = false;
            dgvQueue.ReadOnly = true;
            dgvQueue.RowHeadersVisible = false;
            dgvQueue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQueue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQueue.BackgroundColor = Color.White;

            dgvQueue.Columns.Clear();
            dgvQueue.Columns.Add("colOrder", "Order");
            dgvQueue.Columns.Add("colId", "Patient ID");
            dgvQueue.Columns.Add("colName", "Patient name");
            dgvQueue.Columns.Add("colAge", "Age");
            dgvQueue.Columns.Add("colType", "Type");
            dgvQueue.Columns.Add("colWait", "Waiting (min)");
        }

        private void RefreshAll()
        {
            List<Patient> list = queue.ToSortedList();
            dgvQueue.Rows.Clear();

            int emergency = 0;
            int n = 1;
            foreach (Patient p in list)
            {
                int index = dgvQueue.Rows.Add(n, p.Id, p.Name, p.Age, p.TypeText, p.WaitingMinutes);

                if (p.Level == 1)
                    dgvQueue.Rows[index].DefaultCellStyle.BackColor = Color.MistyRose;
                else if (p.Level == 2)
                    dgvQueue.Rows[index].DefaultCellStyle.BackColor = Color.LemonChiffon;

                if (p.IsEmergency) emergency++;
                n++;
            }
            dgvQueue.ClearSelection();

            lblRegistered.Text = "Registered: " + registeredCount;
            lblWaiting.Text = "Waiting: " + list.Count;
            lblEmergency.Text = "Emergency: " + emergency;
            lblServed.Text = "Served: " + servedCount;
        }

        private bool ReadInput(out int id, out string name, out int age)
        {
            id = 0;
            age = 0;
            name = txtName.Text.Trim();

            if (!int.TryParse(txtId.Text, out id) || id <= 0)
            {
                MessageBox.Show("ID must be a positive number.");
                txtId.Focus();
                return false;
            }

            if (name == "" || name.Length > 40)
            {
                MessageBox.Show("Name is required (maximum 40 characters).");
                txtName.Focus();
                return false;
            }

            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("Name must contain letters and spaces only.");
                    txtName.Focus();
                    return false;
                }
            }
            if (!int.TryParse(txtAge.Text, out age) || age < 0 || age > 120)
            {
                MessageBox.Show("Age must be a number between 0 and 120.");
                txtAge.Focus();
                return false;
            }

            return true;
        }

        private void SaveData()
        {
            try
            {
                List<string> lines = new List<string>();
                lines.Add("C|" + registeredCount + "|" + servedCount);

                HashSet<int> waitingIds = new HashSet<int>();
                foreach (Patient w in queue.ToSortedList())
                    waitingIds.Add(w.Id);

                foreach (Patient p in registry.All())
                {
                    string status = waitingIds.Contains(p.Id) ? "W" : "S";
                    lines.Add("P|" + p.Id + "|" + p.Name + "|" + p.Age + "|" + p.Level + "|" + p.ArrivalTime.Ticks + "|" + status);

                    if (histories.ContainsKey(p.Id))
                    {
                        foreach (Visit v in histories[p.Id].ToList())
                            lines.Add("V|" + p.Id + "|" + v.Date.Ticks + "|" + v.Note);
                    }
                }

                File.WriteAllLines(dataFile, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save data: " + ex.Message);
            }
        }

        private void LoadData()
        {
            if (!File.Exists(dataFile)) return;

            try
            {
                List<Patient> toQueue = new List<Patient>();

                foreach (string line in File.ReadAllLines(dataFile))
                {
                    string[] parts = line.Split('|');

                    if (parts[0] == "C" && parts.Length >= 3)
                    {
                        registeredCount = int.Parse(parts[1]);
                        servedCount = int.Parse(parts[2]);
                    }
                    else if (parts[0] == "P" && parts.Length >= 7)
                    {
                        Patient p = new Patient(int.Parse(parts[1]), parts[2], int.Parse(parts[3]), int.Parse(parts[4]));
                        p.ArrivalTime = new DateTime(long.Parse(parts[5]));
                        registry.Add(p);
                        histories[p.Id] = new VisitHistory();
                        if (parts[6] == "W") toQueue.Add(p);
                    }
                    else if (parts[0] == "V" && parts.Length >= 4)
                    {
                        int pid = int.Parse(parts[1]);
                        if (histories.ContainsKey(pid))
                        {
                            Visit v = new Visit(parts[3]);
                            v.Date = new DateTime(long.Parse(parts[2]));
                            histories[pid].AddVisit(v);
                        }
                    }
                }

                toQueue.Sort((a, b) => a.ArrivalTime.CompareTo(b.ArrivalTime));
                foreach (Patient w in toQueue)
                    queue.Enqueue(w);
            }
            catch (Exception)
            {
                MessageBox.Show("The saved data file is damaged and was ignored.");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            int id, age;
            string name;
            if (!ReadInput(out id, out name, out age)) return;

            int level = cmbType.SelectedIndex;
            Patient p = new Patient(id, name, age, level);

            if (!registry.Add(p))
            {
                MessageBox.Show("This ID already exists.");
                return;
            }

            queue.Enqueue(p);
            undo.Push(p);
            registeredCount++;
            histories[p.Id] = new VisitHistory();

            txtId.Clear();
            txtName.Clear();
            txtAge.Clear();
            cmbType.SelectedIndex = 0;
            RefreshAll();
            SaveData();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Patient next = queue.Dequeue();

            if (next == null)
            {
                MessageBox.Show("No patients waiting.");
                return;
            }

            servedCount++;
            if (histories.ContainsKey(next.Id))
                histories[next.Id].AddVisit(new Visit("Checkup"));

            RefreshAll();
            SaveData();

            MessageBox.Show("Now serving: " + next.ToString() + " (" + next.TypeText + ")");
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            Patient last = undo.Undo();

            if (last == null)
            {
                MessageBox.Show("Nothing to undo.");
                return;
            }

            bool stillWaiting = queue.ToSortedList().Exists(x => x.Id == last.Id);
            if (!stillWaiting)
            {
                MessageBox.Show("This patient was already served, so the registration can't be undone.");
                return;
            }

            queue.Remove(last);
            registry.Remove(last.Id);
            histories.Remove(last.Id);
            registeredCount--;

            RefreshAll();
            SaveData();

            MessageBox.Show("Undone: " + last.ToString());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("Please enter a valid ID.");
                return;
            }

            Patient found = registry.Find(id);
            if (found == null)
            {
                MessageBox.Show("Patient not found.");
                return;
            }

            List<Patient> line = queue.ToSortedList();
            int pos = line.FindIndex(x => x.Id == found.Id);
            string status = pos >= 0 ? "Waiting (position " + (pos + 1) + ")" : "Already served";

            MessageBox.Show("Found: " + found.ToString() +
                            "\nAge: " + found.Age +
                            "\nType: " + found.TypeText +
                            "\nStatus: " + status);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("Please enter a valid ID.");
                return;
            }

            if (!histories.ContainsKey(id))
            {
                MessageBox.Show("Patient not found.");
                return;
            }

            List<Visit> visits = histories[id].ToList();
            if (visits.Count == 0)
            {
                MessageBox.Show("No visits yet for this patient.");
                return;
            }

            string text = "";
            foreach (Visit v in visits)
                text += v.ToString() + "\n";

            MessageBox.Show(text, "Visit History");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Do you want to exit?", "Exit", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                SaveData();
                Application.Exit();
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void lblServed_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}