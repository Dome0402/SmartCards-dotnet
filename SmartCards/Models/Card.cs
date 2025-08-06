namespace SmartCards.Models;

public class Card
{
    public int Id { get; set; }
    public string Front { get; set; }
    public string Back { get; set; }
    public int CollectionId { get; set; }
    public Collection Collection { get; set; }
}