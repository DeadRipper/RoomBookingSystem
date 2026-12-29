using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RBA.Models.Request.RoomBooking.UnbookRoom
{
    public class UnbookRoomResponse : ResponseBase
    {
        [JsonPropertyName("bookState")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public BookState? BookState { get; set; }
    }
}