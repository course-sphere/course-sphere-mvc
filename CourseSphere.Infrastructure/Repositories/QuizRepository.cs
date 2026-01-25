using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseSphere.Infrastructure.Repositories
{
    public class QuizRepository : GenericRepository<Domain.Entities.Quiz>, Application.IRepositories.IQuizRepository
    {
        public QuizRepository(AppDbContext context) : base(context)
        {
        }
    }
}
