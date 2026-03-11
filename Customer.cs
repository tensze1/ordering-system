public class Customer
{
    public int Id { get; }
    public string FullName { get; }
    public string Email { get; }

    public Customer(int id, string fullName, string email)
    {
        Id = id;
        FullName = fullName;
        Email = email;
    }
}
