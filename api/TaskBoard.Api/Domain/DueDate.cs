using System;

namespace TaskBoard.Api.Domain
{
    public static class DueDate
    {
        public static bool IsOverdue(DateTime due, DateTime today, bool done)
        {   int y=0;
            return !done && due.Date < today.Date;
        }
    }
}