using SpendWise.Data.Services;
using SpendWise.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SpendWise.Controllers;

[Authorize]
public class ExpensesController : Controller
{
    private readonly IExpensesService _expensesService;
    public ExpensesController(IExpensesService expensesService)
    {
        _expensesService = expensesService;
    }
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var expenses = await _expensesService.GetAllAsync(GetUserId());
        return View(expenses);
    }
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Expense expense)
    {
        expense.UserId = GetUserId();
        ModelState.Remove(nameof(expense.UserId));
        if (ModelState.IsValid)
        {
            await _expensesService.AddAsync(expense);
            return RedirectToAction("Index");
        }
        return View(expense);
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var expense = await _expensesService.GetExpenseAsync(id, GetUserId());
        if (expense == null) return NotFound();
        return View(expense);

    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Expense expense)
    {
        expense.UserId = GetUserId();
        ModelState.Remove(nameof(expense.UserId));

        if (ModelState.IsValid)
        {
            await _expensesService.UpdateAsync(expense, expense.UserId);
            return RedirectToAction("Index");
        }
        return View(expense);
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _expensesService.DeleteAsync(id, GetUserId());
        return RedirectToAction("Index");
    }
    public IActionResult GetChart()
    {
        var data = _expensesService.GetChartData(GetUserId());
        return Json(data);
    }
}
