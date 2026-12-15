
using Microsoft.AspNetCore.Mvc;
using TRPO_Lab3.Lib;
using TRPO_Lab3.Mvc.Models;

namespace TRPO_Lab3.Mvc.Controllers
{
    public class CylinderController : Controller
    {
        private readonly CylinderCalculator calculator = new();

        [HttpGet]
        public IActionResult Index()
        {
            var model = new CylinderViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CylinderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ErrorMessage =
                    "Проверьте введённые значения. Они должны быть числами больше нуля.";

                return View(model);
            }

            try
            {
                model.Result = calculator.CalculateSurfaceArea(
                    model.Radius,
                    model.Height
                );

                model.ErrorMessage = "";
            }
            catch (ArgumentOutOfRangeException)
            {
                model.Result = null;
                model.ErrorMessage = "Введены недопустимые значения.";
            }

            return View(model);
        }
    }
}
