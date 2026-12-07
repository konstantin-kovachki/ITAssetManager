using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Models.Users
{
    public class UserListDto
    {
        public string Id { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool IsAdministrator { get; set; }
    }
}
