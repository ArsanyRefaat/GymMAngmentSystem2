using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.UOW;
using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.Sessions;

namespace GymMangementSystem.Domain.Services;

public class SessionServices(IUnitOfWork unitOfWork,IMapper mapper) : ISessionServices
{
    public async Task<bool> CreateSession(CreateSessionViewModel Createsession)
    {
        bool isValid = await IsValiedToChange(
            Createsession.TrainerId
            , Createsession.StartDate, 
            Createsession.EndDate, 
            Createsession.Capacity
            ,Createsession.CategoryId
            );
        if (!isValid)
        {
            return false;
        }

        var Session = mapper.Map<Session>(Createsession);

        if (Session == null)
        {
            return false;
        }
        unitOfWork.Sessions.AddAsync(Session);

        await unitOfWork.SaveChangesAsync();
        return true;
    }

    

    public async Task<IEnumerable<SessionViewModel>> GetAllSession()
    {
        var sessions = await unitOfWork.Sessions.GetAllSessionsWithDetails();

       var sessionViewModels = mapper.Map<IEnumerable<SessionViewModel>>(sessions);

        return sessionViewModels;
    }

    public async Task<SessionViewModel?> GetSessionById(int id)
    {
        var session = await unitOfWork.Sessions.GetAsync(s => s.Id == id,
            s=>s.Trainer,s=>s.Category,s=>s.MemberSessions);
        if (session == null)
            return null;

        return mapper.Map<SessionViewModel>(session);
    }

    public async Task<UpdateSessionViewModel> GetSessionForUpdate(int id)
    {
        var session = await unitOfWork.Sessions.GetAsync(s => s.Id == id,
                   s => s.Trainer, s => s.Category);
        if (session == null)
            return null;

        return mapper.Map<UpdateSessionViewModel>(session);
    }

    public async Task<bool> RemoveSession(int id)
    {
        var sesssionExist=await unitOfWork.Sessions.GetAnyAsync(s=>s.Id==id);

        if (!sesssionExist )
            return false;

        await unitOfWork.Sessions.DeleteAsync(id);

        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateSession(int id, UpdateSessionViewModel UpdatedSession)
    {
        var session = await unitOfWork.Sessions.GetAsync(s => s.Id == id);

        if(session is null)
            return false;  

        bool isValid = await IsValiedToChange(
            UpdatedSession.TrainerId,
            UpdatedSession.StartDate,
            UpdatedSession.EndDate,
            UpdatedSession.Capacity,
            UpdatedSession.CategoryId);

        if(!isValid)
           return false;

        session.description = UpdatedSession.Description;
        session.Capacity = UpdatedSession.Capacity;
        session.CategoryId = UpdatedSession.CategoryId;
        session.TrainerId = UpdatedSession.TrainerId;
        session.StartDate = UpdatedSession.StartDate;
        session.EndDate = UpdatedSession.EndDate;

        await unitOfWork.SaveChangesAsync();

        return true;
    }
    
    private async Task<bool> IsValiedToChange(int trainerId,
        DateTime startDate, DateTime endDate, int? capacity=null, int? categoryId = null)
    {
        if (categoryId.HasValue)
        {
            var category = await unitOfWork.Categories.GetAnyAsync(
                c => c.Id == categoryId);

            if (!category)
            {
                return false;
            }
        }

        var trainer = await unitOfWork.Trainers.GetAnyAsync(
            t => t.Id == trainerId);
        if (!trainer)
        {
            return false;
        }

        if (startDate > endDate) return false;
        if (capacity.HasValue)
        {
            if (capacity < 1 || capacity > 25) return false;
            return true;
        }

        return true;
    }
}
