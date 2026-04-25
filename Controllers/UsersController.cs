using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(UserStore.Users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            // validation
            if (string.IsNullOrWhiteSpace(user.Name))
                return BadRequest("Name is required");

            if (!user.Email.Contains("@"))
                return BadRequest("Invalid email");

            user.Id = UserStore.Users.Count + 1;
            UserStore.Users.Add(user);

            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound("User not found");

            if (string.IsNullOrWhiteSpace(updatedUser.Name))
                return BadRequest("Name is required");

            if (!updatedUser.Email.Contains("@"))
                return BadRequest("Invalid email");

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;

            return Ok(user);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound("User not found");

            UserStore.Users.Remove(user);

            return Ok("User deleted");
        }
    }
}