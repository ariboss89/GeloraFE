using System;
namespace GeloraFE.Models
{
	public class VenueResponse
	{
        public int IdVenue { get; set; }
        public int IdField { get; set; }
        public string Image { get; set; }
        public string FieldName { get; set; }
        public string CategoryName { get; set; }
        public double StartPrice { get; set; }
        public double EndPrice { get; set; }
        public List<ScheduleVenues> ListScheduleVenues { get; set; }
    }

    public class ScheduleVenues
    {
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public double Price { get; set; }
        public string Status { get; set; }
    }
}

