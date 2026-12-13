using AidAmena.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IArtisanWorkingHourRepo
    {
        (bool, string?) Create(ArtisanWorkingHour artisanWorkingHour);

        (bool, string?) Edit(ArtisanWorkingHour newArtisanWorkingHour, int oldArtisanWorkingHourId);

        (bool, string?, List<ArtisanWorkingHour>?) GetAll();

        (bool, string?, ArtisanWorkingHour?) GetById(int id);

        (bool, string?) Delete(int id);

        (bool, string?, List<ArtisanWorkingHour>?) GetByArtisanId(string artisanId);
    }

}
