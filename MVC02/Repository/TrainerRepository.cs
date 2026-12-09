using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;

namespace MVC02.Repository
{
    public class TrainerRepository : GenericRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext _DbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _DbContext = dbContext;
        }

    }
}
