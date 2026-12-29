namespace RoomBookingApp.Helpers.ExceptionHelper
{
    public class DuplicateUserException(string message) : Exception (message)
    {

    }
}