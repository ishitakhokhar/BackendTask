using System;

namespace BackendExam.Models
{
    public class TicketModel
    {
        public int TicketID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public string Priority { get; set; }

        public int CreatedBy { get; set; }

        public int? AssignedTo { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}