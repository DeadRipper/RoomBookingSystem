using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RBA.Models.Request.RoomBooking.BookRoom
{
    public class BookRoomResponse : ResponseBase
    {
        [JsonPropertyName("roomId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? RoomId { get; set; }
        [JsonPropertyName("bookState")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public BookState? BookState { get; set; }
        [JsonPropertyName("roomState")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public RoomState? RoomState { get; set; }
        [JsonPropertyName("error_msg")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Error_msg { get; set; }
    }
}