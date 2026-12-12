namespace WorkshopCA2App.Models
{
    public class Registration
    {
        public string Name { get; }
        public int Age { get; }
        public string Workshop { get; }
        public bool NeedsLaptop { get; }

        public Registration(string name, int age, string workshop, bool needsLaptop)
        {
            Name = name;
            Age = age;
            Workshop = workshop;
            NeedsLaptop = needsLaptop;
        }

        public static bool IsValidAge(int? age)
        {
            return age.HasValue && age.Value >= 1 && age.Value <= 120;
        }

        public override string ToString()
        {
            string laptopAnswer = NeedsLaptop ? "Yes" : "No";

            return $"{Name}, age {Age}, registered for {Workshop}. Laptop needed: {laptopAnswer}.";
        }
    }
}