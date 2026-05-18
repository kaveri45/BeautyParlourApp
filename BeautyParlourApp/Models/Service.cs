using System.ComponentModel.DataAnnotations;

namespace BeautyParlourApp.Models
{
    public class Service
    {
       
            [Key]
            public int ServiceId { get; set; }

            [Required(ErrorMessage = "Service name is required")]
            [StringLength(100)]
            public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]

        [StringLength(255)]
            public string Description { get; set; }

            [Required(ErrorMessage = "Price is required")]
            [Range(0, 99999.99, ErrorMessage = "Price must be a valid number")]
            public decimal Price { get; set; }

            [Required(ErrorMessage = "Duration is required")]
            [Range(1, 480, ErrorMessage = "Duration must be between 1 and 480 minutes")]
        [Display(Name="Duration Minute")]
            public int DurationMinutes { get; set; }
        }
    }

