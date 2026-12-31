using Microsoft.AspNetCore.Mvc;
using MVCLab.Models;

namespace MVCLab.Controllers
{
    public class UserController : Controller
    {
        // Dữ liệu mẫu
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, FullName = "Nguyễn Văn A", Email = "a@gmail.com", Role = "Admin" },
            new User { Id = 2, FullName = "Trần Thị B", Email = "b@gmail.com", Role = "User" },
            new User { Id = 3, FullName = "Lê Văn C", Email = "c@gmail.com", Role = "User" },
        };

        // GET: /User
        public IActionResult Index() => View(_users);

        // GET: /User/Details/1
        public IActionResult Details(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        // GET: /User/Create
        public IActionResult Create() => View();

        // POST: /User/Create
        [HttpPost]
        public IActionResult Create(User user)
        {
            user.Id = _users.Max(u => u.Id) + 1;
            _users.Add(user);
            return RedirectToAction(nameof(Index));
        }

        // GET: /User/Edit/1
        public IActionResult Edit(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: /User/Edit/1
        [HttpPost]
        public IActionResult Edit(int id, User updatedUser)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            user.FullName = updatedUser.FullName;
            user.Email = updatedUser.Email;
            user.Role = updatedUser.Role;
            return RedirectToAction(nameof(Index));
        }

        // GET: /User/Delete/1
        public IActionResult Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: /User/Delete/1
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null) _users.Remove(user);
            return RedirectToAction(nameof(Index));
        }
    }
}