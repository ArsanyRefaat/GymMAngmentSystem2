using AutoMapper;
using GymManagementSystem.Domain.Interfaces;
using GymManagementSystem.Domain.ViewModels.Trainers;

using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.UOW;

namespace GymManagementSystem.Domain.Services;

public class TrainerService(IUnitOfWork unitOfWork, IMapper mapper) : ITrainerService
{
    public async Task<IEnumerable<TrainerListViewModel>> GetAllTrainersAsync()
    {
        var trainers = await unitOfWork.Trainers.GetAllAsync();
        return mapper.Map<List<TrainerListViewModel>>(trainers);
    }

    public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model)
    {
        if (!Enum.IsDefined(model.Specialist))
            return false;

        var existing = await unitOfWork.Trainers.GetAsync(t =>
            t.Email == model.Email || t.Phone == model.Phone);

        if (existing is not null)
            return false;

        var trainer = mapper.Map<Trainer>(model);
        await unitOfWork.Trainers.AddAsync(trainer);
        await unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id)
    {
        var trainer = await unitOfWork.Trainers.GetAsync(t => t.Id == id);

        if (trainer is null)
            return null;

        return mapper.Map<TrainerDetailsViewModel>(trainer);
    }

    public async Task<TrainerUpdateViewModel?> GetTrainerForUpdateAsync(int id)
    {
        var trainer = await unitOfWork.Trainers.GetAsync(t => t.Id == id);

        if (trainer is null)
            return null;

        return mapper.Map<TrainerUpdateViewModel>(trainer);
    }

    public async Task<bool> UpdateTrainerAsync(int id, TrainerUpdateViewModel model)
    {
        if (!Enum.IsDefined(model.Specialist))
            return false;

        var trainer = await unitOfWork.Trainers.GetAsync(t => t.Id == id);

        if (trainer is null)
            return false;

        if (!await IsEmailUnique(model.Email, id))
            return false;

        if (!await IsPhoneUnique(model.Phone, id))
            return false;

        mapper.Map(model, trainer);

        await unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteTrainerAsync(int id)
    {
        var trainer = await unitOfWork.Trainers.GetAsync(t => t.Id == id,
            t => t.Sessions);

        if (trainer is null)
            return false;

        if (trainer.Sessions.Any(s => s.StartDate > DateTime.UtcNow))
            return false;

        await unitOfWork.Trainers.DeleteAsync(id);
        await unitOfWork.SaveChangesAsync();

        return true;
    }

    private async Task<bool> IsEmailUnique(string email, int currentTrainerId)
    {
        var existing = await unitOfWork.Trainers.GetAsync(t =>
            t.Id != currentTrainerId && t.Email == email);

        return existing is null;
    }

    private async Task<bool> IsPhoneUnique(string phone, int currentTrainerId)
    {
        var existing = await unitOfWork.Trainers.GetAsync(t =>
            t.Id != currentTrainerId && t.Phone == phone);

        return existing is null;
    }
}

