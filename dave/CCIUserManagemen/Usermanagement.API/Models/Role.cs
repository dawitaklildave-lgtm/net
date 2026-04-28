using System.Data;
using Usermanagement.API.Models;
namespace Usermanagement.API.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}