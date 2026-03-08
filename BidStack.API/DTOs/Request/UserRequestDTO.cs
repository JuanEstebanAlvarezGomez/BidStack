
﻿namespace BidStack.API.DTOs.Request
{
    public class UserRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phonenumber { get; set; } = string.Empty;
    }
}

