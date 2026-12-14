namespace SmartClinic
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Level { get; set; }   // 0 = Regular, 1 = Emergency L1, 2 = Emergency L2
        public DateTime ArrivalTime { get; set; }

        public bool IsEmergency
        {
            get { return Level > 0; }
        }

        public Patient(int id, string name, int age, int level = 0)
        {
            Id = id;
            Name = name;
            Age = age;
            Level = level;
            ArrivalTime = DateTime.Now;
        }

        public string TypeText
        {
            get
            {
                if (Level == 1) return "Emergency (Level 1)";
                if (Level == 2) return "Emergency (Level 2)";
                return "Regular";
            }
        }

        public int WaitingMinutes
        {
            get { return (int)(DateTime.Now - ArrivalTime).TotalMinutes; }
        }

        public override string ToString()
        {
            return Id + " - " + Name;
        }
    }
}