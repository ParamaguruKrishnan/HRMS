using System;
using System.ComponentModel.DataAnnotations;

namespace FirstProjectAPI.Application.Models
{
    public class VMDepartmentUpdate
    {
        [Required(ErrorMessage = "Department Id is required for updating.")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Department Name is required.")]
        [MaxLength(100, ErrorMessage = "Department Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department Code is required.")]
        [MaxLength(20, ErrorMessage = "Department Code cannot exceed 20 characters.")]
        public string Code { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }
        
        public bool IsActive { get; set; }
    }
}
