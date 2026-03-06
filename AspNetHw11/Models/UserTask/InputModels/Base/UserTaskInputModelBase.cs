using System.ComponentModel.DataAnnotations;

namespace AspNetHw11.Models.Domain.UserTask.InputModels.Base
{
    public abstract class UserTaskInputModelBase
    {
        [MinLength(2)]
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
