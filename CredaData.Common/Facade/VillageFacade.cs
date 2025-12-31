using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class VillageFacade : Facade<TblVillage, VillageModel>
    {
        IReadOnlyRepository<TblVillage> repository;
        IReadOnlyRepository<TblUser> userRepository;
        IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        public VillageFacade(IReadOnlyRepository<TblVillage> repository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrictandZonal> DLRepository) : base(repository)
        {
            this.repository = repository;
            this.userRepository = userRepository;
            this.DLRepository = DLRepository;
        }
        public List<TblVillage> ListAll(long UserId)
        {
            var user = userRepository.Get(UserId);
            List<TblVillage> villages = new List<TblVillage>();
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    villages = repository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    villages = repository.ListAll(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    villages = repository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId));
                }
                return villages.OrderBy(a => a.VillageName).ToList();
            }
            else
            {
                return villages;
            }
        }
    }
}
