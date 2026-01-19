using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using PokerGame.Models;

namespace PokerGame.Controllers
{
   public class HomeController : Controller
 {

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Start()
    {
        
        return View("/Game/Index");
    }

    public IActionResult Rules()
    {
        return View();
    }

    public IActionResult Combinations()
    {
        return View();
    }

 }
}