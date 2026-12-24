using ProcurementAssistant.Models;
using System;
using System.Collections.Generic;
using System.Text;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests
{
    public class ShoppingListPlannerTests
    {
        [Fact]
        public void NextOpeningTest()
        {
            // Arrange
            SiteOpeningHours[] siteHours =
            [
                new()
                {
                    SiteId = 2, Weekday = DayOfWeek.Tuesday, OpensAt = TimeSpan.FromHours(9),
                    ClosesAt = TimeSpan.FromHours(17)
                },
                new()
                {
                    SiteId = 2, Weekday = DayOfWeek.Wednesday, OpensAt = TimeSpan.FromHours(10),
                    ClosesAt = TimeSpan.FromHours(18)
                }
            ];
            DateTime tuesday6Pm = new DateTime(2023, 10, 17, 18, 0, 0);

            // Act
            var result = ShoppingListPlanner.NextOpening(siteHours, tuesday6Pm);

            // Assert
            Assert.NotNull(result);
            //Assert.Equal([System.DateTime(), System.DateTime()], result);
        }
    }
}
