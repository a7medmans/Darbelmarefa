//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.ComponentModel.DataAnnotations;

//namespace Darbelmarefa.Controllers
//{
//    //[Authorize(Roles = "Admin")]
//    public class UserManagementController : Controller
//    {
//        private readonly UserManager<IdentityUser> _userManager;
//        private readonly RoleManager<IdentityRole> _roleManager;

//        public UserManagementController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
//        {
//            _userManager = userManager;
//            _roleManager = roleManager;
//        }

//        public async Task<IActionResult> Users()
//        {
//            var users = await _userManager.Users.ToListAsync();
//            var userList = new List<UserViewModel>();
//            foreach (var user in users)
//            {
//                var roles = await _userManager.GetRolesAsync(user);
//                userList.Add(new UserViewModel
//                {
//                    Id = user.Id,
//                    Email = user.Email,
//                    UserName = user.UserName,
//                    Roles = roles.ToList()
//                });
//            }
//            ViewBag.Roles = await _roleManager.Roles.ToListAsync();
//            return View(userList);
//        }


//        [HttpPost]
//        public async Task<IActionResult> AssignRole(string userId, string roleName)
//        {
//            if (ModelState.IsValid)
//            {
//                var user = await _userManager.FindByIdAsync(userId);
//                if (user != null)
//                {
//                    var result = await _userManager.AddToRoleAsync(user, roleName);
//                    if (result.Succeeded)
//                    {
//                        TempData["Success"] = "تم تعيين الدور بنجاح.";
//                    }
//                    else
//                    {
//                        TempData["Error"] = "فشل في تعيين الدور: " + string.Join(", ", result.Errors.Select(e => e.Description));
//                    }
//                }
//                else
//                {
//                    TempData["Error"] = "المستخدم غير موجود.";
//                }
//            }
//            return RedirectToAction("Users");
//        }

