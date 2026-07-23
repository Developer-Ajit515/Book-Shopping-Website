//using Ecomm_Project_1.Models;
//using Ecomm_Project_DataAccess_1.Data;
//using Ecomm_Project_DataAccess_1.Repository.IRepository;

//namespace Ecomm_Project_DataAccess_1.Repository
//{
//    public class BlogRepository : Repository<Blog>, IBlogRepository
//    {
//        private readonly ApplicationDbContext _context;

//        public BlogRepository(ApplicationDbContext context) : base(context)
//        {
//            _context = context;
//        }

//        public void Update(Blog obj)
//        {
//            var objFromDb = _context.Blogs.FirstOrDefault(u => u.Id == obj.Id);
//            if (objFromDb != null)
//            {
//                objFromDb.Title = obj.Title;
//                objFromDb.ShortDescription = obj.ShortDescription;
//                objFromDb.Content = obj.Content;
//                objFromDb.Author = obj.Author;
//                objFromDb.ImageUrl = obj.ImageUrl;
//                objFromDb.Category = obj.Category;
//                objFromDb.IsPublished = obj.IsPublished;
//                objFromDb.UpdatedDate = DateTime.UtcNow;
//                objFromDb.PublishedDate = obj.IsPublished ? DateTime.UtcNow : objFromDb.PublishedDate;
//            }
//        }
//    }
//}
