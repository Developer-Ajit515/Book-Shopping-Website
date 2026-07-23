using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository;
using Ecomm_Project_DataAccess_1.Repository;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using Microsoft.AspNetCore.Http;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private bool disposed = false;

    public UnitOfWork(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;

        Category = new CategoryRepository(_context);
        CoverType = new CoverTypeRepository(_context);
        Product = new ProductRepository(_context);
        Company = new CompanyRepository(_context);
        ApplicationUser = new ApplicationUserRepository(_context);
        ShoppingCart = new ShoppingCartRepository(_context);
        OrderHeader = new OrderHeaderRepository(_context);
        OrderDetails = new OrderDetailsRepository(_context);
        UserAddress = new UserAddressRepository(_context);
        RefundOtp = new RefundOtpRepository(_context);
        //Blog = new BlogRepository(context);
    }

    public ICategoryRepository Category { get; private set; }
    public ICoverTypeRepository CoverType { get; private set; }
    public IProductRepository Product { get; private set; }
    public ICompanyRepository Company { get; private set; }
    public IApplicationUserRepository ApplicationUser { get; private set; }
    public IShoppingCartRepository ShoppingCart { get; private set; }
    public IOrderHeaderRepository OrderHeader { get; private set; }
    public IOrderDetailsRepository OrderDetails { get; private set; }
    public IUserAddressRepository UserAddress { get; private set; }

    public IHttpContextAccessor HttpContextAccessor => _httpContextAccessor;

    public IRefundOtpRepository RefundOtp  { get; private set; }

    //public IBlogRepository Blog {  get; private set; }

    public void Save() => _context.SaveChanges();

    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
                _context.Dispose();
            disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
