namespace SmartClinic
{
    public class PatientQueue
    {
        private Queue<Patient> queue = new Queue<Patient>();

        public void Enqueue(Patient p)
        {
            queue.Enqueue(p);
        }

        public Patient Dequeue()
        {
            if (queue.Count == 0) return null;
            return queue.Dequeue();
        }

        public Patient Peek()
        {
            if (queue.Count == 0) return null;
            return queue.Peek();
        }
      
        public int Count
        {
            get { return queue.Count; }
        }

        public List<Patient> ToList()
        {
            return new List<Patient>(queue);
        }
    }
}