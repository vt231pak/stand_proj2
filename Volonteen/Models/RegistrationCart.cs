namespace Volonteen.Models
{
    public class RegistrationCart
    {
        public List<RegistrationLine> Lines { get; set; } = new List<RegistrationLine>();

        public void AddItem(string type, int id)
        {
            var line = Lines.FirstOrDefault(l => l.Type == type && l.Id == id);
            if (line == null)
            {
                Lines.Add(new RegistrationLine
                {
                    Type = type,
                    Id = id
                });
            }
        }

        public void RemoveLine(string type, int id)
        {
            Lines.RemoveAll(l => l.Type == type && l.Id == id);
        }

        public void Clear() => Lines.Clear();
    }

    public class RegistrationLine
    {
        public string Type { get; set; } = ""; 
        public int Id { get; set; }
    }
}
