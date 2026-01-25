using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CourseSphere.Application.IRepositories;

namespace CourseSphere.Application
{
    public interface IUnitOfWork
    {
        public IUserRepository Users { get; }
        Task SaveChangeAsync();
    }
}
