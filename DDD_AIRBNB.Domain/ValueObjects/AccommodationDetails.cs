using DDD_AIRBNB.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Domain.ValueObjects
{
    public sealed record AccommodationDetails
    {
        public AccommodationDetails(
            IEnumerable<Keywords?>? keywords = null,
            IEnumerable<HouseRules?>? houseRules = null,
            CancellationPolicy cancellationPolicies = CancellationPolicy.NoCancelation,
            IEnumerable<Amenities?>? amenities = null,
            IEnumerable<double>? ratings = null)
        {
            Keywords = (keywords ?? Array.Empty<Keywords?>()).ToImmutableList();
            HouseRules = (houseRules ?? Array.Empty<HouseRules?>()).ToImmutableList();
            Amenities = (amenities ?? Array.Empty<Amenities?>()).ToImmutableList();
            CancellationPolicies = cancellationPolicies;

            Ratings = (ratings ?? Array.Empty<double>()).Select(r =>
            {
                if (r < 0.0 || r > 5.0) throw new ArgumentOutOfRangeException(nameof(ratings));
                return r;
            }).ToImmutableList();
        }

        public IImmutableList<Keywords?> Keywords { get; }
        public IImmutableList<HouseRules?> HouseRules { get; }
        public CancellationPolicy CancellationPolicies { get; }
        public IImmutableList<Amenities?> Amenities { get; }

        
        public IImmutableList<double> Ratings { get; }

        
        public double Rating => Ratings.Count == 0 ? 0.0 : Ratings.Average();

        
        public AccommodationDetails WithUpdatedRating(double newRating)
        {
            if (newRating < 0.0 || newRating > 5.0) throw new ArgumentOutOfRangeException(nameof(newRating));
            return new AccommodationDetails(Keywords, HouseRules, CancellationPolicies, Amenities, new[] { newRating });
        }

        public AccommodationDetails AddKeyword(Keywords keyword)
        {
            var updatedKeywords = Keywords.Add(keyword);
            return new AccommodationDetails(
                updatedKeywords,
                HouseRules,
                CancellationPolicies,
                Amenities,
                Ratings);
        }

        public AccommodationDetails RemoveKeyword(Keywords keyword)
        {
            var updatedKeywords = Keywords.Remove(keyword);
            return new AccommodationDetails(
                updatedKeywords,
                HouseRules,
                CancellationPolicies,
                Amenities,
                Ratings);
        }

        public AccommodationDetails AddAmenity(Amenities amenity)
        {
            var updatedAmenities = Amenities.Add(amenity);
            return new AccommodationDetails(
                Keywords,
                HouseRules,
                CancellationPolicies,
                updatedAmenities,
                Ratings);
        }

        public AccommodationDetails RemoveAmenity(Amenities amenity)
        {
            var updatedAmenities = Amenities.Remove(amenity);
            return new AccommodationDetails(
                Keywords,
                HouseRules,
                CancellationPolicies,
                updatedAmenities,
                Ratings);
        }

        public AccommodationDetails UpdateCancellationPolicy(CancellationPolicy newPolicy) =>
            new AccommodationDetails(
                Keywords,
                HouseRules,
                newPolicy,
                Amenities,
                Ratings);

        public AccommodationDetails AddHouseRule(HouseRules houseRule)
        {
            var updatedHouseRules = HouseRules.Add(houseRule);
            return new AccommodationDetails(
                Keywords,
                updatedHouseRules,
                CancellationPolicies,
                Amenities,
                Ratings);
        }

        public AccommodationDetails RemoveHouseRule(HouseRules houseRule)
        {
            var updatedHouseRules = HouseRules.Remove(houseRule);
            return new AccommodationDetails(
                Keywords,
                updatedHouseRules,
                CancellationPolicies,
                Amenities,
                Ratings);
        }

        
        public AccommodationDetails AddRating(double rating)
        {
            if (rating < 0.0 || rating > 5.0) throw new ArgumentOutOfRangeException(nameof(rating));
            var updated = Ratings.Add(rating);
            return new AccommodationDetails(
                Keywords,
                HouseRules,
                CancellationPolicies,
                Amenities,
                updated);
        }
    }
}
