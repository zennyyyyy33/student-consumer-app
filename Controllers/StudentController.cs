using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace ASPNETCore_DB.Controllers
{
    [TypeFilter(typeof(CustomExceptionFilter))]
    public class StudentController : Controller
    {
        private readonly IStudent _studentRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentController(IStudent studentRepo, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            _studentRepo = studentRepo ?? throw new ArgumentNullException(nameof(studentRepo));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            pageNumber ??= 1;
            int pageSize = 3;

            ViewData["CurrentSort"] = sortOrder;
            ViewData["StudentNumberSortParm"] = string.IsNullOrEmpty(sortOrder) ? "number_desc" : "";
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            try
            {
                var students = _studentRepo.GetStudents(searchString, sortOrder).AsNoTracking();
                return View(PaginatedList<Student>.Create(students, pageNumber.Value, pageSize));
            }
            catch
            {
                throw new Exception("No student records detected");
            }
        }

        [Authorize]
        public IActionResult Details(string id)
        {
            Student student;

            if (string.IsNullOrEmpty(id))
            {
                student = _studentRepo.ByEmail(User.Identity.Name);
            }
            else
            {
                student = _studentRepo.Details(id);
            }

            if (student == null)
            {
                return RedirectToAction("Create");
            }

            return View(student);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Create()
        {
            var student = new Student
            {
                Photo = "default.PNG"
            };
            return View(student);
        }
        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            var files = HttpContext.Request.Form.Files;
            string webRootPath = _webHostEnvironment.WebRootPath;
            string upload = Path.Combine(webRootPath, WebConstants.ImagePath);

            // ✅ Ensure the upload folder exists
            if (!Directory.Exists(upload))
            {
                Directory.CreateDirectory(upload);
            }

            if (files.Count > 0)
            {
                string fileName = Guid.NewGuid().ToString();
                string extension = Path.GetExtension(files[0].FileName);

                using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension), FileMode.Create))
                {
                    files[0].CopyTo(fileStream);
                }

                student.Photo = fileName + extension;
            }
            else
            {
                student.Photo = "default.PNG";
            }

            student.Email = User.Identity.Name;

            if (ModelState.IsValid)
            {
                _studentRepo.Create(student);
                var saved = _studentRepo.ByEmail(student.Email);
                return RedirectToAction("Details", new { id = saved.StudentNumber });
            }

            return View(student);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Edit(string id)
        {
            Student student;

            if (string.IsNullOrEmpty(id))
            {
                student = _studentRepo.ByEmail(User.Identity.Name);
            }
            else
            {
                student = _studentRepo.Details(id);
            }

            if (student == null)
            {
                return RedirectToAction("Create");
            }

            return View(student);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string photoName, Student student)
        {
            if (HttpContext.Request.Form.Files.Count > 0)
            {
                var files = HttpContext.Request.Form.Files;
                string webRootPath = _webHostEnvironment.WebRootPath;
                string upload = Path.Combine(webRootPath, WebConstants.ImagePath);
                string fileName = Guid.NewGuid().ToString();
                string extension = Path.GetExtension(files[0].FileName);

                var oldFile = Path.Combine(upload, photoName);
                if (System.IO.File.Exists(oldFile))
                {
                    System.IO.File.Delete(oldFile);
                }

                using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension), FileMode.Create))
                {
                    files[0].CopyTo(fileStream);
                }
                student.Photo = fileName + extension;
            }
            else
            {
                student.Photo = photoName;
            }

            try
            {
                if (ModelState.IsValid)
                {
                    _studentRepo.Edit(student);
                }
            }
            catch
            {
                throw new Exception("Student record not saved.");
            }

            return RedirectToAction("Details");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(string id)
        {
            try
            {
                var student = _studentRepo.Details(id);
                if (student == null)
                {
                    return NotFound();
                }
                return View(student);
            }
            catch
            {
                throw new Exception("Student detail not found");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Student student)
        {
            try
            {
                _studentRepo.Delete(student);
            }
            catch
            {
                throw new Exception("Student could not be deleted");
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
