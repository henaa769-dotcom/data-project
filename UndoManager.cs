namespace SmartClinic
{
    public class UndoManager
    {
        private Stack<Patient> history = new Stack<Patient>();

        public void Push(Patient p)
        {
            history.Push(p);
        }

        public Patient Undo()
        {
            if (history.Count == 0) return null;
            return history.Pop();
        }

        public int Count
        {
            get { return history.Count; }
        }
    }
}