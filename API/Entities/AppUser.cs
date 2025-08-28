namespace API.Entities; //logical naming structure for the class, We wrote .Entities to indicate that this class is part of the Entities layer of the application. So it is a good practice to keep the namespace consistent with the folder structure. Also we can use AppUser class in other parts of the application by using this namespace.

public class AppUser
{
    public int Id { get; set; } // Unique identifier for the user
    public required string UserName { get; set; } // Username of the user

    public required byte[] PasswordHash { get; set; } // Hashed password for security
    public required byte[] PasswordSalt { get; set; } // Salt used in hashing the password
}