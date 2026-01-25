using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseSphere.Infrastructure.Repositories
{
    public class QuestionRepository : GenericRepository<Domain.Entities.Question>, Application.IRepositories.IQuestionRepository
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
