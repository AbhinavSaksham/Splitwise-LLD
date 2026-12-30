namespace Splitwise.Domain.Entities;

public class User
{
    public int Id { get; }
    public string Name { get; } //encapsulation --study

    public User(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentException("id must be greater than or equal to 0.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("name must be specified.");
        
        Id = id;
        Name = name;
    }
}