namespace SmartClinic
{
    public class EmergencyQueue
    {
        private PriorityQueue<Patient, int> pq = new PriorityQueue<Patient, int>();
        private int order = 0;

        public void Enqueue(Patient p)
        {
            int rank = p.Level == 1 ? 0 : (p.Level == 2 ? 1 : 2);
            pq.Enqueue(p, rank * 1000000 + order);
            order++;
        }

        public Patient Dequeue()
        {
            if (pq.Count == 0) return null;
            return pq.Dequeue();
        }

        public void Remove(Patient target)
        {
            List<(Patient p, int pr)> items = new List<(Patient, int)>();

            while (pq.TryDequeue(out Patient p, out int pr))
            {
                if (p != target)
                    items.Add((p, pr));
            }

            foreach (var item in items)
                pq.Enqueue(item.p, item.pr);
        }

        public List<Patient> ToSortedList()
        {
            List<(Patient p, int pr)> items = new List<(Patient, int)>();
            foreach (var it in pq.UnorderedItems)
                items.Add((it.Element, it.Priority));

            items.Sort((a, b) => a.pr.CompareTo(b.pr));

            List<Patient> result = new List<Patient>();
            foreach (var it in items)
                result.Add(it.p);
            return result;
        }

        public int Count
        {
            get { return pq.Count; }
        }
    }
}