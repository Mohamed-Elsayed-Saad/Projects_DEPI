using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention;

public sealed class AdditionalCostRepo(AidAmenaDbContext context) : IAdditionalCostRepo
{
    public (bool, string?) Create(AdditionalCost additionalCost)
    {
        if (additionalCost.Cost <= 0 || string.IsNullOrWhiteSpace(additionalCost.Reason))
            return (false, "Enter a valid cost and reason.");
        if (!context.ServiceRequests.Any(request => request.Id == additionalCost.ServiceRequestId))
            return (false, "Service request not found.");
        context.AdditionalCosts.Add(additionalCost);
        context.SaveChanges();
        return (true, "Additional cost created.");
    }

    public (bool, string?) Delete(int additionalCostId)
    {
        var item = context.AdditionalCosts.Find(additionalCostId);
        if (item is null) return (false, "Additional cost not found.");
        context.AdditionalCosts.Remove(item);
        context.SaveChanges();
        return (true, "Additional cost deleted.");
    }

    public (bool, string?) Edit(AdditionalCost newAdditionalCost, int oldAdditionalCostId)
    {
        var item = context.AdditionalCosts.Find(oldAdditionalCostId);
        if (item is null) return (false, "Additional cost not found.");
        if (newAdditionalCost.Cost <= 0 || string.IsNullOrWhiteSpace(newAdditionalCost.Reason))
            return (false, "Enter a valid cost and reason.");
        item.Cost = newAdditionalCost.Cost;
        item.Reason = newAdditionalCost.Reason.Trim();
        context.SaveChanges();
        return (true, "Additional cost updated.");
    }

    public (bool, string?, List<AdditionalCost>?) GetAll()
    {
        var items = context.AdditionalCosts.AsNoTracking().Include(item => item.ServiceRequest).ToList();
        return (true, null, items);
    }

    public (bool, string?, AdditionalCost?) GetById(int additionalCostId)
    {
        var item = context.AdditionalCosts.AsNoTracking().Include(cost => cost.ServiceRequest)
            .FirstOrDefault(cost => cost.ID == additionalCostId);
        return item is null ? (false, "Additional cost not found.", null) : (true, null, item);
    }
}