//        [HttpPost]
//        public async Task<IActionResult> RemoveRole(string userId, string roleName)
//        {
//            if (ModelState.IsValid)
//            {
//                var user = await _userManager.FindByIdAsync(userId);
//                if (user != null)
//                {
//                    var result = await _userManager.RemoveFromRoleAsync(user, roleName);
//                    if (result.Succeeded)
//                    {
//                        TempData["Success"] = "تم إزالة الدور بنجاح.";
//                    }
//                    else
//                    {
//                        TempData["Error"] = "فشل في إزالة الدور: " + string.Join(", ", result.Errors.Select(e => e.Description));
//                    }
//                }
//                else
//                {
//                    TempData["Error"] = "المستخدم غير موجود.";
//                }
//            }
//            return RedirectToAction("Users");
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> CreateRole(CreateRoleViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                // التحقق من أن الدور غير موجود بالفعل
//                if (await _roleManager.RoleExistsAsync(model.RoleName))
//                {
//                    ModelState.AddModelError("RoleName", $"الدور '{model.RoleName}' موجود بالفعل.");
//                    return View(model);
//                }

//                var role = new IdentityRole
//                {
//                    Name = model.RoleName,
//                    NormalizedName = model.RoleName.ToUpperInvariant()
//                };

//                var result = await _roleManager.CreateAsync(role);
//                if (result.Succeeded)
//                {
//                    TempData["Success"] = $"تم إنشاء الدور '{model.RoleName}' بنجاح.";
//                    return RedirectToAction("Roles");
//                }
//                else
//                {
//                    foreach (var error in result.Errors)
//                    {
//                        ModelState.AddModelError(string.Empty, error.Description);
//                    }
//                }
//            }

//            return View(model);
//        }


//        //public async Task<IActionResult> Roles()
//        //{
//        //    var roles = await _roleManager.Roles.ToListAsync();
//        //    return View(roles);
//        //}

//        public async Task<IActionResult> Roles()
//        {
//            var roles = await _roleManager.Roles.ToListAsync();
//            var roleList = new List<RoleViewModel>();

//            foreach (var role in roles)
//            {
//                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
//                roleList.Add(new RoleViewModel
//                {
//                    Id = role.Id,
//                    Name = role.Name,
//                    UserCount = usersInRole.Count
//                });
//            }

//            return View(roleList);
//        }

//    }

//    public class RoleViewModel
//    {
//        public string Id { get; set; }
//        public string Name { get; set; }
//        public int UserCount { get; set; }
//    }


//    public class UserViewModel
//    {
//        public string Id { get; set; }
//        public string UserName { get; set; }
//        public string Email { get; set; }
//        public List<string> Roles { get; set; } = new List<string>();
//    }

//    public class CreateRoleViewModel
//    {
//        [Required(ErrorMessage = "اسم الدور مطلوب.")]
//        [Display(Name = "اسم الدور")]
//        [StringLength(50, ErrorMessage = "اسم الدور يجب أن يكون أقل من 50 حرفًا.")]
//        [RegularExpression(@"^[a-zA-Z0-9_آ-ي\s]+$", ErrorMessage = "اسم الدور يجب أن يحتوي على حروف وأرقام ومسافات فقط.")]
//        public string RoleName { get; set; }
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Darbelmarefa.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserManagementController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserManagementController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    PhoneNumber = user.PhoneNumber, // إضافة رقم الجوال
                    Roles = roles.ToList()
                });
            }

            ViewBag.Roles = await _roleManager.Roles.ToListAsync();
            return View(userList);
        }


        [HttpGet]
        public async Task<IActionResult> CreateRole()
        {
            ViewBag.ExistingRoles = await _roleManager.Roles.ToListAsync();
            return View(new CreateRoleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(CreateRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                // التحقق من أن الدور غير موجود بالفعل
                if (await _roleManager.RoleExistsAsync(model.RoleName))
                {
                    ModelState.AddModelError("RoleName", $"الدور '{model.RoleName}' موجود بالفعل.");
                    ViewBag.ExistingRoles = await _roleManager.Roles.ToListAsync();
                    return View(model);
                }

                var role = new IdentityRole
                {
                    Name = model.RoleName,
                    NormalizedName = model.RoleName.ToUpperInvariant()
                };

                var result = await _roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    TempData["Success"] = $"تم إنشاء الدور '{model.RoleName}' بنجاح.";
                    return RedirectToAction("Roles");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            ViewBag.ExistingRoles = await _roleManager.Roles.ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string roleName)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(roleName))
            {
                TempData["Error"] = "يرجى تحديد المستخدم والدور.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "المستخدم غير موجود.";
                return RedirectToAction("Index");
            }

            // التحقق من أن المستخدم ليس له هذا الدور بالفعل
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains(roleName))
            {
                TempData["Error"] = $"المستخدم '{user.UserName}' لديه بالفعل الدور '{roleName}'.";
                return RedirectToAction("Index");
            }

            var result = await _userManager.AddToRoleAsync(user, roleName);
            if (result.Succeeded)
            {
                TempData["Success"] = $"تم تعيين الدور '{roleName}' للمستخدم '{user.UserName}' بنجاح.";
            }
            else
            {
                TempData["Error"] = $"فشل في تعيين الدور: {string.Join(", ", result.Errors.Select(e => e.Description))}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(string userId, string roleName)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(roleName))
            {
                TempData["Error"] = "يرجى تحديد المستخدم والدور.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "المستخدم غير موجود.";
                return RedirectToAction("Index");
            }

            // التحقق من أن المستخدم له هذا الدور فعلاً
            var userRoles = await _userManager.GetRolesAsync(user);
            if (!userRoles.Contains(roleName))
            {
                TempData["Error"] = $"المستخدم '{user.UserName}' ليس لديه الدور '{roleName}'.";
                return RedirectToAction("Index");
            }

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);
            if (result.Succeeded)
            {
                TempData["Success"] = $"تم إزالة الدور '{roleName}' من المستخدم '{user.UserName}' بنجاح.";
            }
            else
            {
                TempData["Error"] = $"فشل في إزالة الدور: {string.Join(", ", result.Errors.Select(e => e.Description))}";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Roles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var roleList = new List<RoleViewModel>();

            foreach (var role in roles)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
                roleList.Add(new RoleViewModel
                {
                    Id = role.Id,
                    Name = role.Name,
                    UserCount = usersInRole.Count
                });
            }

            return View(roleList);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                TempData["Error"] = "يرجى تحديد الدور.";
                return RedirectToAction("Roles");
            }

            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                TempData["Error"] = $"الدور '{roleName}' غير موجود.";
                return RedirectToAction("Roles");
            }

            // التحقق من أن الدور ليس له مستخدمين مرتبطين
            var usersWithRole = await _userManager.GetUsersInRoleAsync(roleName);
            if (usersWithRole.Any())
            {
                TempData["Error"] = $"لا يمكن حذف الدور '{roleName}' لأنه مرتبط بـ {usersWithRole.Count} مستخدم.";
                return RedirectToAction("Roles");
            }

            var result = await _roleManager.DeleteAsync(role);
            if (result.Succeeded)
            {
                TempData["Success"] = $"تم حذف الدور '{roleName}' بنجاح.";
            }
            else
            {
                TempData["Error"] = $"فشل في حذف الدور: {string.Join(", ", result.Errors.Select(e => e.Description))}";
            }

            return RedirectToAction("Roles");
        }
    }

        public class UserViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; } // إضافة رقم الجوال
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class RoleViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int UserCount { get; set; }
    }

    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "اسم الدور مطلوب.")]
        [Display(Name = "اسم الدور")]
        [StringLength(50, ErrorMessage = "اسم الدور يجب أن يكون أقل من 50 حرفًا.")]
        [RegularExpression(@"^[a-zA-Z0-9_آ-ي\s]+$", ErrorMessage = "اسم الدور يجب أن يحتوي على حروف وأرقام ومسافات فقط.")]
        public string RoleName { get; set; }
    }
}