using Microsoft.AspNetCore.Mvc;
using Splitwise.Repositories;
using Splitwise.Services;

namespace Splitwise.Controllers;

public class BalanceController : Controller
{
    private readonly IBalanceService _balanceService;
    private readonly IUserRepository _userRepository;
    private readonly ISettlementService _settlementService;

    public BalanceController(
        IBalanceService balanceService,
        IUserRepository userRepository,
        ISettlementService settlementService)
    {
        _balanceService = balanceService;
        _userRepository = userRepository;
        _settlementService = settlementService;
    }

    public IActionResult Index(int userId)
    {
        var user = _userRepository.GetById(userId);

        if (user == null)
        {
            return NotFound(
                $"User with ID {userId} not found.");
        }

        var balances =
            _balanceService.GetBalance(userId);

        return View(balances);
    }

    public IActionResult Settlement(int userId)
    {
        var user = _userRepository.GetById(userId);

        if (user == null)
        {
            return NotFound(
                $"User with ID {userId} not found.");
        }

        var userIds =
            _userRepository.GetAll()
                .Select(x => x.Id);

        var settlements =
            _settlementService.GetSettlements(userIds);

        return View(settlements);
    }

    [HttpPost]
    public IActionResult Settle(
        int payerId,
        int receiverId)
    {
        try
        {
            _balanceService.SettleBalance(
                payerId,
                receiverId);

            return RedirectToAction(
                nameof(Index),
                new { userId = payerId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(
                string.Empty,
                ex.Message);

            return RedirectToAction(
                nameof(Index),
                new { userId = payerId });
        }
    }
}