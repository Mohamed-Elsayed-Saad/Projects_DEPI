using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Repo.Implemention
{
    public class PortfolioItemRepo : IPortfolioItemRepo
    {
        private readonly AidAmenaDbContext _dbContext;

        public PortfolioItemRepo(AidAmenaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public (bool, string?) Create(PortfolioItem portfolioItem)
        {
            try
            {
                _dbContext.PortfolioItems.Add(portfolioItem);
                _dbContext.SaveChanges();

                return (true, "Portfolio item created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(PortfolioItem newPortfolioItem, int oldPortfolioItemId)
        {
            try
            {
                var oldItem = _dbContext.PortfolioItems
                    .FirstOrDefault(p => p.Id == oldPortfolioItemId);

                if (oldItem == null)
                    return (false, "Portfolio item not found");

                oldItem.Title = newPortfolioItem.Title;
                oldItem.Description = newPortfolioItem.Description;
                oldItem.ImageUrl = newPortfolioItem.ImageUrl;

                _dbContext.SaveChanges();

                return (true, "Portfolio item updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<PortfolioItem>?) GetAll()
        {
            try
            {
                var items = _dbContext.PortfolioItems
                    .ToList();

                return (true, null, items);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, PortfolioItem?) GetById(int portfolioItemId)
        {
            try
            {
                var item = _dbContext.PortfolioItems
                    .FirstOrDefault(p => p.Id == portfolioItemId);

                if (item == null)
                    return (false, "Portfolio item not found", null);

                return (true, null, item);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int portfolioItemId)
        {
            try
            {
                var item = _dbContext.PortfolioItems
                    .FirstOrDefault(p => p.Id == portfolioItemId);

                if (item == null)
                    return (false, "Portfolio item not found");

                _dbContext.PortfolioItems.Remove(item);
                _dbContext.SaveChanges();

                return (true, "Portfolio item deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<PortfolioItem>?) GetByArtisanId(string artisanId)
        {
            try
            {
                var items = _dbContext.PortfolioItems
                    .Where(p => p.ArtisanId == artisanId)
                    .ToList();

                return (true, null, items);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
    }
}
