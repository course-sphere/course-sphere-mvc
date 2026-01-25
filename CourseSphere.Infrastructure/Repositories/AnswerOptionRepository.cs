using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseSphere.Infrastructure.Repositories
{
    public class AnswerOptionRepository : GenericRepository<Domain.Entities.AnswerOption>, Application.IRepositories.IAnswerOptionRepository
    {
        public AnswerOptionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
