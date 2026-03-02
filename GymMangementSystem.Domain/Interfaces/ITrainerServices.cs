using GymManagementSystem.Domain.ViewModels.Trainers;

namespace GymManagementSystem.Domain.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerListViewModel>> GetAllTrainersAsync();
    Task<bool> CreateTrainerAsync(CreateTrainerViewModel model);
    Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id);
    Task<TrainerUpdateViewModel?> GetTrainerForUpdateAsync(int id);
    Task<bool> UpdateTrainerAsync(int id, TrainerUpdateViewModel model);
    Task<bool> DeleteTrainerAsync(int id);
}

