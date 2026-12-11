using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Interfaces
{
    public interface IPortfolioItemService
    {
        (bool, string?, List<PortfolioItemViewModel>?) GetMyPortfolio(string userId);
        (bool, string?) Add(string userId, PortfolioItemViewModel vm);
        (bool, string?) Delete(string userId, int id);
    }
}
