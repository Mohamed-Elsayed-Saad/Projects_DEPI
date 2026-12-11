using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Interfaces
{
    public interface IWorkingHourService
    {
        (bool, string?, List<ArtisanWorkingHourViewModel>?) GetMyWorkingHours(string userId);
        (bool, string?, ArtisanWorkingHourViewModel?) GetById(int id, string userId);
        (bool, string?) Add(string userId, ArtisanWorkingHourViewModel vm);
        (bool, string?) Edit(string userId, ArtisanWorkingHourViewModel vm);
        (bool, string?) Delete(string userId, int id);
    }
}
