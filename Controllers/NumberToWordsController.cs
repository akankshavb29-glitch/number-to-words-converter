using Microsoft.AspNetCore.Mvc;
using NumberToWords.Web.Services;

namespace NumberToWords.Web.Controllers
{
    public class NumberToWordsController : Controller
    {
        private readonly INumberToWordsService _service;

        public NumberToWordsController(INumberToWordsService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(decimal amount)
        {
            try
            {
                ViewBag.Result = _service.Convert(amount);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }
    }
}