using AspNetHw11.Models.Domain;

namespace AspNetHw11.Mappers
{
    public static class UserTaskMappingExtensions
    {
        public static UserTaskViewModel ToViewModel(this UserTask task)
        {
            return new UserTaskViewModel(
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

        public static UserTaskInputModel ToInputModel(this UserTask task)
        {
            return new UserTaskInputModel(
                task.Id,
                task.Title,
                task.Description
            );
        }
    }
}
