using AutoDetailingStudio.Services.Core.Contracts;
using AutoDetailingStudio.Services.Data.Car.Request;
using AutoDetailingStudio.Services.Data.Car.Response;
using AutoDetailingStudio.ViewModels.Car;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AutoDetailingStudio.Common.ErrorMessages.Car;

namespace AutoDetailingStudio.Web.Controllers;

[Authorize]
public class CarController :BaseController
{
    private readonly ICarService _carService;

    public CarController(ICarService carService)
    {
        _carService = carService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (IsAdmin)
        {
            return Forbid();
        }

        string? userId =GetUserId;

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        IEnumerable<CarGetAllDto> cars =
            await _carService.GetAllAsync(userId);

        IEnumerable<CarAllViewModel> model = cars
            .Select(c => new CarAllViewModel
            {
                Id = c.Id.ToString(),
                Brand = c.Brand,
                RegistrationNumber = c.RegistrationNumber,
                VehicleType = c.VehicleType
            });

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        if (IsAdmin)
        {
            return Forbid();
        }

        string? userId = GetUserId;

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        CarDetailsDto? car =
            await _carService.GetByIdAsync(id, userId);

        if (car == null)
        {
            return NotFound();
        }

        CarDetailsViewModel model = new CarDetailsViewModel
        {
            Id = car.Id.ToString(),
            Brand = car.Brand,
            RegistrationNumber = car.RegistrationNumber,
            VehicleType = car.VehicleType
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (IsAdmin)
        {
            return Forbid();
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarCreateViewModel model)
    {
        if (IsAdmin)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? userId = GetUserId;

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        CarCreateDto dto = new CarCreateDto
        {
            Brand = model.Brand,
            RegistrationNumber = model.RegistrationNumber,
            VehicleType = model.VehicleType
        };

        await _carService.CreateAsync(dto, userId);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        if (IsAdmin)
        {
            return Forbid();
        }

        string? userId = GetUserId;

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        CarDetailsDto? car = await _carService.GetByIdAsync(id, userId);

        if (car == null)
        {
            return NotFound();
        }

        CarEditViewModel model = new CarEditViewModel
        {
            Id = car.Id.ToString(),
            Brand = car.Brand,
            RegistrationNumber = car.RegistrationNumber,
            VehicleType = car.VehicleType
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, CarEditViewModel model)
    {
        if (IsAdmin)
        {
            return Forbid();
        }

        if (!Guid.TryParse(model.Id, out Guid carId) || id != carId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? userId = GetUserId;

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        CarEditDto dto = new CarEditDto
        {
            Id = carId,
            Brand = model.Brand,
            RegistrationNumber = model.RegistrationNumber,
            VehicleType = model.VehicleType
        };

        bool isEdited = await _carService.EditAsync(dto, userId);

        if (!isEdited)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (IsAdmin)
        {
            return Forbid();
        }

        string? userId = GetUserId;

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        bool isDeleted = await _carService.DeleteAsync(id, userId);

        if (!isDeleted)
        {
            TempData["ErrorMessage"] = DeleteFailed;
        }

        return RedirectToAction(nameof(Index));
    }
}