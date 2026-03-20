using System.Diagnostics;
using ComputerClub.Models;
using Microsoft.AspNetCore.Mvc;

namespace ComputerClub.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            if (statusCode.HasValue)
            {
                if (statusCode == 404)
                {
                    ViewBag.ErrorMessage = "Страница не найдена. Возможно, она была удалена или вы ввели неверный адрес.";
                }
                else if (statusCode == 500)
                {
                    ViewBag.ErrorMessage = "Внутренняя ошибка сервера. Мы уже работаем над устранением проблемы.";
                }
                else
                {
                    ViewBag.ErrorMessage = $"Произошла ошибка (код {statusCode}).";
                }
            }
            
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
