// ✅ UPDATED ConsumerController.cs with correct file handling and email logic
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCore_DB.Controllers
{
    [TypeFilter(typeof(CustomExceptionFilter))]
    public class ConsumerController : Controller
    {
        private readonly IConsumer _consumerRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ConsumerController(IConsumer consumerRepo, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            _consumerRepo = consumerRepo;
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            pageNumber ??= 1;
            int pageSize = 3;

            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";

            if (searchString != null)
                pageNumber = 1;
            else
                searchString = currentFilter;

            ViewData["CurrentFilter"] = searchString;

            return View(PaginatedList<Consumer>.Create(
                _consumerRepo.GetConsumers(searchString, sortOrder).AsNoTracking(),
                pageNumber.Value, pageSize));
        }

        [Authorize]
        public IActionResult Details(int? id)
        {
            Consumer consumer = id == null
                ? _consumerRepo.ByEmail(User.Identity.Name)
                : _consumerRepo.Details(id.Value);

            if (consumer == null)
                return RedirectToAction("Create");

            return View(consumer);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Consumer { ImagePath = "default.PNG" });
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Consumer consumer)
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

                consumer.ImagePath = fileName + extension;
            }
            else
            {
                consumer.ImagePath = "default.PNG";
            }

            consumer.Email = User.Identity.Name;

            if (ModelState.IsValid)
            {
                _consumerRepo.Create(consumer);
                var saved = _consumerRepo.ByEmail(consumer.Email);
                return RedirectToAction("Details", new { id = saved.ConsumerId });
            }

            return View(consumer);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            Consumer consumer = id == null
                ? _consumerRepo.ByEmail(User.Identity.Name)
                : _consumerRepo.Details(id.Value);

            if (consumer == null)
                return RedirectToAction("Create");

            return View(consumer);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string photoName, Consumer consumer)
        {
            if (ModelState.IsValid)
            {
                var files = HttpContext.Request.Form.Files;
                string webRootPath = _webHostEnvironment.WebRootPath;
                string upload = Path.Combine(webRootPath, WebConstants.ImagePath);

                if (files.Count > 0 && files[0].Length > 0)
                {
                    var oldFile = Path.Combine(upload, photoName);
                    if (System.IO.File.Exists(oldFile))
                        System.IO.File.Delete(oldFile);

                    string fileName = Guid.NewGuid().ToString();
                    string extension = Path.GetExtension(files[0].FileName);

                    using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension), FileMode.Create))
                    {
                        files[0].CopyTo(fileStream);
                    }

                    consumer.ImagePath = fileName + extension;
                }
                else
                {
                    consumer.ImagePath = photoName;
                }

                consumer.Email = User.Identity.Name;
                _consumerRepo.Edit(consumer);

                return RedirectToAction("Details");
            }

            return View(consumer);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var consumer = _consumerRepo.Details(id);
            if (consumer == null)
                return NotFound();

            return View(consumer);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Consumer consumer)
        {
            _consumerRepo.Delete(consumer);
            return RedirectToAction(nameof(Index));
        }
    }
}
