using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using GeloraFE.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeloraFE.Controllers
{
    public class VenuesController : Controller
    {
        private readonly IConfiguration _configuration;

        public VenuesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index(int? Id)
        {
            HomeService hsh = new HomeService(_configuration);
            if(Id == null)
            {
                return RedirectToAction("Index","Home");
            }
            var response = hsh.GetVenuesById(Id);
            return View(response);
        }       
    }
}