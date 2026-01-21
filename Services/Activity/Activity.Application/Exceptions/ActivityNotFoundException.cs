
using BuildingBlocks.Exceptions;

namespace Activity.Application.Exceptions
{
    public class ActivityNotFoundException : NotFoundException
    {
        public ActivityNotFoundException(Guid activitId) : base($"Activity with id '{activitId}' was not found.")
        {
        }
    }
}
