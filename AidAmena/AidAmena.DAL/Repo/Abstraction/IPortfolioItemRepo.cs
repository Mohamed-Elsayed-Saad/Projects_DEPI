using AidAmena.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Repo.Abstraction
{
     public interface IPortfolioItemRepo
    {
        (bool, string?) Create(PortfolioItem portfolioItem);

        (bool, string?) Edit(PortfolioItem newPortfolioItem, int oldPortfolioItemId);

        (bool, string?, List<PortfolioItem>?) GetAll();

        (bool, string?, PortfolioItem?) GetById(int portfolioItemId);

        (bool, string?) Delete(int portfolioItemId);

        (bool, string?, List<PortfolioItem>?) GetByArtisanId(string artisanId);
    }
}
