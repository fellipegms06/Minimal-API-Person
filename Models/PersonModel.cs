namespace Person.Models
{
    public class PersonModel
    {
            public PersonModel(string name, int age, string profession, string graduation)
            {
                Name = name;
                Profession = profession;
                Graduation = graduation;
                Id = Guid.NewGuid();

                if(age >= 18)
                {
                Age = age;
                }
                else
                {
                throw new ArgumentException("Your age is less than 18");
                }
            }

            public Guid Id { get; init; }
            public string Name { get; private set; }
            public int Age { get; private set; }
            public string? Profession { get; set; }
            public string? Graduation { get; set; }

        public void ChangeAttributes(string name, int age)
        {
            Name = name;

            if (age > 18)
            {
                Age = age;
            }
            else
            {
                Console.WriteLine("Idade menor que 18");
            }
        }

        public void SetInactive()
        {
            Name = "desativado";
        }
    }
}
