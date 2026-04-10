using System;
using System.Linq;
using System.Threading.Tasks;
using GH.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using GH.Application.DTOs.Events;
using GH.Application.DTOs.Common;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using Microsoft.AspNetCore.Mvc.Razor;

namespace GH.WebUI.Controllers;

public class EventsController : Controller
{
    private readonly IEventService _eventService;
    private readonly IParticipantService _participantService;

    public EventsController(IEventService eventService, IParticipantService participantService)
    {
        _eventService = eventService;
        _participantService = participantService;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new EventCreateRequest();
        var pr = await _participantService.GetAllAsync();
        ViewBag.AllParticipants = pr.Data ?? new System.Collections.Generic.List<GH.Application.DTOs.Participants.ParticipantDto>();
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Create(EventCreateRequest model)
    {
        var res = await _eventService.CreateAsync(model);
        if (!res.IsSuccess)
        {
            if (res.Errors != null)
                foreach (var err in res.Errors) ModelState.AddModelError(string.Empty, err);
            var pr = await _participantService.GetAllAsync();
            ViewBag.AllParticipants = pr.Data ?? new System.Collections.Generic.List<GH.Application.DTOs.Participants.ParticipantDto>();
            return View(model);
        }
        return RedirectToAction("Details", new { id = res.Data!.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var e = await _eventService.GetDetailsAsync(id);
        if (e.Data == null) return NotFound();
        var attendeeIds = e.Data.Attendees.Select(a => a.ParticipantId).ToHashSet();
        var pr = await _participantService.GetAllAsync();
        var list = pr.Data ?? new System.Collections.Generic.List<GH.Application.DTOs.Participants.ParticipantDto>();
        ViewBag.AvailableParticipants = list.Where(p => !attendeeIds.Contains(p.Id)).ToList();
        return View(e.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Attendees(Guid id)
    {
        var e = await _eventService.GetDetailsAsync(id);
        if (e.Data == null) return NotFound();
        return PartialView("_Attendees", e.Data);
    }

    [HttpPost]
    public async Task<IActionResult> AddAttendee(Guid eventId, Guid participantId)
    {
        var res = await _eventService.AddAttendeeAsync(eventId, participantId);
        if (!res.IsSuccess) return Json(new ServiceResponse<string> { IsSuccess = false, Errors = res.Errors });
        if (res.Data == null) return Json(new ServiceResponse<string> { IsSuccess = false, Errors = new System.Collections.Generic.List<string> { "Etkinlik bulunamadı." } });
        var html = await RenderViewAsync("_Attendees", res.Data);
        return Json(new ServiceResponse<string> { IsSuccess = true, Data = html });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveAttendee(Guid eventId, Guid participantId)
    {
        var res = await _eventService.RemoveAttendeeAsync(eventId, participantId);
        if (!res.IsSuccess) return Json(new ServiceResponse<string> { IsSuccess = false, Errors = res.Errors });
        if (res.Data == null) return Json(new ServiceResponse<string> { IsSuccess = false, Errors = new System.Collections.Generic.List<string> { "Etkinlik bulunamadı." } });
        var html = await RenderViewAsync("_Attendees", res.Data);
        return Json(new ServiceResponse<string> { IsSuccess = true, Data = html });
    }

    private async Task<string> RenderViewAsync(string viewName, object model)
    {
        ViewData.Model = model;
        using var sw = new StringWriter();
        var actionContext = new Microsoft.AspNetCore.Mvc.ActionContext(HttpContext, RouteData, ControllerContext.ActionDescriptor);
        var viewEngine = HttpContext.RequestServices.GetRequiredService<IRazorViewEngine>();
        var tempDataProvider = HttpContext.RequestServices.GetRequiredService<ITempDataProvider>();
        var viewResult = viewEngine.FindView(actionContext, viewName, false);
        var viewContext = new ViewContext(actionContext, viewResult.View, ViewData, TempData, sw, new HtmlHelperOptions());
        await viewResult.View.RenderAsync(viewContext);
        return sw.ToString();
    }
}
