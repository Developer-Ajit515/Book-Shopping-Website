//using System;
//using System.ComponentModel.DataAnnotations;

//namespace Ecomm_Project_1.Models
//{
//    public class Blog
//    {
//        [Key]
//        public int Id { get; set; }

//        [Required, MaxLength(150)]
//        public string Title { get; set; }

//        [MaxLength(300)]
//        public string ShortDescription { get; set; }

//        [Required]
//        public string Content { get; set; }

//        public string? ImageUrl { get; set; }

//        [MaxLength(50)]
//        public string? Category { get; set; }

//        [MaxLength(100)]
//        public string? Author { get; set; }

//        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
//        public DateTime? UpdatedDate { get; set; }

//        public DateTime? PublishedDate { get; set; }

//        public bool IsPublished { get; set; } = false;
//    }
//}
