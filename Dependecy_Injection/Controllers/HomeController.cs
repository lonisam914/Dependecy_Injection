using System.Diagnostics;
using System.Text;
using Dependecy_Injection.Models;
using Dependecy_Injection.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dependecy_Injection.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly Isingleton _singleton1;
		private readonly Isingleton _singleton2;

        private readonly Itransient _transient1;
		private readonly Itransient _transient2;

        private readonly Iscoppeed _scopped1;
		private readonly Iscoppeed _scopped2;




		public HomeController(Isingleton singleton1,
		   Isingleton singleton2,
		   Itransient itransient1,
		   Itransient itransient2,
           Iscoppeed  scopped1,
           Iscoppeed scopped2
		   )
        {
            _singleton1 = singleton1;
            _singleton2 = singleton2;
            _transient1 = itransient1;
            _transient2 = itransient2;
            _scopped1 = scopped1;
            _scopped2 = scopped2;
        }

        public IActionResult Index()
        {
            StringBuilder message = new StringBuilder();
            message.Append($"singleton 1 : { _singleton1.Guide()}\n");
			message.Append($"singleton 2 : {_singleton2.Guide()}\n\n\n");
			message.Append($"transient 1 : {_transient1.Guide()}\n");
			message.Append($"transient 2 : {_transient2.Guide()}\n\n\n");
			message.Append($"scopped  1 : {_scopped1.Guide()}\n");
			message.Append($"Scopped  2 : {_scopped2.Guide()}\n");

			return Ok(message.ToString());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
