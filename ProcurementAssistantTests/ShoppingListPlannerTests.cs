using ProcurementAssistant.Models;
using System;
using System.Collections.Generic;
using System.Text;
using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests
{
    public class ShoppingListPlannerTests
    {
        [Fact]
        public void NextOpeningTest()
        {
            // Arrange
            OperationalTime[] siteHours =
            [
                new()
                {
                    Opening = new WeekdayTime(DayOfWeek.Tuesday, new TimeOnly(9, 0)),
                    Closing = new WeekdayTime(DayOfWeek.Tuesday, new TimeOnly(17, 0))
                },
                new()
                {
                    Opening = new WeekdayTime(DayOfWeek.Wednesday, new TimeOnly(10, 0)),
                    Closing = new WeekdayTime(DayOfWeek.Wednesday, new TimeOnly(18, 0))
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
