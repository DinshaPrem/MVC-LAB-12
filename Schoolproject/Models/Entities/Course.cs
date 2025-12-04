using Schoolproject.models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Schoolproject.Models.Entities
{
   
        [Table("Courses")]
        public class Course
        {
            [Column("id")]
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int Id { get; set; }

            [Column("title")]
            public string? Title { get; set; }

            // Navigation Property
            public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        }
    }

