namespace TodoApp.Domain.ValueObjects;
    public class DateRange
    {
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        public DateRange(DateTime startDate, DateTime endDate)
        {
            if (endDate < startDate)
                throw new ArgumentException("End date cannot be earlier than start date.");

            StartDate = startDate;
            EndDate = endDate;
        }

        // Tarih aralığını güncellemek istersen
        public void UpdateDates(DateTime newStartDate, DateTime newEndDate)
        {
            if (newEndDate < newStartDate)
                throw new ArgumentException("End date cannot be earlier than start date.");

            StartDate = newStartDate;
            EndDate = newEndDate;
        }

        public override string ToString()
        {
            return $"{StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}";
        }
    }
