namespace SmartCards.Models;

public class Collection
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string UserId { get; set; }
    public User User { get; set; }
    public ICollection<Card> Cards { get; set; }
}