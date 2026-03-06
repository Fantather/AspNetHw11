using AspNetHw11.Models.UserTask.InputModels.Base;
using System.ComponentModel.DataAnnotations;

namespace AspNetHw11.Models.UserTask.InputModels
{
    public class UserTaskEditInputModel : UserTaskInputModelBase
    {
        [Required]
        public int Id { get; set; }
        public bool IsDone { get; set; }
    }
}
