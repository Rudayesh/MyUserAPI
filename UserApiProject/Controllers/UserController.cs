
using Microsoft.AspNetCore.Mvc;
using UserApiProject.Models;
using System.Collections.Generic;
using System.Linq;

namespace UserApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static List<User> users = new List<User>();

        [HttpGet]
        public IActionResult Get() => Ok(users);

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public IActionResult Post(User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            users.Add(user);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, User updated)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            user.Name = updated.Name;
            user.Email = updated.Email;
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            users.Remove(user);
            return Ok();
        }
    }
}
