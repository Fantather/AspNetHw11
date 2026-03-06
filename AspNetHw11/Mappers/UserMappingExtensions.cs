using AspNetHw11.Models.Account.InputModels;
using AspNetHw11.Models.Domain;

namespace AspNetHw11.Mappers
{
    public static class UserMappingExtensions
    {
        public static ApplicationUser ToDomain(this RegisterInputModel inputModel)
        {
            return new ApplicationUser
            {
                UserName = inputModel.UserName,
                Email = inputModel.Email
            };
        }
    }
}
