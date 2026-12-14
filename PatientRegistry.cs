namespace SmartClinic
{
    public class PatientRegistry
    {
        private Dictionary<int, Patient> table = new Dictionary<int, Patient>();

        public bool Add(Patient p)
        {
            if (table.ContainsKey(p.Id)) return false;
            table.Add(p.Id, p);
            return true;
        }

        public Patient Find(int id)
        {
            if (table.ContainsKey(id)) return table[id];
            return null;
        }

        public bool Remove(int id)
        {
            return table.Remove(id);
        }

        public List<Patient> All()
        {
            return new List<Patient>(table.Values);
        }
        public int Count
        {
            get { return table.Count; }
        }
    }
}
