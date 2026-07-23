
using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_DataAccess_1.Repository
{
    public class CompanyRepository : Repository<Company> , ICompanyRepository
    {
        private readonly ApplicationDbContext _context;
        public CompanyRepository(ApplicationDbContext context) : base(context)
        {
            _context=context;
        }

        
        
        

       
    }
}
