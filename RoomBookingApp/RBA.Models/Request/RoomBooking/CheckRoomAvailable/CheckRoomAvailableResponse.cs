using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RBA.Models.Request.RoomBooking.CheckRoomAvailable
{
    public class CheckRoomAvailableResponse : ResponseBase
    {
        [JsonPropertyName("roomState")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public RoomState? roomState { get; set; }
    }
}