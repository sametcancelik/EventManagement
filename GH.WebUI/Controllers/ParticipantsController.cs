using System.Threading.Tasks;
using GH.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using GH.Application.DTOs.Participants;
using GH.Application.DTOs.Common;

namespace GH.WebUI.Controllers;

public class ParticipantsController : Controller
{
    private readonly IParticipantService _participantService;

    public ParticipantsController(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ParticipantCreateRequest());
    }

    [HttpPost]
    public async Task<IActionResult> Create(ParticipantCreateRequest model)
    {
        var res = await _participantService.CreateAsync(model);
        if (!res.IsSuccess)
        {
            if (res.Errors != null)
                foreach (var err in res.Errors) ModelState.AddModelError(string.Empty, err);
            return View(model);
        }
        return RedirectToAction("Index", "Home");
    }
}
