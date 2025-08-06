using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartCards.Models;

namespace SmartCards.Controllers;

public class CollectionsController : Controller
{
    public IActionResult Overview()
    {
        var card = new Card
        {
            Id = 1,
            Front = "Front Text",
            Back = "Back Text",
            CollectionId = 1,
            Collection = new SmartCards.Models.Collection { Id = 1, Name = "Sample Collection" }
        };
        return View(card);
    }
}
