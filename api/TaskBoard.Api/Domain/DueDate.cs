using System;

namespace TaskBoard.Api.Domain
{
    public static class DueDate
    {
        public static bool IsOverdue(DateTime due, DateTime today, bool done)
        {
           //return !done && due.Date > today.Date;
           return !done && due.Date < today.Date;

        }
    }
}