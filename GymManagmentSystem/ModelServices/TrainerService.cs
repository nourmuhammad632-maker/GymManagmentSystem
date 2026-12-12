using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.TrainerViewModels;

namespace GymManagmentSystem.ModelServices
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;

        // private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(IGenericRepository<Trainer> trainerRepository,ISessionRepository sessionRepository,IMapper mapper)
        {
           
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }
        #region Index
        //index
        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        #endregion


        #region Details
        public async Task<TrainerViewModel?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainers=await _trainerRepository.FirstOrDefaultAsync(t=>t.Id==id,ct:ct);

            if (trainers is null) return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainers);


        }

        #endregion

        #region Create
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if(await _trainerRepository.AnyAsync(t=>t.Email==model.Email,ct))
                return false;
            if(await _trainerRepository.AnyAsync(t=>t.Phone==model.Phone,ct))
                return false;
            var trainer=_mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.UtcNow;


            var result = await _trainerRepository.AddAsync(trainer, ct);
            return result > 0;

        }
        #endregion

        #region Update
        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdate(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            if (trainer is null) return null;
            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;
            // Unique email excluding current trainer
            if (await _trainerRepository.AnyAsync(
                t => t.Email == model.Email && t.Id != id, ct))
                return false;

            // Unique phone excluding current trainer
            if (await _trainerRepository.AnyAsync(
                t => t.Phone == model.Phone && t.Id != id, ct))
                return false;

            _mapper.Map(model, trainer);

            var result = await _trainerRepository.UpdateAsync(ct);

            return result > 0;

        }
        #endregion

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct:ct);
            if (trainer is null) return false;
            //validation on It need session
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct))
                return false;

            var result = await _trainerRepository.DeleteAsync(trainer, ct);

            return result > 0;
        }




       
    }
}
