namespace Final_Project_BikeGuard.Models.Services
{
    public class BicycleManager
    {
        private Dictionary<Guid, Bicycle> bicycles;
        public BicycleManager()
        {
            bicycles = new Dictionary<Guid, Bicycle>();
        }
        public void AddBicycle(Bicycle bicycle)
        {
            bicycles.Add(bicycle.Id, bicycle);
            Console.WriteLine($"Bicycle {bicycle.Brand} {bicycle.Model} added.");
        }
        public void RemoveBicycle(Guid id)
        {
            if (bicycles.Remove(id, out Bicycle bicycle))
            {
                Console.WriteLine($"Bicycle {bicycle.Brand} {bicycle.Model} removed.");
            }
            else
            {
                Console.WriteLine("Bicycle not found.");
            }
        }
        public void ListBicycles()
        {
            foreach (var bicycle in bicycles.Values)
            {
                Console.WriteLine($"ID: {bicycle.Id}, Brand: {bicycle.Brand}, Model: {bicycle.Model}, Year: {bicycle.Year}, Armed: {bicycle.IsArmed}");
            }
        }
    }
}