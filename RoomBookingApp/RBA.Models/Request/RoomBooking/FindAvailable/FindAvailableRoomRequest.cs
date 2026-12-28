using RBA.Models.Models.RoomBookingModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.Models.Request.RoomBooking.FindAvailable
{
    public class FindAvailableRoomRequest : RequestBase
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public int? Floor { get; set; }
        public int? Capacity { get; set; }
        public AmenityModel? Amenities { get; set; }
        public string? Image { get; set; }
        public DateTime? Date { get; set; }
    }
}