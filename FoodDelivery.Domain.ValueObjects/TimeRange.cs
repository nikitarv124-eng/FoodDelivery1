using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.ValueObjects
{
    public class TimeRange : ValueObject
    {
        public TimeOnly Start { get; }
        public TimeOnly End { get; }

        public TimeRange(TimeOnly start, TimeOnly end)
        {
            if (start >= end)
                throw new ArgumentException("End time must be after start time");

            Start = start;
            End = end;
        }

        public bool Overlaps(TimeRange other)
        {
            return Start < other.End && other.Start < End;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Start;
            yield return End;
        }
    }
}