using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransportationRepositories;
using AlibabaClone.Domain.Framework.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlibabaClone.Application.DTOs.CityDTOs;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.LocationRepositories;

namespace AlibabaClone.Application.Services
{
    public class CityService : ICityService
    {
        #region [ - Ctor - ]
        public CityService(ICityRepository cityRepository,
            IUnitOfWork unitOfWork, IMapper mapper)
        {
            _cityRepository = cityRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        #endregion

        #region [ - Props - ]

        private readonly ICityRepository _cityRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        #endregion

        #region [ - Methods - ]

        #region [ - GetCitiesAsync() - ]
        public async Task<Result<IEnumerable<CityDTO>>> GetCitiesAsync()
        {
            var result = await _cityRepository.GetAllAsync();

            if (result.Any())
            {
                var cities = _mapper.Map<IEnumerable<CityDTO>>(result);
                return Result<IEnumerable<CityDTO>>.Success(cities);
            }

            return Result<IEnumerable<CityDTO>>.NotFound(null);
        }
        #endregion

        #endregion
    }
}
