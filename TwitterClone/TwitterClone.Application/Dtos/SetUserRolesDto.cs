using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TwitterClone.Application.Dtos
{
    public class SetUserRolesDto
    {
        [Required]
        public List<string> Roles { get; set; } = new List<string>();
    }
}
