using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseSphere.Infrastructure.Repositories
{
    public class SubmissionRepository : GenericRepository<Domain.Entities.Submission>, Application.IRepositories.ISubmissionRepository
    {
        public SubmissionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
