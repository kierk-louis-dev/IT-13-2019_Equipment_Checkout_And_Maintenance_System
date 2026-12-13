using System.Collections.Generic;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface ICheckoutRepository : IRepository<Checkout>
    {
        IList<Checkout> GetActive();
    }
}
