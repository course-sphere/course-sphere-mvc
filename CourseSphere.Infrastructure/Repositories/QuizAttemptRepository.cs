using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseSphere.Infrastructure.Repositories
{
    public class QuizAttemptRepository : GenericRepository<Domain.Entities.QuizAttempt>, Application.IRepositories.IQuizAttemptRepository
    {
        public QuizAttemptRepository(AppDbContext context) : base(context)
        {
        }
    }
}
