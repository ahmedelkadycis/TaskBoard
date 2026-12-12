using System;
using TaskBoard.Api.Domain;
using Xunit;

namespace TaskBoard.Api.Tests
{
    public class DueDateTests
    {
        [Fact]
        public void Past_due_and_not_done_is_overdue()
        {
            var result = DueDate.IsOverdue(
                new DateTime(2026, 12, 1),
                new DateTime(2026, 12, 12),
                done: false);

            Assert.True(result);
        }

        [Fact]
        public void Done_task_is_never_overdue()
        {
            var result = DueDate.IsOverdue(
                new DateTime(2026, 12, 1),
                new DateTime(2026, 12, 12),
                done: true);

            Assert.False(result);
        }
    }
}