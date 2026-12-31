using Microsoft.AspNetCore.Mvc;
using MVCLab.DIServices;

namespace MVCLab.Controllers
{
    public class DITraceController : Controller
    {
        private readonly ICounterService _service1;
        private readonly ICounterService _service2;
        public DITraceController(ICounterService service1, ICounterService service2)
        {
            _service1 = service1;
            _service2 = service2;
        }
        public IActionResult Index()
        {
            ViewBag.Id1 = _service1.Id;
            ViewBag.Id2 = _service2.Id;
            ViewBag.Count1 = _service1.Increase();
            ViewBag.Count2 = _service2.Increase();
            return View();
        }
    }
}
