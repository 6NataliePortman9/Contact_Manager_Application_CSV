using CMA_CSV.Data;
using CMA_CSV.Models;
using CMA_CSV.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CMA_CSV.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(FileUploadViewModel vm)
        {
            vm.SystemFiles = new List<FileCreation>();
            
            return View(vm);
        }
        [HttpPost]
        public IActionResult UploadFile(FileUploadViewModel vm, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                
                bool tableEmpty = _context.FileCreation.Any();

                if (tableEmpty)
                {
                    _context.Database.ExecuteSqlRaw("TRUNCATE TABLE FileCreation");
                }

                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    int lineNumber = 0;
                    while (!reader.EndOfStream)
                    {
                        try
                        {
                            var line = reader.ReadLine();
                            if (lineNumber == 0)
                            {
                                lineNumber++;
                                continue;
                            }
                            var values = line.Split(',');

                            if (!Regex.IsMatch(values[0], @"^[A-Za-z\s]+$"))
                                throw new ArgumentException("Name must contain only Latin letters.");
                           
                            var record = new FileCreation
                            {
                                Name = values[0],
                                DateOfBirth = DateTime.Parse(values[1]),
                                IsMarried = values[2] == "1" || values[2].ToLower() == "true",
                                Phone = values[3],
                                Salary = decimal.Parse(values[4])
                            };
                            _context.Add(record);
                        }
                        catch { 
                            Console.WriteLine($"Please check line {lineNumber} it has error.");
                        }

                    }
                    _context.SaveChanges();
                }
            }
            vm.SystemFiles = _context.FileCreation.ToList();
            return View("Index", vm);
        }


        [HttpPost]
        public IActionResult DeleteTable(FileUploadViewModel vm, IFormFile file)
        {
            _context.Database.ExecuteSqlRaw("TRUNCATE TABLE FileCreation");

            vm.SystemFiles = new List<FileCreation>();
            return View("Index", vm);
        }
        
        [HttpPost]
        [HttpPost]
        public IActionResult DeleteRow(int id)
        {
            var record = _context.FileCreation.FirstOrDefault(f => f.Id == id);
            if (record != null)
            {
                _context.FileCreation.Remove(record);
                _context.SaveChanges();
                return Ok();
            }
            return NotFound();
        }



        [HttpPost]
        public IActionResult UpdateRecord([FromBody] UpdateRequest request)
        {
            var record = _context.FileCreation.FirstOrDefault(f => f.Id == request.Id);
            string updatedValue = request.NewValue;

            if (record != null)
            {
                try
                {
                    switch (request.FieldName)
                    {
                        case "Name":
                            if (!Regex.IsMatch(updatedValue, @"^[A-Za-z\s]+$"))
                                throw new ArgumentException("Name must contain only Latin letters.");
                            record.Name = updatedValue;
                            break;

                        case "DateOfBirth":
                            if (!DateTime.TryParseExact(updatedValue, "yyyy-MM-dd",
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out var dob))
                                throw new ArgumentException("Date must be in format yyyy-MM-dd.");
                            record.DateOfBirth = dob;
                            updatedValue = dob.ToString("yyyy-MM-dd");
                            break;

                        case "IsMarried":
                            var normalized = updatedValue.Trim().ToLower();
                            if (normalized == "1" || normalized == "yes" || normalized == "true")
                            {
                                record.IsMarried = true;
                                updatedValue = "Yes";
                            }
                            else if (normalized == "0" || normalized == "no" || normalized == "false")
                            {
                                record.IsMarried = false;
                                updatedValue = "No";
                            }
                            else
                            {
                                throw new ArgumentException("IsMarried must be 0, 1, Yes/No, or True/False.");
                            }
                            break;

                        case "Phone":
                            if (!Regex.IsMatch(updatedValue, @"^\+\d{12}$"))
                                throw new ArgumentException("Phone number must start with '+' and contain exactly 12 digits (total length 13).");
                            record.Phone = updatedValue;
                            break;


                        case "Salary":
                            if (!Regex.IsMatch(updatedValue, @"^\d+(\.\d+)?$"))
                                throw new ArgumentException("Salary must contain only numbers and optional decimal point.");
                            if (!decimal.TryParse(updatedValue, out var salary))
                                throw new ArgumentException("Invalid salary format.");
                            record.Salary = salary;
                            updatedValue = salary.ToString("C");
                            break;

                        default:
                            throw new ArgumentException("Invalid field name.");
                    }

                    _context.SaveChanges();
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            return Json(new { updatedValue });
        }


        public class UpdateRequest
        {
            public int Id { get; set; }
            public string FieldName { get; set; }
            public string NewValue { get; set; }
        }



        public class EditRequest
        {
            public int Id { get; set; }
            public string Column { get; set; }
            public string NewValue { get; set; }
        }


        public IActionResult About()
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
