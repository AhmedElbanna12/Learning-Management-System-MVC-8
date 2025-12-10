using LM.Context;
using LM.Models;
using LM.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LM.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StudyGroupController : Controller
    {
        private readonly LmsDbContext _context;
        private readonly UserManager<User> _userManager;

        public StudyGroupController(LmsDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ========== LIST ALL GROUPS ==========
        public async Task<IActionResult> Index()
        {
            var groups = await _context.StudyGroups
                .Include(g => g.Grade)
                .Include(g => g.GroupStudents)
                .ThenInclude(gs => gs.Student)
                .ToListAsync();

            return View(groups);
        }

        // ========== CREATE GROUP ==========
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new GroupViewModel
            {
                GradesList = await _context.Grades.ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(GroupViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.GradesList = await _context.Grades.ToListAsync();
                return View(vm);
            }

            var group = new StudyGroup
            {
                Name = vm.Name,
                Description = vm.Description,
                Schedule = vm.Schedule,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                GradeId = vm.GradeId
            };

            _context.StudyGroups.Add(group);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        // ========== EDIT GROUP ==========
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var group = await _context.StudyGroups.FindAsync(id);
            if (group == null) return NotFound();

            var vm = new GroupViewModel
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description,
                Schedule = group.Schedule,
                StartDate = group.StartDate,
                EndDate = group.EndDate,
                GradeId = group.GradeId,
                GradesList = await _context.Grades.ToListAsync()
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(GroupViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.GradesList = await _context.Grades.ToListAsync();
                return View(vm);
            }

            var group = await _context.StudyGroups.FindAsync(vm.Id);
            if (group == null) return NotFound();

            group.Name = vm.Name;
            group.Description = vm.Description;
            group.Schedule = vm.Schedule;
            group.StartDate = vm.StartDate;
            group.EndDate = vm.EndDate;
            group.GradeId = vm.GradeId;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        // ========== DELETE ==========
        [HttpGet]
         public async Task<IActionResult> Delete(int id)
        {
            var group = await _context.StudyGroups
                .Include(g => g.Grade)
                .Include(g => g.GroupStudents)
                    .ThenInclude(gs => gs.Student)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null) return NotFound();

            return View(group);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var group = await _context.StudyGroups
                .Include(g => g.GroupStudents)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null) return NotFound();

            // Remove all group students first
            if (group.GroupStudents != null && group.GroupStudents.Any())
            {
                _context.GroupStudents.RemoveRange(group.GroupStudents);
            }

            // Remove the group
            _context.StudyGroups.Remove(group);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Study group deleted successfully";
            return RedirectToAction("Index");
        }
        // ========== MANAGE STUDENTS ==========
        [HttpGet]
        public async Task<IActionResult> ManageStudents(int groupId)
        {
            var group = await _context.StudyGroups
                .Include(g => g.GroupStudents)
                .ThenInclude(gs => gs.Student)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null) return NotFound();

            var students = await _userManager.GetUsersInRoleAsync("Student");
            ViewBag.AllStudents = students;

            return View(group);
        }

        // ADD STUDENT
        public async Task<IActionResult> AddStudent(int groupId, string studentId)
        {
            var exists = await _context.GroupStudents
                .AnyAsync(x => x.GroupId == groupId && x.StudentId == studentId);

            if (!exists)
            {
                _context.GroupStudents.Add(new GroupStudent
                {
                    GroupId = groupId,
                    StudentId = studentId,
                    EnrolledAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("ManageStudents", new { groupId });
        }

        // REMOVE STUDENT
        public async Task<IActionResult> RemoveStudent(int groupId, string studentId)
        {
            var record = await _context.GroupStudents
                .FirstOrDefaultAsync(x => x.GroupId == groupId && x.StudentId == studentId);

            if (record != null)
            {
                _context.GroupStudents.Remove(record);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("ManageStudents", new { groupId });
        }

        // ========== LIST ALL GRADES ==========
        public async Task<IActionResult> Grades()
        {
            var grades = await _context.Grades
                .Include(g => g.StudyGroups)
                .ToListAsync();

            return View(grades);
        }

        // ========== CREATE GRADE ==========
        [HttpGet]
        public IActionResult CreateGrade()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateGrade(Grade grade)
        {
            if (!ModelState.IsValid)
                return View(grade);

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return RedirectToAction("Grades");
        }

        // ========== EDIT GRADE ==========
        [HttpGet]
        public async Task<IActionResult> EditGrade(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade == null) return NotFound();
            return View(grade);
        }

        [HttpPost]
        public async Task<IActionResult> EditGrade(Grade grade)
        {
            if (!ModelState.IsValid)
                return View(grade);

            _context.Grades.Update(grade);
            await _context.SaveChangesAsync();

            return RedirectToAction("Grades");
        }

        // ========== DELETE GRADE ==========
        public async Task<IActionResult> DeleteGrade(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade == null) return NotFound();

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();

            return RedirectToAction("Grades");
        }

    }
}

