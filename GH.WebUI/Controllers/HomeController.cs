using System.Threading.Tasks;
using GH.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using GH.WebUI.Models;
using GH.Application.DTOs.Common;

namespace GH.WebUI.Controllers;

public class HomeController : Controller
{
    private readonly IEventService _eventService;

    public HomeController(IEventService eventService)
    {
        _eventService = eventService;
    }

    public async Task<IActionResult> Index()
    {
        var res = await _eventService.GetAllAsync();
        return View(res.Data ?? new System.Collections.Generic.List<GH.Application.DTOs.Events.EventSummaryDto>());
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

