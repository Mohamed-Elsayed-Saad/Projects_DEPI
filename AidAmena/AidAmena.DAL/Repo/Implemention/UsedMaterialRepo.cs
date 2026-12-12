using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;
namespace AidAmena.DAL.Repo.Implementation
{
    public class UsedMaterialRepo : IUsedMaterialRepo
    {
        private readonly AidAmenaDbContext _context;
        public UsedMaterialRepo(AidAmenaDbContext context) => _context = context;

        public (bool, string?) Create(UsedMaterial material)
        {
            try
            {
                // MaterialNo مش بيتولد لوحده، فبناخد آخر رقم للطلب ده ونزود 1
                var last = _context.UsedMaterials
                    .Where(m => m.ServiceRequestId == material.ServiceRequestId)
                    .Max(m => (int?)m.MaterialNo);
                material.MaterialNo = (last ?? 0) + 1;

                _context.UsedMaterials.Add(material);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Delete(int serviceRequestId, int materialNo)
        {
            try
            {
                var material = _context.UsedMaterials.Find(serviceRequestId, materialNo);
                if (material == null) return (false, "Material not found");
                _context.UsedMaterials.Remove(material);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Edit(UsedMaterial newMaterial, int serviceRequestId, int materialNo)
        {
            try
            {
                var old = _context.UsedMaterials.Find(serviceRequestId, materialNo);
                if (old == null) return (false, "Material not found");

                old.Name = newMaterial.Name;
                old.Cost = newMaterial.Cost;
                old.Quantity = newMaterial.Quantity;

                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?, List<UsedMaterial>?) GetAll()
        {
            try
            {
                return (true, null, _context.UsedMaterials.ToList());
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }

        public (bool, string?, UsedMaterial?) GetById(int serviceRequestId, int materialNo)
        {
            try
            {
                var material = _context.UsedMaterials.Find(serviceRequestId, materialNo);
                if (material == null) return (false, "Material not found", null);
                return (true, null, material);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }
    }
    }
