using AutoMapper;
using HabitTrackerMini.Services.DTOs.Habits;

using HabitTrackerMini.Services.Contracts;
using HabitTrackerMini.Services.Models;
using HabitTrackerMini.Web.Models;
using HabitTrackerMini.Web.ViewModels.Habits;
using Microsoft.AspNetCore.Mvc;

namespace HabitTrackerMini.Web.Controllers
{
    public class HabitsController : Controller
    {
        private readonly IHabitService habitService;

        private readonly IMapper mapper;

        public HabitsController(IHabitService habitService, IMapper mapper)
        {
            this.habitService = habitService;
            this.mapper = mapper;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var habits = await habitService.GetAllAsync(cancellationToken);
            return View(new HabitsIndexViewModel(habits));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateHabitInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateHabitInput input, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            if (await habitService.ExistsAsync(input.Name, input.Category, null, cancellationToken))
            {
                ModelState.AddModelError(string.Empty, "Вече има навик с това име в тази категория.");
                return View(input);
            }
            await habitService.CreateAsync(mapper.Map<HabitCreateDto>(input), cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var dto = await habitService.GetByIdAsync(id, cancellationToken);
            if (dto is null) return NotFound();
            return View(mapper.Map<EditHabitInput>(dto));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditHabitInput input, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(input);
            if (await habitService.ExistsAsync(input.Name, input.Category, id, cancellationToken))
            {
                ModelState.AddModelError(string.Empty, "Вече има навик с това име в тази категория.");
                return View(input);
            }
            if (!await habitService.UpdateAsync(id, mapper.Map<HabitEditDto>(input), cancellationToken))
                return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!await habitService.DeleteAsync(id, cancellationToken)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var details = await habitService.GetDetailsAsync(id, cancellationToken);
            if (details is null)
            {
                return NotFound();
            }

            return View(details);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id, CancellationToken cancellationToken)
        {
            var result = await habitService.CompleteTodayAsync(id, cancellationToken);
            if (result == HabitCompletionResult.NotFound)
            {
                return NotFound();
            }

            TempData["CompletionMessage"] = result switch
            {
                HabitCompletionResult.Recorded => "Отбеляза навика като изпълнен за днес.",
                HabitCompletionResult.AlreadyRecorded => "Вече си отбелязал този навик за днес.",
                HabitCompletionResult.Inactive => "Можеш да отбелязваш само активни навици.",
                _ => throw new InvalidOperationException("Unexpected habit completion result.")
            };

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
