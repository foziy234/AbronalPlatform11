namespace AbronalPlatform11.Models
{
    public class Client
    {
       
            public int Id { get; set; }
           
            
            public required string CompanyName { get; set; }
            public string? ContactPerson { get; set; }
            public string? Email { get; set; }
       
    }
}
