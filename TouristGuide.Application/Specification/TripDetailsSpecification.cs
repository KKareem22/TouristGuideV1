using TouristGuide.Domain.Entities;

namespace TouristGuide.Application.Specification
{
    public class TripDetailsSpecification : BaseSpecifications<Trip, int>
    {
        // جلب رحلات السائح (قادمة أو سابقة) مع الأيام والأنشطة
        public TripDetailsSpecification(int touristProfileId, bool upcoming, DateTime now)
            : base(t =>
                t.TouristProfileId == touristProfileId &&
                !t.IsDeleted &&
                (upcoming ? t.EndDate >= now : t.EndDate < now))
        {
            AddInclude(t => t.TripDays);
            AddInclude("TripDays.ItineraryItems");
            OrderBy = t => t.StartDate;
        }

        // جلب تفاصيل رحلة واحدة بالـ Id مع الأيام والأنشطة
        public TripDetailsSpecification(int tripId)
            : base(t => t.Id == tripId && !t.IsDeleted)
        {
            AddInclude(t => t.TripDays);
            AddInclude("TripDays.ItineraryItems");
        }
    }
}