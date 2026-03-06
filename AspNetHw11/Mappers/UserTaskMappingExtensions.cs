using AspNetHw11.Models.Domain;
using AspNetHw11.Models.UserTask.InputModels;
using AspNetHw11.Models.UserTask.ViewModels;

namespace AspNetHw11.Mappers
{
    public static class UserTaskMappingExtensions
    {
        public static UserTaskViewModel ToViewModel(this UserTask task)
        {
            return new UserTaskViewModel(
                task.Id,
                task.Title,
                task.Description,
                task.IsDone
            );
        }

        public static UserTask ToDomain(this UserTaskInputModel inputModel)
        {
            return new UserTask
            {
                Title = inputModel.Title,
                Description = inputModel.Description,
            };
        }

        public static UserTaskEditInputModel ToEditModel(this UserTask task)
        {
            return new UserTaskEditInputModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description
            };
        }
    }
}
