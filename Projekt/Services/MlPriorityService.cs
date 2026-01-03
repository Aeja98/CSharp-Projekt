using System;
using Projekt.Models;

namespace Projekt.Services;

//Todo depends on interface instead of MLModel1 to make testing easier & SOLID
public interface IPriorityService
{
    PriorityTier PredictPriority(float estimatedHours, float difficulty, DateTime dueDate, string category);
}

public class MlPriorityService : IPriorityService
{
    //Calculate how many days the user has to do task-changes based on todays date
    public PriorityTier PredictPriority(float estimatedHours, float difficulty, DateTime dueDate, string category)
    {
        float daysUntilDue = (float)(dueDate.Date - DateTime.Today).TotalDays;

        //Sets day to 0 if past due
        if (daysUntilDue < 0) daysUntilDue = 0;

        var input = new MLModel1.ModelInput
        {
            EstimatedHours = estimatedHours,
            Difficulty = difficulty,
            DaysUntilDue = daysUntilDue,
            Category = category
        };

        var output = MLModel1.Predict(input);

        //Returns priority tier - if something goes wrong sets to med just in case
        return Enum.TryParse<PriorityTier>(output.PredictedLabel, out var tier)
            ? tier
            : PriorityTier.Medium;
    }
}