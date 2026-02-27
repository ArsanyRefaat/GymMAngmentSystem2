using GymManagementSysytem.InfraStructure.UOW;
using GymMangementSystem.Domain.ViewModels.Analytics;

namespace GymMangementSystem.Domain.Services;

public class AnalyticsService(IUnitOfWork unitOfWork)
{
    public async Task<AnalyticsViewModel> GetAnalyticsDataAsync()
    {
        var TimeNow=DateTime.Now;
        var totalMembers=await unitOfWork.Members.CountAsync();

        var activeMembers=await unitOfWork.Members.CountAsync(m=>m.MemberPlans.Any(mp=>
        mp.StartDate<=TimeNow&&mp.EndDate>=TimeNow));   

        var trainers=await unitOfWork.Trainers.CountAsync();

        var upcomingSessions=await unitOfWork.Sessions.CountAsync(
            s=>s.StartDate>TimeNow);

        var ongoingSessions=await unitOfWork.Sessions.CountAsync(
            s=>s.StartDate<=TimeNow&&s.EndDate>=TimeNow);

        var CompletedSessions=await unitOfWork.Sessions.CountAsync(
            s=>s.EndDate<TimeNow);

        return new AnalyticsViewModel
        {
            Members = totalMembers,
            ActiveMembers = activeMembers,
            Trainers = trainers,
            UpcomingSessions = upcomingSessions,
            OngoingSessions = ongoingSessions,
            CompletedSessions = CompletedSessions
        };


    }
}
