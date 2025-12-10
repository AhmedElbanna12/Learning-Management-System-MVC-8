using LM.Context;
using LM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LM.Controllers
{
    [Authorize(Roles = "Admin")]

    public class MaterialsController : Controller
    {
        private readonly LmsDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MaterialsController(LmsDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ========== LIST ALL MATERIALS ==========
        public async Task<IActionResult> Index()
        {
            var materials = await _context.Materials
                .Include(m => m.Grade)
                .OrderBy(m => m.OrderIndex)
                .ToListAsync();

            return View(materials);
        }

        // ========== CREATE MATERIAL - IMPROVED VERSION ==========
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Grades = await _context.Grades.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Material model, IFormFile file)
        {
            Console.WriteLine("========== CREATE MATERIAL CALLED ==========");
            Console.WriteLine($"Model: Title={model?.Title}, GradeId={model?.GradeId}, OrderIndex={model?.OrderIndex}");

            // REMOVE NAVIGATION ERRORS
            ModelState.Remove("Grade");
            ModelState.Remove("FileUrl");  // FIX THE PROBLEM

            if (!ModelState.IsValid)
            {
                Console.WriteLine("==== MODELSTATE INVALID ====");
                foreach (var kvp in ModelState)
                    foreach (var e in kvp.Value.Errors)
                        Console.WriteLine($"Key: {kvp.Key} | Error: {e.ErrorMessage}");

                ViewBag.Grades = await _context.Grades.ToListAsync();
                return View(model);
            }

            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("file", "Please upload file");
                ViewBag.Grades = await _context.Grades.ToListAsync();
                return View(model);
            }

            try
            {
                var folder = Path.Combine(_env.WebRootPath, "uploads", "materials");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                var uniqueFile = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var fullPath = Path.Combine(folder, uniqueFile);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                    await file.CopyToAsync(stream);

                model.FileUrl = "/uploads/materials/" + uniqueFile;
                model.CreatedAt = DateTime.UtcNow;

                _context.Materials.Add(model);
                await _context.SaveChangesAsync();

                Console.WriteLine("Material saved successfully!");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.ToString());
                ModelState.AddModelError("", ex.Message);
                ViewBag.Grades = await _context.Grades.ToListAsync();
                return View(model);
            }
        }

        // ========== EDIT MATERIAL ==========
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var material = await _context.Materials.FindAsync(id);
            if (material == null) return NotFound();

            ViewBag.Grades = await _context.Grades.ToListAsync();
            return View(material);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Material model, IFormFile? file)
        {
            ViewBag.Grades = await _context.Grades.ToListAsync();

            if (!ModelState.IsValid)
                return View(model);

            // 1️⃣ جبنا النسخة الأصلية من الداتا
            var originalMaterial = await _context.Materials.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (originalMaterial == null)
                return NotFound();

            // 2️⃣ تحديث الحقول المسموح بتعديلها فقط
            originalMaterial.Title = model.Title;
            originalMaterial.Description = model.Description;
            originalMaterial.MaterialType = model.MaterialType;
            originalMaterial.GradeId = model.GradeId;
            originalMaterial.OrderIndex = model.OrderIndex;

            // 3️⃣ لو فيه فايل جديد → ارفع واعمل replace
            if (file != null && file.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/materials");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // حذف الملف القديم من السيرفر
                if (!string.IsNullOrEmpty(originalMaterial.FileUrl))
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, originalMaterial.FileUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }

                // تحديث الرابط الجديد
                originalMaterial.FileUrl = "/uploads/materials/" + uniqueFileName;
            }

            // 4️⃣ حفظ التعديلات
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Material updated successfully!";
            return RedirectToAction("Index");
        }
        // ========== DELETE MATERIAL ==========
        public async Task<IActionResult> Delete(int id)
        {
            var material = await _context.Materials.FindAsync(id);
            if (material == null) return NotFound();

            // حذف الملف من السيرفر
            if (!string.IsNullOrEmpty(material.FileUrl))
            {
                var filePath = Path.Combine(_env.WebRootPath, material.FileUrl.TrimStart('/').Replace("/", "\\"));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _context.Materials.Remove(material);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}

