public class Student
{
    public Guid Id { get; set; }
    public string Nume { get; set; }
    public string Prenume { get; set; }
    public string Email { get; set; }
    public string Grupa { get; set; }

    public Student()
    {
        Id = Guid.NewGuid();
    }

    public string NumeComplet => $"{Nume} {Prenume}";
}
