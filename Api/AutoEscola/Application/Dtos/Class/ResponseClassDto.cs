namespace AutoEscola.Application.Dtos.Class
{
    public class ResponseClassDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public DateTime InitialDate { get; set; }

        public DateTime? CompletionDate { get; set; }

        public string ClassType { get; set; }
    }
}
