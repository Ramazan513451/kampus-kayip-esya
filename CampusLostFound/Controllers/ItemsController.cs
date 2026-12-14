using CampusLostFound.Data;
using CampusLostFound.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusLostFound.Controllers;

public class ItemsController : Controller
{
    [HttpGet]
    public IActionResult Index(
        ItemType? type,
        string? category,
        string? campusLocation,
        string? searchQuery)
    {
        var filteredItems = SampleItemData.Filter(type, category, campusLocation, searchQuery);

        var viewModel = new ItemFilterViewModel
        {
            Type = type,
            Category = category,
            CampusLocation = campusLocation,
            SearchQuery = searchQuery,
            Categories = SampleItemData.Categories,
            CampusLocations = SampleItemData.CampusLocations,
            Items = filteredItems
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var item = SampleItemData.GetById(id);
        if (item is null)
        {
            return NotFound();
        }

        var viewModel = new ItemDetailsViewModel
        {
            Item = item
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Details(int id, [Bind(Prefix = "ClaimForm")] ClaimRequestViewModel claimForm)
    {
        var item = SampleItemData.GetById(id);
        if (item is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(new ItemDetailsViewModel
            {
                Item = item,
                ClaimForm = claimForm,
                IsClaimSubmitted = false
            });
        }

        var actionLabel = item.Type == ItemType.Found
            ? "teslim alma talebiniz"
            : "bilgi paylaşım talebiniz";

        var statusMessage =
            $"Teşekkürler {claimForm.ClaimantName}. \"{item.Title}\" ilanı için {actionLabel} iletildi. " +
            $"Gerekli görülmesi halinde {claimForm.ContactInfo} üzerinden sizinle iletişime geçilecektir.";

        ModelState.Clear();

        return View(new ItemDetailsViewModel
        {
            Item = item,
            ClaimForm = new ClaimRequestViewModel(),
            IsClaimSubmitted = true,
            StatusMessage = statusMessage
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new CreateItemViewModel
        {
            Categories = SampleItemData.Categories,
            CampusLocations = SampleItemData.CampusLocations,
            ItemDate = DateTime.Today
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateItemViewModel model)
    {
        model.Categories = SampleItemData.Categories;
        model.CampusLocations = SampleItemData.CampusLocations;

        if (!ModelState.IsValid || !model.Type.HasValue || !model.ItemDate.HasValue)
        {
            return View(model);
        }

        model.PreviewItem = new Item
        {
            Id = 0,
            Title = model.Title.Trim(),
            Type = model.Type.Value,
            Category = model.Category,
            CampusLocation = model.CampusLocation,
            ItemDate = model.ItemDate.Value,
            Description = model.Description.Trim(),
            VerificationQuestion = model.VerificationQuestion.Trim()
        };

        model.IsSubmitted = true;

        return View(model);
    }
}
