using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class User
{
    [Key]
    public int Id { get; set; }
    public string? Username { get; set; }

    public Passport? Passport { get; set; }  // Navigation property
}

public class Passport
{
    [Key]
    [ForeignKey("User")]  // Specifies that this PK is also FK to User
    public int Id { get; set; }

    public string? PassportNumber { get; set; }

    public User? User { get; set; }  // Navigation property
}
