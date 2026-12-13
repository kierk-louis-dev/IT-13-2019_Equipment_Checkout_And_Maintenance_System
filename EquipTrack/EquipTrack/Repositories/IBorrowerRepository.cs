using System.Collections.Generic;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface IBorrowerRepository : IRepository<Borrower>
    {
        Borrower FindByCode(string borrowerCode);
    }
}
