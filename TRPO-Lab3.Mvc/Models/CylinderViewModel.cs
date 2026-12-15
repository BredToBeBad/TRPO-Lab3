
using System.ComponentModel.DataAnnotations;

namespace TRPO_Lab3.Mvc.Models
{
    public class CylinderViewModel
    {
        [Required(ErrorMessage = "Введите радиус.")]
        [Range(0.000001, double.MaxValue,
            ErrorMessage = "Радиус должен быть больше нуля.")]
        public double Radius { get; set; } = 2;

        [Required(ErrorMessage = "Введите высоту.")]
        [Range(0.000001, double.MaxValue,
            ErrorMessage = "Высота должна быть больше нуля.")]
        public double Height { get; set; } = 5;

        public double? Result { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
