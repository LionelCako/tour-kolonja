

using System.Linq;
using System.Threading;

namespace Activity.Application.Extensions
{
    public static class ActivityExtensions
    {
        public static IEnumerable<ActivityListedDTO> ProjectActivitiesToListedDTO(this IEnumerable<Domain.Models.Activity> activities)
        {
            var activitiesDTO = activities.Select(activity => new ActivityListedDTO()
            {
                Id = activity.Id.Value,
                LocationId = activity.LocationId?.Value,
                Title = activity.Title,
                Description = activity.Description,
                Price = activity.Price,
                DurationInHours = activity.DurationInHours,
                ActivityPhotoUrl = activity.ActivityPhotoUrl,
                ActivityPhotoPublicId = activity.ActivityPhotoPublicId,
                ActivityStatus = activity.ActivityStatus,
                UpdatedAt = activity.UpdatedAt ?? (activity.CreatedAt ?? DateTime.Now)
            }).ToList();

            return activitiesDTO;
        }

        public static ActivityListedDTO GetAverageActivityRating
            (this ActivityListedDTO activityDTO, IApplicationDbContext context)
        {
            var baseQuery = context.ActivityRatings.Where(x => x.ActivityId == ActivityId.Of(activityDTO.Id));

            activityDTO.AvgRating = baseQuery.Any() ? baseQuery.Average(x => x.Rating) : 0.0f;
            activityDTO.RatedBy = baseQuery.Count();
            
            return activityDTO;
        }

        public static ActivityDTO GetAverageActivityRating
            (this ActivityDTO activityDTO, IApplicationDbContext context)
        {
            var baseQuery = context.ActivityRatings.Where(x => x.ActivityId == ActivityId.Of(activityDTO.Id));

            activityDTO.AvgRating = baseQuery.Any() ? baseQuery.Average(x => x.Rating) : 0.0f;
            activityDTO.RatedBy = baseQuery.Count();

            return activityDTO;
        }

        public static IEnumerable<ActivityDTO> ProjectActivitiesToDTO(this IEnumerable<Domain.Models.Activity> activities)
        {
            return activities.Select(activity => new ActivityDTO()
            {
                Id = activity.Id.Value,
                LocationId = activity.LocationId?.Value,
                Title = activity.Title,
                Description = activity.Description,
                Price = activity.Price,
                DurationInHours = activity.DurationInHours,
                ActivityPhotoUrl = activity.ActivityPhotoUrl,
                ActivityPhotoPublicId = activity.ActivityPhotoPublicId,
                ActivityStatus = activity.ActivityStatus,
                UpdatedAt = activity.UpdatedAt ?? (activity.CreatedAt ?? DateTime.Now),
                Includes = activity.Includes.Select(ai => new ActivityIncludeDTO(
                                                            ai.Id.Value,
                                                            ai.ActivityId.Value,
                                                            ai.Title,
                                                            ai.Description,
                                                            ai.IsItenerary)).ToList(),
                Necessities = activity.Necessities.Select(an => new ActivityNecessityDTO(
                                                            an.Id.Value,
                                                            an.ActivityId.Value,
                                                            an.Title,
                                                            an.Description)).ToList()
            });
        }

        public static Domain.Models.Activity FetchActivityChildren
            (this Domain.Models.Activity activity, IApplicationDbContext context)
        {
            var includes = context.ActivityIncludes
                .Where(x => x.ActivityId == activity.Id)
                .ToList();

            var necessities = context.ActivityNecessities
                .Where(x => x.ActivityId == activity.Id)
                .ToList();

            var ratings = context.ActivityRatings
                .Where(x => x.ActivityId == activity.Id)
                .ToList();

            activity.AssignIncludes(includes);
            activity.AssignNecessities(necessities);
            activity.AssignRatings(ratings);

            return activity;
        }

        public static ActivityDTO ProjectActivityToDTO(this Domain.Models.Activity activity)
        {
            return new ActivityDTO()
            {
                Id = activity.Id.Value,
                LocationId = activity.LocationId?.Value,
                Title = activity.Title,
                Description = activity.Description,
                Price = activity.Price,
                DurationInHours = activity.DurationInHours,
                ActivityPhotoUrl = activity.ActivityPhotoUrl,
                ActivityPhotoPublicId = activity.ActivityPhotoPublicId,
                ActivityStatus = activity.ActivityStatus,
                UpdatedAt = activity.UpdatedAt ?? (activity.CreatedAt ?? DateTime.Now),
                Includes = activity.Includes.Select(ai => new ActivityIncludeDTO(
                                                            ai.Id.Value,
                                                            ai.ActivityId.Value,
                                                            ai.Title,
                                                            ai.Description,
                                                            ai.IsItenerary)).ToList(),
                Necessities = activity.Necessities.Select(an => new ActivityNecessityDTO(
                                                            an.Id.Value,
                                                            an.ActivityId.Value,
                                                            an.Title,
                                                            an.Description)).ToList(),
                Ratings = activity.Ratings.Select(ar => new ActivityRatingDTO(
                                                            ar.Id.Value,
                                                            ar.ActivityId.Value,
                                                            ar.UserId,
                                                            ar.Description,
                                                            ar.Rating)).ToList(),
            };
        }
    }
}
