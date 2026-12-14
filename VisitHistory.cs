namespace SmartClinic
{
    public class VisitHistory
    {
        private LinkedList<Visit> visits = new LinkedList<Visit>();

        public void AddVisit(Visit v)
        {
            visits.AddLast(v);
        }

        public Visit LastVisit()
        {
            if (visits.Count == 0) return null;
            return visits.Last.Value;
        }

        public List<Visit> ToList()
        {
            return new List<Visit>(visits);
        }

        public int Count
        {
            get { return visits.Count; }
        }
    }
}