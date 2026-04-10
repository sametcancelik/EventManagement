using System.Threading.Tasks;
using GH.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using GH.Application.DTOs.GoRest;
using GH.Application.DTOs.Common;

namespace GH.GoRestWebUI.Controllers;

public class GoUsersController : Controller
{
    private readonly IGoRestUserService _service;

    public GoUsersController(IGoRestUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> List(int page = 1)
    {
        var res = await _service.GetUsersAsync(page);
        return PartialView("_UserList", res.Data ?? new System.Collections.Generic.List<GoRestUserDto>());
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var res = await _service.GetUserAsync(id);
        return Json(res);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GoRestCreateUserRequest dto)
    {
        var res = await _service.CreateUserAsync(dto);
        return Json(res);
    }

    [HttpPut]
    public async Task<IActionResult> Update(int id, [FromBody] GoRestUpdateUserRequest dto)
    {
        var res = await _service.UpdateUserAsync(id, dto);
        return Json(res);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteUserAsync(id);
        return Json(res);
    }
}
