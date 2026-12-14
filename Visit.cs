namespace SmartClinic
{
    public class Visit
    {
        public DateTime Date { get; set; }
        public string Note { get; set; }

        public Visit(string note)
        {
            Date = DateTime.Now;
            Note = note;
        }

        public override string ToString()
        {
            return Date.ToString("yyyy-MM-dd HH:mm") + " - " + Note;
        }
    }
}