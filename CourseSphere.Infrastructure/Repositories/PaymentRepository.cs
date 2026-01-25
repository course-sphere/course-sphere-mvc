using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseSphere.Infrastructure.Repositories
{
    public class PaymentRepository : GenericRepository<Domain.Entities.Payment>, Application.IRepositories.IPaymentRepository
    {
        public PaymentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
