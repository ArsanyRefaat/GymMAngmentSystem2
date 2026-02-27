using GymMangementSystem.Domain.Services;
using GymMangementSystem.Domain.Sessions;

namespace GymMangementSystem.Domain.Interfaces;

public interface ISessionServices
{
    Task<IEnumerable<SessionViewModel>> GetAllSession();
    Task<SessionViewModel?> GetSessionById(int id);

    Task<bool> CreateSession(CreateSessionViewModel model);

    Task<UpdateSessionViewModel> GetSessionForUpdate(int id);
    
    Task<bool> UpdateSession(int id,UpdateSessionViewModel UpdatedSession);

    Task<bool> RemoveSession(int id);

}
