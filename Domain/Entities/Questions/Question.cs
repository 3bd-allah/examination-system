using exam_system.Domain.Common;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Questions
{
    public class Question : BaseEntity<Guid>
    {

        public string QuestionText { get; set; } = null!;
        public string? Explanation { get; set; }

        public int OrderIndex { get; set; }


        public Guid QuizId { get; set; } = default!;
        public Quiz Quiz { get; set; } = default!;




    }
}
