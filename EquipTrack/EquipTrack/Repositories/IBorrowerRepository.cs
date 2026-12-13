using System.Collections.Generic;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface IBorrowerRepository : IRepository<Borrower>
    {
        void ChangeStanding(Borrower borrower, int userId, System.DateTime changedAt, string reason);
        IList<string> StandingHistory(Borrower borrower);
        Borrower FindByCode(string borrowerCode);
    }
}
