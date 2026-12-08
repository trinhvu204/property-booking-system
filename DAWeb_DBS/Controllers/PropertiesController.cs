using DAWeb_DBS.Models;
using DAWeb_DBS.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAWeb_DBS.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _environment;

        public PropertiesController(IPropertyRepository propertyRepository, ICategoryRepository categoryRepository, IWebHostEnvironment environment)
        {
            _propertyRepository = propertyRepository;
            _categoryRepository = categoryRepository;
            _environment = environment;
        }

        public async Task<IActionResult> Index(string searchString, int? categoryId)
        {
            var allProperties = await _propertyRepository.GetAllPropertiesAsync();
            var properties = allProperties;

            if (!User.IsInRole("Admin"))
            {
                properties = properties.Where(p => p.IsApproved).ToList();
            }

            ViewBag.Names = allProperties.Select(p => p.Name).Distinct().ToList();
            ViewBag.Categories = await _categoryRepository.GetAllCategoriesAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                properties = properties.Where(p => p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (categoryId.HasValue && categoryId.Value != 0)
            {
                properties = properties.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            ViewData["CurrentFilter"] = searchString ?? "";
            ViewData["CurrentCategory"] = categoryId ?? 0;

            return View(properties);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var property = await _propertyRepository.GetPropertyByIdAsync(id.Value);
            if (property == null) return NotFound();

            return View(property);
        }

        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryRepository.GetAllCategoriesAsync();
            return View(new Property { Images = new List<Images>() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create(Property property, List<IFormFile> imageFiles)
        {
            if (ModelState.IsValid)
            {


                if (imageFiles != null && imageFiles.Any())
                {
                    property.Images = new List<Images>();
                    var imagesFolder = Path.Combine(_environment.WebRootPath, "Images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    foreach (var file in imageFiles)
                    {
                        if (file.Length > 0)
                        {
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(imagesFolder, fileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }
                            var imageUrl = "/Images/" + fileName;
                            property.Images.Add(new Images { Url = imageUrl });

                            // GÁN LUÔN IMAGEURL CHO PROPERTY
                            if (string.IsNullOrEmpty(property.ImageUrl))
                            {
                                property.ImageUrl = imageUrl;
                            }
                        }
                    }
                }
                else
                {
                    // NẾU KHÔNG CÓ ẢNH UPLOAD, GÁN ẢNH MẶC ĐỊNH
                    property.ImageUrl = "/Images/default-property.jpg";
                }


                // Lưu bất động sản có tọa độ
                await _propertyRepository.AddPropertyAsync(property);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _categoryRepository.GetAllCategoriesAsync();
            return View(property);
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var property = await _propertyRepository.GetPropertyByIdAsync(id.Value);
            if (property == null) return NotFound();

            ViewBag.Categories = await _categoryRepository.GetAllCategoriesAsync();
            return View(property);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Property property, IFormFile ImageFile)
        {
            if (id != property.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = Path.GetFileNameWithoutExtension(ImageFile.FileName);
                    var extension = Path.GetExtension(ImageFile.FileName);
                    var newFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";
                    var filePath = Path.Combine(uploadsFolder, newFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    property.ImageUrl = "/images/" + newFileName;
                }

                await _propertyRepository.UpdatePropertyAsync(property);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _propertyRepository.GetCategoriesAsync();
            return View(property);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var property = await _propertyRepository.GetPropertyByIdAsync(id.Value);
            if (property == null) return NotFound();

            return View(property);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _propertyRepository.DeletePropertyAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var property = await _propertyRepository.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            property.IsApproved = true;
            await _propertyRepository.UpdatePropertyAsync(property);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Unapprove(int id)
        {
            var property = await _propertyRepository.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();

            property.IsApproved = false;
            await _propertyRepository.UpdatePropertyAsync(property);

            return RedirectToAction(nameof(Index));
        }
    }
}
