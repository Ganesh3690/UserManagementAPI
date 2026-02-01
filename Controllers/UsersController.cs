using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using UserManagementAPI.Models;
using System;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // Thread-safe dictionary
        private static readonly ConcurrentDictionary<int, User> _users = new();
        private static int _nextId = 0; // Auto-increment ID tracker

        // Create a new user
        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            try
            {
                if (user == null)
                    return BadRequest(new { message = "User data is required." });

                // Basic validation
                if (string.IsNullOrWhiteSpace(user.Name))
                    return BadRequest(new { message = "User name is required." });

                if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@"))
                    return BadRequest(new { message = "Valid email is required." });

                int id = Interlocked.Increment(ref _nextId);
                user.Id = id;
                _users[id] = user;

                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the user.", detail = ex.Message });
            }
        }

        // Get a user by ID
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            try
            {
                if (_users.TryGetValue(id, out var user))
                    return Ok(user);

                return NotFound(new { message = $"User with ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the user.", detail = ex.Message });
            }
        }

        // Get all users
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            try
            {
                // Optimization: avoid creating a new list if not needed
                var users = _users.Values;
                if (!users.Any())
                    return Ok(new List<User>());

                return Ok(users.ToList()); // snapshot copy
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving users.", detail = ex.Message });
            }
        }

        // Update a user
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            try
            {
                if (updatedUser == null)
                    return BadRequest(new { message = "User data is required." });

                if (!_users.TryGetValue(id, out var existingUser))
                    return NotFound(new { message = $"User with ID {id} not found." });

                // Validation
                if (!string.IsNullOrWhiteSpace(updatedUser.Name))
                    existingUser.Name = updatedUser.Name;

                if (!string.IsNullOrWhiteSpace(updatedUser.Email) && updatedUser.Email.Contains("@"))
                    existingUser.Email = updatedUser.Email;

                _users[id] = existingUser;
                return Ok(existingUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the user.", detail = ex.Message });
            }
        }

        // Delete a user
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                if (_users.TryRemove(id, out _))
                    return NoContent();

                return NotFound(new { message = $"User with ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the user.", detail = ex.Message });
            }
        }
        [HttpGet("crash")]
        public IActionResult Crash()
        {
            throw new Exception("Boom!");
        }
    }
}
