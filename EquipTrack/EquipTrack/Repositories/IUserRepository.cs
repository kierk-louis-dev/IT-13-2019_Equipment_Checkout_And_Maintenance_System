using System.Collections.Generic;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        User FindByUsername(string username);
    }
}
