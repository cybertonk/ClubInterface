interface IClub
{
    //Properties
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    //Methods
    public string Fullname();
}
class ClubMember : IClub
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public ClubMember()
    {
        Id = 0;
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        Address = string.Empty;
    }
    public ClubMember(int id, string firstName, string lastName, string email, string phone, string address)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Address = address;
    }
    public string Fullname()
    { return FirstName + "" + LastName;
    }
    public void DisplayInfo()
    {
        Console.WriteLine("Club Member Information:");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Name: {Fullname()}");
        Console.WriteLine($"Email:  {Email}");
        Console.WriteLine($"Phone: {Phone}");
        Console.WriteLine($"Address: {Address}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        ClubMember clubMember = new ClubMember(
            101,
            "Jonathan",
            "Tonk",
            "my.email@google.com",
            "123-456-7890",
            "1234 Main St."
            );
        clubMember.DisplayInfo();
        Console.WriteLine();
    }
}
