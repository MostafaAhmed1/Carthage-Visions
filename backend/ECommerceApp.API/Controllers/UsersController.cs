using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerceApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound(user);
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody]CreateUserDto createUserDto)
        {
            var user = await _userService.CreateAsync(createUserDto);
            return CreatedAtAction(nameof(GetUser), new { id = user.Data?.Id }, user);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(Guid id, UpdateUserDto updateUserDto)
        {
            var user = await _userService.UpdateAsync(id, updateUserDto);
            if (!user.Success) return NotFound(user);
            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/role")]
        public async Task<ActionResult<UserDto>> UpdateUserRole(Guid id, UpdateUserRoleDto updateUserRoleDto)
        {
            if (id.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier) && updateUserRoleDto.IsAdmin == false)
                return BadRequest(Result<UserDto>.FailureResult("لا يمكن إلغاء صلاحيات المدير الحالي"));

            var user = await _userService.UpdateRoleAsync(id, updateUserRoleDto.IsAdmin);
            if (!user.Success) return NotFound(user);
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(Guid id)
        {
            var result = await _userService.DeleteAsync(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("{userId}/addresses")]
        public async Task<ActionResult<UserDto>> AddAddress(Guid userId, AddressDto addressDto)
        {
            var result = await _userService.AddAddressAsync(userId, addressDto);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPut("{userId}/addresses/{addressId}")]
        public async Task<ActionResult<UserDto>> UpdateAddress(Guid userId, Guid addressId, AddressDto addressDto)
        {
            var result = await _userService.UpdateAddressAsync(userId, addressId, addressDto);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpDelete("{userId}/addresses/{addressId}")]
        public async Task<ActionResult> RemoveAddress(Guid userId, Guid addressId)
        {
            var result = await _userService.RemoveAddressAsync(userId, addressId);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPut("{userId}/addresses/{addressId}/default")]
        public async Task<ActionResult> SetDefaultAddress(Guid userId, Guid addressId)
        {
            var result = await _userService.SetDefaultAddressAsync(userId, addressId);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("{userId}/change-password")]
        public async Task<ActionResult<bool>> ChangePassword(Guid userId, [FromBody] ChangePasswordDto changePasswordDto)
        {
            if (changePasswordDto == null ||
                string.IsNullOrWhiteSpace(changePasswordDto?.CurrentPassword))
            {
                BadRequest(Result<bool>.FailureResult("Current password required"));
            }
            var result = await _userService.ChangePasswordAsync(userId, changePasswordDto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }
    }
}