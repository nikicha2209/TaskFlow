using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TaskFlow.Web.Models;

namespace TaskFlow.Web.Controllers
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
        public IActionResult Error()
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult HttpStatusCode(int statusCode)
        {
            Response.StatusCode = statusCode;

            return statusCode switch
            {
                StatusCodes.Status400BadRequest => View("BadRequest"),
                StatusCodes.Status404NotFound => View("NotFound"),
                StatusCodes.Status500InternalServerError => View("ServerError", new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                }),
                _ => View("Error", new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                })
            };
        }
    }
}
