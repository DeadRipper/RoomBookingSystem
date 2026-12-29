using RBA.Models.Models.RoomBookingModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace RBA.Models.Request.RoomBooking.GetAllRooms
{
    public class GetAllRoomsResponse
    {
        [JsonPropertyName("name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Name { get; set; }
        [JsonPropertyName("floor")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Floor { get; set; }
        [JsonPropertyName("capacity")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Capacity { get; set; }
        [JsonPropertyName("amenities")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AmenityModel? Amenities { get; set; }
        [JsonPropertyName("image")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Image { get; set; }
    }
}