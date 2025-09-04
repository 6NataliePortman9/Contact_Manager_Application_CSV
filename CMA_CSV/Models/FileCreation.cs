using System.ComponentModel.DataAnnotations;

namespace CMA_CSV.Models
{
    public class FileCreation
    {
        
        public int Id { get; set; }
        [Display(Name = "Name")]
        public string Name { get; set; }
        
        [Display(Name = "Date of birth")]
        public DateTime DateOfBirth { get; set; }
        
        [Display(Name = "Married")]
        public bool IsMarried { get; set; }

        
        [Display(Name = "Phone number")]
        public string Phone { get; set; }
        
        [Display(Name = "Salary")]
        public decimal Salary { get; set; }
        
    }
}
