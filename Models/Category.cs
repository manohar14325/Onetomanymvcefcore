using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;

namespace MvcController.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public IList<Employee>? Employees { get; set; }
    }
}
