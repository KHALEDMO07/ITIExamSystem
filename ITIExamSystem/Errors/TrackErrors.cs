namespace ITIExamSystem.Errors
{
    public static class TrackErrors
    {
        public static readonly Error TrackNotFound =
           new("Track.Track Is Not Found", "Track Is Not Found", StatusCodes.Status404NotFound);
    }
}
