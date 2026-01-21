namespace Content.API.Models.Exceptions
{
    public class ContentNotFoundException : NotFoundException
    {
        public ContentNotFoundException(int Id) : base("Content", Id)
        {

        }
    }
}
