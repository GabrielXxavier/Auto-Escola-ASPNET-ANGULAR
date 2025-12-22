namespace AutoEscola.Application.Dtos.Enrolled
{
    public class ResponseEnrolledDto
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public DateTime InitialDate { get; set; }

        public DateTime? CompletionDate { get; set; } = null;
    }
}
