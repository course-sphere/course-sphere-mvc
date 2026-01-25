using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseSphere.Domain.Entities
{
    public class Lesson : Base
    {
        public Guid LessonId { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; }
        public string? Content { get; set; }
        public int Index { get; set; } 
        public Guid? ParentLessonId { get; set; } 
        public Course? Course { get; set; }
        public Lesson? ParentLesson { get; set; }
    }
}
